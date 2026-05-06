using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Interface
{
    public interface iRepository
    {
        bool AddUserDetail(UserDetail userDetail);
        bool EditUserDetail(UserDetail userDetail);
        UserDetail GetUser(int id);
        List<UserDetail> GetUsersList();
        AdminUser ValidateAdminUser(string email, string password);
    }
}
