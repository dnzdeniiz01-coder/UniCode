using System;
using System.Linq;
using System.Web.Mvc;
using UniCode.Models;
using System.Data.Entity;

namespace UniCode.Controllers
{
    public class MessageController : Controller
    {
        UnicodeContext db = new UnicodeContext();

        // 1. GİRİŞ SAYFASI: Hem Öğrenci hem Admin buradan giriş yapar
        public ActionResult Index()
        {
      
            return View();
        }

        // ÖĞRENCİ GİRİŞİ (GMAIL İLE)
        [HttpPost]
        public ActionResult UserLogin(string email)
        {
            if (!string.IsNullOrEmpty(email) && email.ToLower().Trim().EndsWith("@gmail.com"))
            {
                Session.Clear(); // Önceki oturumları temizle
                Session["UserEmail"] = email;
                return RedirectToAction("AskQuestion");
            }

            ViewBag.UserError = "Lütfen geçerli bir @gmail.com adresi girin.";
            return View("Index");
        }

        // ADMİN GİRİŞİ (ŞİFRE İLE)
        [HttpPost]
        public ActionResult AdminLogin(string password)
        {
            
            if (password == "admin123") //Şifre teset amaçlı
            {
                Session.Clear(); // Önceki oturumları temizle
                Session["IsAdmin"] = true;
                return RedirectToAction("AdminPanel");
            }

            ViewBag.AdminError = "Hatalı yönetici şifresi!";
            return View("Index");
        }

        // 2. ÖĞRENCİ SAYFASI: Soru Sor / Cevap Gör
        public ActionResult AskQuestion()
        {
            if (Session["UserEmail"] == null) return RedirectToAction("Index");

            var messages = db.Messages
                             .Where(x => x.IsAnswered)
                             .Include(x => x.Replies)
                             .OrderByDescending(x => x.CreatedAt)
                             .ToList();
            return View(messages);
        }

        [HttpPost]
        public ActionResult Send(string text)
        {
            string userEmail = Session["UserEmail"] as string;
            if (userEmail != null && !string.IsNullOrEmpty(text))
            {
                Message m = new Message();
                m.Content = text;
                m.CreatedAt = DateTime.Now;
                m.IsAnswered = false;
                m.SenderEmail = userEmail;
                db.Messages.Add(m);
                db.SaveChanges();
            }
            return RedirectToAction("AskQuestion");
        }

        // 3. ADMİN PANELİ: Sadece şifreyle girenler görebilir
        public ActionResult AdminPanel()
        {
            if (Session["IsAdmin"] == null) return RedirectToAction("Index");

            var allMessages = db.Messages.Include(x => x.Replies)
                                .OrderBy(x => x.IsAnswered)
                                .ThenByDescending(x => x.CreatedAt)
                                .ToList();
            return View(allMessages);
        }

        [HttpPost]
        public ActionResult Reply(int messageId, string replyText)
        {
            if (Session["IsAdmin"] == null) return RedirectToAction("Index");

            if (!string.IsNullOrEmpty(replyText))
            {
                Reply r = new Reply { MessageId = messageId, ReplyText = replyText, RepliedAt = DateTime.Now };
                db.Replies.Add(r);

                var message = db.Messages.Find(messageId);
                if (message != null) message.IsAnswered = true;

                db.SaveChanges();
            }
            return RedirectToAction("AdminPanel");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index");
        }
    }
}