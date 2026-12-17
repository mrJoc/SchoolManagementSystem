using System;
using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class NotificationService
    {
        private readonly SchoolDataService _data;
        private readonly IConfiguration _config;

        public NotificationService(SchoolDataService data, IConfiguration config)
        {
            _data = data;
            _config = config;
        }

        // Dispatches SMS/Email alerts; uses SMTP when configured in appsettings, otherwise logs locally
        public void SendAlert(string channel, string category, string recipientName, string phone, string email, string message)
        {
            var deliveryStatus = "Logged (Demo Mode)";

            if (channel.Contains("Email", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(email))
            {
                var smtpHost = _config["Smtp:Host"];
                var smtpUser = _config["Smtp:User"];
                var smtpPass = _config["Smtp:Pass"];
                if (!string.IsNullOrWhiteSpace(smtpHost) && !string.IsNullOrWhiteSpace(smtpUser) && !string.IsNullOrWhiteSpace(smtpPass))
                {
                    try
                    {
                        using var client = new SmtpClient(smtpHost, int.TryParse(_config["Smtp:Port"], out var p) ? p : 587)
                        {
                            Credentials = new NetworkCredential(smtpUser, smtpPass),
                            EnableSsl = true
                        };
                        client.Send(smtpUser, email, $"School CRM - {category}", message);
                        deliveryStatus = "Delivered via SMTP";
                    }
                    catch
                    {
                        deliveryStatus = "SMTP Failed (Logged)";
                    }
                }
            }

            _data.LogNotification(new NotificationLog
            {
                Channel = channel,
                Category = category,
                RecipientName = recipientName,
                TargetContact = !string.IsNullOrWhiteSpace(phone) ? $"{phone} / {email}" : email,
                Message = message,
                Status = deliveryStatus
            });
        }

        // Finds all students and staff celebrating a birthday today and dispatches greetings
        public int SendTodayBirthdayWishes()
        {
            var dash = _data.GetDashboard();
            int count = 0;

            foreach (var st in dash.BirthdayStudents)
            {
                var msg = $"Happy Birthday {st.FullName}! Wishing you a bright year ahead from Holy Child School Management.";
                SendAlert("SMS + Email", "Birthday Wish (Student)", st.FullName, st.ParentPhone, st.ParentEmail, msg);
                count++;
            }

            foreach (var emp in dash.BirthdayStaff)
            {
                var msg = $"Warm Birthday Wishes to {emp.FullName} ({emp.Role})! Thank you for inspiring our students.";
                SendAlert("SMS + Email", "Birthday Wish (Staff)", emp.FullName, emp.Phone, emp.Email, msg);
                count++;
            }

            return count;
        }
    }
}
