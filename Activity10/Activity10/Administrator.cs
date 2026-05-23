using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserNamespace
{
    internal class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass) : base(id, pass)
        {
            this.admin_name = name;

        }
        public void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
            Console.WriteLine("Admin password updated successfully!");
        }

        public void updateAdminName(string name)
        {
            this.admin_name = name;
            Console.WriteLine("Admin name updated successfully!");
        }

        public string getAdminName()
        {
            return this.admin_name;
        }

    }
}
