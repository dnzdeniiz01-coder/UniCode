using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UniCode.Models
{
    public class Reply
    {
        public int Id { get; set; }
        public string ReplyText { get; set; }
        public DateTime RepliedAt { get; set; }

        public int MessageId { get; set; }
        public virtual Message Message { get; set; }
    }
}