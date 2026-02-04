using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace UniCode.Models
{
    public class UnicodeContext : DbContext
    {
        public UnicodeContext() : base("name=UniCodeConnection")
        {
        }

        public DbSet<Message> Messages { get; set; }
        public DbSet<Reply> Replies { get; set; }
    }
}


