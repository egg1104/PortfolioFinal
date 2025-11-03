using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PortfolioFinal.Configurations;
using PortfolioFinal.Templates;
using System.Net;
using System.Net.Mail;

namespace PortfolioFinal.Pages
{
    public class ContactModel : PageModel
    {


        // create a instance of logger
        private readonly ILogger<ContactModel> _logger;

        // Creating an instance of ContactTemp
        [BindProperty]
        public ContactTemp CT { get; set; } = new ContactTemp();

        private readonly SmtpSettings _SmtpSettings;

        public ContactModel(IConfiguration configuration, ILogger<ContactModel> logger)
        {
            _SmtpSettings = configuration
                .GetSection("Smtp")
                .Get<SmtpSettings>()
                ?? throw new InvalidOperationException("Smtp configuration section is missing or incomplete.");

            _logger = logger;
        }


        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                using (var mail = new MailMessage())
                {

                    mail.From = new MailAddress(_SmtpSettings.From);
                    mail.Subject = $"Contact Form: {CT.Message}";
                    mail.Body = $"Name: {CT.FirstName}\nEmail: {CT.Email}\nMessage:\n{CT.Message}";
                    mail.IsBodyHtml = false;
                    mail.To.Add(_SmtpSettings.To);

                    using (var smtp = new SmtpClient(_SmtpSettings.Host, _SmtpSettings.Port))
                    {
                        smtp.EnableSsl = _SmtpSettings.EnableSsl;
                        smtp.Credentials = new NetworkCredential(_SmtpSettings.Username, _SmtpSettings.Password);
                        smtp.Send(mail);
                    }
                }

                TempData["SuccessMessage"] = "Your message has been sent successfully.";
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "There was an error sending your message. Please try again later.");
            }

            return Page();
        }
    }
}




