using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Collections.Generic;
using ADVOCABOT.Helpers;

namespace ADVOCABOT
{
    public partial class Calendar : System.Web.UI.Page
    {
        private int currentYear;
        private int currentMonth;

        protected void Page_Load(object sender, EventArgs e)
        {
            AuthHelper.RequireLogin(Response, Session);

            // Determine current month/year
            if (ViewState["Year"] != null)
            {
                currentYear = (int)ViewState["Year"];
                currentMonth = (int)ViewState["Month"];
            }
            else
            {
                currentYear = DateTime.Today.Year;
                currentMonth = DateTime.Today.Month;
            }

            if (!IsPostBack)
            {
                RenderCalendar();
                LoadUpcomingTasks();
            }
        }

        private void RenderCalendar()
        {
            lblMonthYear.Text = new DateTime(currentYear, currentMonth, 1).ToString("MMMM yyyy");

            // Get tasks for this month
            DateTime firstDay = new DateTime(currentYear, currentMonth, 1);
            DateTime lastDay = firstDay.AddMonths(1).AddDays(-1);

            DataTable dt;
            if (AuthHelper.IsInRole(Session, "Lawyer"))
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT t.Title, t.DueDate, t.TaskType FROM Tasks t
                      INNER JOIN Cases c ON t.CaseID = c.CaseID
                      WHERE t.DueDate BETWEEN @Start AND @End AND c.OwnerUserID = @UserID
                      ORDER BY t.DueDate",
                    new SqlParameter("@Start", firstDay),
                    new SqlParameter("@End", lastDay),
                    new SqlParameter("@UserID", AuthHelper.GetCurrentUserID(Session)));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    "SELECT Title, DueDate, TaskType FROM Tasks WHERE DueDate BETWEEN @Start AND @End ORDER BY DueDate",
                    new SqlParameter("@Start", firstDay),
                    new SqlParameter("@End", lastDay));
            }

            // Build task lookup by day
            Dictionary<int, List<string>> tasksByDay = new Dictionary<int, List<string>>();
            foreach (DataRow row in dt.Rows)
            {
                int day = Convert.ToDateTime(row["DueDate"]).Day;
                string icon = row["TaskType"].ToString() == "Hearing" ? "\u2696" : "\u2713";
                string entry = icon + " " + row["Title"].ToString();
                if (!tasksByDay.ContainsKey(day))
                    tasksByDay[day] = new List<string>();
                tasksByDay[day].Add(entry);
            }

            // Build calendar HTML
            int daysInMonth = DateTime.DaysInMonth(currentYear, currentMonth);
            int startDayOfWeek = (int)firstDay.DayOfWeek; // 0=Sun

            StringBuilder sb = new StringBuilder();
            int dayCounter = 1;
            bool started = false;

            for (int week = 0; week < 6 && dayCounter <= daysInMonth; week++)
            {
                sb.Append("<tr>");
                for (int dow = 0; dow < 7; dow++)
                {
                    if (!started && dow < startDayOfWeek)
                    {
                        sb.Append("<td class='calendar-cell empty'></td>");
                    }
                    else if (dayCounter <= daysInMonth)
                    {
                        started = true;
                        bool isToday = (dayCounter == DateTime.Today.Day && currentMonth == DateTime.Today.Month && currentYear == DateTime.Today.Year);
                        string todayClass = isToday ? " today" : "";

                        sb.AppendFormat("<td class='calendar-cell{0}'>", todayClass);
                        sb.AppendFormat("<div class='calendar-day'>{0}</div>", dayCounter);

                        if (tasksByDay.ContainsKey(dayCounter))
                        {
                            foreach (string task in tasksByDay[dayCounter])
                            {
                                sb.AppendFormat("<div class='calendar-event'>{0}</div>",
                                    System.Web.HttpUtility.HtmlEncode(task.Length > 20 ? task.Substring(0, 20) + "..." : task));
                            }
                        }

                        sb.Append("</td>");
                        dayCounter++;
                    }
                    else
                    {
                        sb.Append("<td class='calendar-cell empty'></td>");
                    }
                }
                sb.Append("</tr>");
            }

            litCalendarBody.Text = sb.ToString();
        }

        private void LoadUpcomingTasks()
        {
            DataTable dt;
            if (AuthHelper.IsInRole(Session, "Lawyer"))
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT t.Title, t.TaskType, t.DueDate, t.Status, c.Title AS CaseTitle
                      FROM Tasks t INNER JOIN Cases c ON t.CaseID = c.CaseID
                      WHERE t.DueDate >= GETDATE() AND t.Status != 'Completed' AND c.OwnerUserID = @UserID
                      ORDER BY t.DueDate
                      OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY",
                    new SqlParameter("@UserID", AuthHelper.GetCurrentUserID(Session)));
            }
            else
            {
                dt = DBHelper.ExecuteQuery(
                    @"SELECT t.Title, t.TaskType, t.DueDate, t.Status, c.Title AS CaseTitle
                      FROM Tasks t LEFT JOIN Cases c ON t.CaseID = c.CaseID
                      WHERE t.DueDate >= GETDATE() AND t.Status != 'Completed'
                      ORDER BY t.DueDate
                      OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY");
            }

            if (dt.Rows.Count > 0)
            {
                rptUpcoming.DataSource = dt;
                rptUpcoming.DataBind();
                lblNoUpcoming.Visible = false;
            }
            else
            {
                rptUpcoming.Visible = false;
                lblNoUpcoming.Visible = true;
            }
        }

        protected void btnPrev_Click(object sender, EventArgs e)
        {
            currentMonth--;
            if (currentMonth < 1) { currentMonth = 12; currentYear--; }
            ViewState["Year"] = currentYear;
            ViewState["Month"] = currentMonth;
            RenderCalendar();
            LoadUpcomingTasks();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            currentMonth++;
            if (currentMonth > 12) { currentMonth = 1; currentYear++; }
            ViewState["Year"] = currentYear;
            ViewState["Month"] = currentMonth;
            RenderCalendar();
            LoadUpcomingTasks();
        }
    }
}