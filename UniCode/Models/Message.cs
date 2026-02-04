using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace UniCode.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsAnswered { get; set; }
        public string SenderEmail { get; set; }
        public virtual ICollection<Reply> Replies { get; set; }
    }
}