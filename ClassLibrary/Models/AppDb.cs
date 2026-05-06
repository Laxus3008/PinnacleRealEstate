using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary.Models
{
    public class AppDb : DbContext
    {

        public AppDb(DbContextOptions<AppDb> options) : base(options)
        {

        }

        public DbSet<UserDetail> UserDetails { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
    }
}
