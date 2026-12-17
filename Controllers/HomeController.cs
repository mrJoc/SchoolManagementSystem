using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem.Models;
using SchoolManagementSystem.Services;

namespace SchoolManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly SchoolDataService _data;
        private readonly NotificationService _notify;
        private readonly IConfiguration _config;

        public HomeController(SchoolDataService data, NotificationService notify, IConfiguration config)
        {
            _data = data;
            _notify = notify;
            _config = config;
        }

        // Public school website landing page (visible to parents and visitors)
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View("Website", _data.GetDashboard());
        }

        // Glassmorphism admin login page for CRM portal access
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction(nameof(Dashboard));
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // Validates admin credentials and issues encrypted authentication cookie
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
        {
            var expectedUser = _config["AdminAuth:Username"] ?? "admin@schoolcrm.in";
            var expectedPass = _config["AdminAuth:Password"] ?? "Admin@123";

            if (string.Equals(username?.Trim(), expectedUser, StringComparison.OrdinalIgnoreCase) && password == expectedPass)
            {
                var claims = new List<Claim>
                {
                    new(ClaimTypes.Name, expectedUser),
                    new(ClaimTypes.Role, "Admin")
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.Error = "Invalid username or password.";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Index));
        }

        // Admin CRM dashboard with live school stats, payroll, hostel, and birthday alerts
        [Authorize]
        public IActionResult Dashboard()
        {
            return View("Index", _data.GetDashboard());
        }

        // Captures public admission inquiry and logs an SMS/Email alert into the CRM
        [AllowAnonymous]
        [HttpPost]
        public IActionResult SubmitInquiry(string studentName, string targetClass, string parentPhone, string parentEmail, string message)
        {
            if (!string.IsNullOrWhiteSpace(studentName))
            {
                _notify.SendAlert(
                    "SMS + Email",
                    "Admission Inquiry",
                    studentName.Trim(),
                    parentPhone?.Trim() ?? "",
                    parentEmail?.Trim() ?? "",
                    $"New Admission Inquiry for {studentName.Trim()} (Class {targetClass}). Note: {message}"
                );
                TempData["Toast"] = $"Thank you! Admission inquiry for {studentName.Trim()} submitted. Our office will contact you shortly.";
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public IActionResult Students()
        {
            ViewBag.Rooms = _data.GetHostelRooms();
            return View(_data.GetStudents());
        }

        // Enrolls a new student, assigns hostel bed if selected, and sends admission confirmation
        [Authorize]
        [HttpPost]
        public IActionResult AddStudent(string fullName, string classSection, DateTime dateOfBirth, string parentPhone, string parentEmail, bool isHostelResident, string hostelRoomNo, string feeStatus)
        {
            if (!string.IsNullOrWhiteSpace(fullName))
            {
                var student = new Student
                {
                    FullName = fullName.Trim(),
                    ClassSection = string.IsNullOrWhiteSpace(classSection) ? "10-A" : classSection.Trim(),
                    DateOfBirth = dateOfBirth == default ? new DateTime(2012, 1, 1) : dateOfBirth,
                    ParentPhone = parentPhone?.Trim() ?? "",
                    ParentEmail = parentEmail?.Trim() ?? "",
                    IsHostelResident = isHostelResident,
                    HostelRoomNo = isHostelResident && !string.IsNullOrWhiteSpace(hostelRoomNo) ? hostelRoomNo : "-",
                    FeeStatus = string.IsNullOrWhiteSpace(feeStatus) ? "Paid" : feeStatus
                };
                _data.AddStudent(student);
                _notify.SendAlert("SMS + Email", "Admission Confirmation", student.FullName, student.ParentPhone, student.ParentEmail,
                    $"Welcome {student.FullName}! Admission confirmed ({student.AdmissionNo}, Class {student.ClassSection}).");
                TempData["Toast"] = $"Student {student.FullName} admitted & welcome SMS/Email logged.";
            }
            return RedirectToAction(nameof(Students));
        }

        [Authorize]
        public IActionResult Staff()
        {
            return View(_data.GetStaff());
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddStaff(string fullName, string role, string department, DateTime dateOfBirth, string phone, string email, decimal baseSalary)
        {
            if (!string.IsNullOrWhiteSpace(fullName))
            {
                _data.AddStaff(new StaffMember
                {
                    FullName = fullName.Trim(),
                    Role = string.IsNullOrWhiteSpace(role) ? "Teacher" : role.Trim(),
                    Department = string.IsNullOrWhiteSpace(department) ? "General" : department.Trim(),
                    DateOfBirth = dateOfBirth == default ? new DateTime(1990, 1, 1) : dateOfBirth,
                    Phone = phone?.Trim() ?? "",
                    Email = email?.Trim() ?? "",
                    BaseSalary = baseSalary > 0 ? baseSalary : 35000,
                    DaysPresent = 26,
                    TotalWorkingDays = 26
                });
                TempData["Toast"] = $"Staff member {fullName} added.";
            }
            return RedirectToAction(nameof(Staff));
        }

        // Toggles monthly salary disbursement status and notifies staff via SMS/Email on payment
        [Authorize]
        [HttpPost]
        public IActionResult ToggleSalaryPaid(int id)
        {
            _data.ToggleSalaryPaid(id);
            var emp = _data.GetStaff().FirstOrDefault(s => s.Id == id);
            if (emp != null && emp.SalaryPaid)
            {
                _notify.SendAlert("SMS + Email", "Salary Credited", emp.FullName, emp.Phone, emp.Email,
                    $"Dear {emp.FullName}, your monthly salary of Rs. {emp.NetPayableSalary:N0} has been processed.");
            }
            TempData["Toast"] = "Salary status updated.";
            return RedirectToAction(nameof(Staff));
        }

        [Authorize]
        public IActionResult Attendance()
        {
            ViewBag.Staff = _data.GetStaff();
            return View(_data.GetStudents());
        }

        // Marks student attendance and triggers automatic parent SMS/Email alert when Absent
        [Authorize]
        [HttpPost]
        public IActionResult MarkStudentAttendance(int id, string status)
        {
            _data.UpdateStudentAttendance(id, status);
            if (status == "Absent")
            {
                var st = _data.GetStudents().FirstOrDefault(s => s.Id == id);
                if (st != null)
                {
                    _notify.SendAlert("SMS + Email", "Absent Alert", $"{st.FullName} (Parent)", st.ParentPhone, st.ParentEmail,
                        $"Alert: {st.FullName} (Class {st.ClassSection}) is marked Absent today ({DateTime.Today:dd MMM yyyy}).");
                }
            }
            TempData["Toast"] = $"Student attendance marked as {status}.";
            return RedirectToAction(nameof(Attendance));
        }

        [Authorize]
        [HttpPost]
        public IActionResult MarkStaffAttendance(int id, string status)
        {
            _data.UpdateStaffAttendance(id, status);
            TempData["Toast"] = $"Staff attendance marked as {status}.";
            return RedirectToAction(nameof(Attendance));
        }

        // Displays lecture timetable and syllabus topic tracker
        [Authorize]
        public IActionResult Lectures()
        {
            ViewBag.Staff = _data.GetStaff();
            return View(_data.GetLectures());
        }

        // Schedules a new lecture with assigned teacher, class, time slot, and topic
        [Authorize]
        [HttpPost]
        public IActionResult AddLecture(string subject, string teacherName, string classSection, string dayOfWeek, string timeSlot, string roomNo, string topic)
        {
            if (!string.IsNullOrWhiteSpace(subject))
            {
                _data.AddLecture(new LectureSession
                {
                    Subject = subject.Trim(),
                    TeacherName = string.IsNullOrWhiteSpace(teacherName) ? "Faculty" : teacherName.Trim(),
                    ClassSection = string.IsNullOrWhiteSpace(classSection) ? "10-A" : classSection.Trim(),
                    DayOfWeek = string.IsNullOrWhiteSpace(dayOfWeek) ? "Monday" : dayOfWeek,
                    TimeSlot = string.IsNullOrWhiteSpace(timeSlot) ? "09:00 AM - 09:45 AM" : timeSlot.Trim(),
                    RoomNo = string.IsNullOrWhiteSpace(roomNo) ? "Room 101" : roomNo.Trim(),
                    Topic = topic?.Trim() ?? "Regular Syllabus",
                    Status = "Scheduled"
                });
                TempData["Toast"] = $"Lecture '{subject.Trim()}' scheduled for Class {classSection}.";
            }
            return RedirectToAction(nameof(Lectures));
        }

        // Toggles lecture completion status (Scheduled / Completed)
        [Authorize]
        [HttpPost]
        public IActionResult ToggleLectureStatus(int id)
        {
            _data.ToggleLectureStatus(id);
            TempData["Toast"] = "Lecture status updated.";
            return RedirectToAction(nameof(Lectures));
        }

        [Authorize]
        public IActionResult Hostel()
        {
            ViewBag.Students = _data.GetStudents();
            return View(_data.GetHostelRooms());
        }

        [Authorize]
        [HttpPost]
        public IActionResult AllocateRoom(int studentId, string roomNo)
        {
            var ok = _data.AllocateHostelRoom(studentId, roomNo);
            TempData["Toast"] = ok ? $"Room {roomNo} allocated successfully." : "Room allocation failed (check capacity).";
            return RedirectToAction(nameof(Hostel));
        }

        [Authorize]
        public IActionResult Notifications()
        {
            ViewBag.Students = _data.GetStudents();
            ViewBag.Staff = _data.GetStaff();
            return View(_data.GetNotifications());
        }

        [Authorize]
        [HttpPost]
        public IActionResult SendNotification(string channel, string category, string recipientName, string phone, string email, string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                _notify.SendAlert(channel ?? "SMS + Email", category ?? "General", recipientName ?? "Recipient", phone ?? "", email ?? "", message.Trim());
                TempData["Toast"] = $"{channel} notification dispatched to {recipientName}.";
            }
            return RedirectToAction(nameof(Notifications));
        }

        [Authorize]
        [HttpPost]
        public IActionResult SendBirthdayWishes(string? returnTo)
        {
            int sent = _notify.SendTodayBirthdayWishes();
            TempData["Toast"] = sent > 0
                ? $"Birthday wishes sent via SMS + Email to {sent} celebrant(s)!"
                : "No birthdays scheduled for today.";
            return returnTo == "Notifications" ? RedirectToAction(nameof(Notifications)) : RedirectToAction(nameof(Dashboard));
        }
    }
}
