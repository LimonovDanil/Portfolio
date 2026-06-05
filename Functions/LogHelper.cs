using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Portfolio.DB;

namespace Portfolio.Functions
{
    public static class LogHelper
    {
        /// <summary>
        /// Запись действия в лог
        /// </summary>
        /// <param name="userId">ID пользователя (может быть null, если не авторизован)</param>
        /// <param name="actionType">Тип действия (Login, Logout, Add, Edit, Delete, Verify)</param>
        /// <param name="targetTable">Таблица, над которой выполнено действие</param>
        /// <param name="targetId">ID записи</param>
        /// <param name="details">Дополнительные сведения</param>
        /// <param name="ipAddress">IP-адрес (опционально)</param>
        public static void Log(int? userId, string actionType, string targetTable = null, int? targetId = null, string details = null, string ipAddress = null)
        {
            try
            {
                var log = new Logs
                {
                    UserID = userId,
                    ActionType = actionType,
                    TargetTable = targetTable,
                    TargetID = targetId,
                    Details = details,
                    IPAddress = ipAddress,
                    CreatedAt = DateTime.Now
                };
                DBClass.connect.Logs.Add(log);
                DBClass.connect.SaveChanges();
            }
            catch (Exception ex)
            {
                // Не прерываем работу приложения, но можно вывести в отладку
                System.Diagnostics.Debug.WriteLine($"Ошибка записи лога: {ex.Message}");
            }
        }

        // Перегрузка без IP (упрощённая)
        public static void Log(int? userId, string actionType, string targetTable, int targetId, string details = null)
        {
            Log(userId, actionType, targetTable, targetId, details, null);
        }
    }
}