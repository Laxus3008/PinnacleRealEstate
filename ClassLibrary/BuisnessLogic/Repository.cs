using ClassLibrary.Interface;
using ClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.BuisnessLogic
{
    public class Repository : iRepository
    {
        public readonly AppDb _context;

        public Repository(AppDb context)
        {
            _context = context;
        }

        public bool AddUserDetail(UserDetail userDetail)
        {
            _context.UserDetails.Add(userDetail);
            return _context.SaveChanges() > 0;
        }

        public bool EditUserDetail(UserDetail userDetail)
        {
            var user = _context.UserDetails.Find(userDetail.Id);

            if (user != null)
            {
                user.FirstName = userDetail.FirstName;
                user.LastName = userDetail.LastName;
                user.EmailId = userDetail.EmailId;
                user.Max_Budget = userDetail.Max_Budget;
                user.Phone = userDetail.Phone;
                user.Location = userDetail.Location;
                user.Property_Type = userDetail.Property_Type;

                return _context.SaveChanges() > 0;
            }

            return false;
        }

        public UserDetail GetUser(int id)
        {
            return _context.UserDetails.Find(id);
        }

        public List<UserDetail> GetUsersList()
        {
            return _context.UserDetails.ToList();
        }

        public AdminUser ValidateAdminUser(string email, string password)
        {
            return _context.AdminUsers
                .FirstOrDefault(a => a.EmailId == email && a.Password == password);
        }
    }
}
