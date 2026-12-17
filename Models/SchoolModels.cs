using System;
using System.Collections.Generic;

namespace SchoolManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string AdmissionNo { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ClassSection { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string ParentPhone { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public bool IsHostelResident { get; set; }
        public string HostelRoomNo { get; set; } = "-";
        public string FeeStatus { get; set; } = "Paid";
        public string TodayAttendance { get; set; } = "Present";

        // Checks whether the student's birth month and day match today's date
        public bool IsBirthdayToday =>
            DateOfBirth.Month == DateTime.Today.Month && DateOfBirth.Day == DateTime.Today.Day;
    }

    public class StaffMember
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Teacher";
        public string Department { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public int DaysPresent { get; set; } = 24;
        public int TotalWorkingDays { get; set; } = 26;
        public bool SalaryPaid { get; set; }
        public string TodayAttendance { get; set; } = "Present";

        // Pro-rates base monthly salary based on DaysPresent out of TotalWorkingDays
        public decimal NetPayableSalary =>
            TotalWorkingDays > 0 ? Math.Round(BaseSalary * DaysPresent / TotalWorkingDays, 0) : BaseSalary;

        // Checks whether the student's birth month and day match today's date
        public bool IsBirthdayToday =>
            DateOfBirth.Month == DateTime.Today.Month && DateOfBirth.Day == DateTime.Today.Day;
    }

    public class HostelRoom
    {
        public string RoomNo { get; set; } = string.Empty;
        public string BlockName { get; set; } = string.Empty;
        public int Capacity { get; set; } = 4;
        public int OccupiedCount { get; set; }
        public List<string> OccupantNames { get; set; } = new();
    }

    public class NotificationLog
    {
        public int Id { get; set; }
        public string Channel { get; set; } = "SMS + Email";
        public string Category { get; set; } = "General";
        public string RecipientName { get; set; } = string.Empty;
        public string TargetContact { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Delivered";
    }

    public class SchoolDataStore
    {
        public List<Student> Students { get; set; } = new();
        public List<StaffMember> Staff { get; set; } = new();
        public List<HostelRoom> HostelRooms { get; set; } = new();
        public List<NotificationLog> Notifications { get; set; } = new();
        public List<LectureSession> Lectures { get; set; } = new();
    }

    public class LectureSession
    {
        public int Id { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string TeacherName { get; set; } = string.Empty;
        public string ClassSection { get; set; } = string.Empty;
        public string DayOfWeek { get; set; } = "Monday";
        public string TimeSlot { get; set; } = "09:00 AM - 09:45 AM";
        public string RoomNo { get; set; } = "Room 101";
        public string Topic { get; set; } = string.Empty;
        public string Status { get; set; } = "Scheduled";
    }

    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int TotalStaff { get; set; }
        public int PresentStudentsToday { get; set; }
        public int PresentStaffToday { get; set; }
        public int HostelOccupiedBeds { get; set; }
        public int HostelTotalBeds { get; set; }
        public decimal MonthlyPayrollTotal { get; set; }
        public int NotificationsSentCount { get; set; }
        public List<Student> BirthdayStudents { get; set; } = new();
        public List<StaffMember> BirthdayStaff { get; set; } = new();
        public List<NotificationLog> RecentNotifications { get; set; } = new();
    }
}
