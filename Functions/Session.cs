using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Portfolio.DB;

namespace Portfolio.Functions
{
    public static class Session
    {
        public static Users CurrentUser { get; private set; }
        public static string[] Roles { get; private set; }

        public static bool IsAuthenticated => CurrentUser != null;

        public static void Login(Users user)
        {
            CurrentUser = user;
            Roles = DBClass.connect.UserRoles
                .Where(ur => ur.UserID == user.UserID)
                .Select(ur => ur.Roles.RoleName)
                .ToArray();
        }

        public static void Logout()
        {
            CurrentUser = null;
            Roles = null;
        }

        public static bool HasRole(string roleName)
        {
            return Roles?.Contains(roleName) == true;
        }
    }
}