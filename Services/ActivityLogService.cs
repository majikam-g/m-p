using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chanel_Reports.Class;
using Chanel_Reports.Data;

namespace Chanel_Reports.Services
{
    public static class ActivityLogService
    {
        public static void Log(
            AppDbContext db,
            string entityType,
            int? entityId,
            bool isNew,
            string description)
        {
            db.ActivityLogs.Add(new ActivityLog
            {
                EntityType = entityType,
                EntityId = entityId,

                ActionType = isNew
                    ? ActivityActionTypes.Create
                    : ActivityActionTypes.Update,

                Description = description,
                ActivityDate = DateTime.Now
            });

            db.SaveChanges();
        }
    }
}

