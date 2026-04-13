using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Helpers
{
    public static class CurrentUser
    {
        public static int Id { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }
        public static bool IsLoggedIn => Id > 0;

        public static void Clear()
        {
            Id = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}
