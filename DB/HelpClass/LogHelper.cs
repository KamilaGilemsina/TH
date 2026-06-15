using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TH.Pages;

namespace TH.DB.HelpClass
{
    public static class LogHelper
    {
        public static void Log(string action, string tableName, int recordId, string oldValue, string newValue)
        {
            try
            {
                var user = UserSession.CurrentPrepodavatel;
                if (user == null) return;

                var log = new AuditLog
                {
                    UserID = user.ID,
                    UserFIO = user.FIO,
                    Action = action,
                    TableName = tableName,
                    RecordID = recordId,
                    OldValue = oldValue,
                    NewValue = newValue,
                    Timestamp = DateTime.Now
                };
                DBClass.db.AuditLog.Add(log);
                DBClass.db.SaveChanges();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Log error: {ex.Message}");
            }
        }
    }
}
