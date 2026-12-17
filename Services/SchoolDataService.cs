using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Services
{
    public class SchoolDataService
    {
        private readonly string _dataFilePath;
        private readonly object _lock = new();
        private SchoolDataStore _store;

        public SchoolDataService(IWebHostEnvironment env)
        {
            var appData = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(appData);
            _dataFilePath = Path.Combine(appData, "school_data.json");
            _store = LoadOrSeed();
        }

        private SchoolDataStore LoadOrSeed()
        {
            if (File.Exists(_dataFilePath))
            {
                try
                {
                    var json = File.ReadAllText(_dataFilePath);
                    var loaded = JsonSerializer.Deserialize<SchoolDataStore>(json);
                    if (loaded != null && loaded.Students.Count > 0)
                        return loaded;
                }
                catch
                {
                    // Fall back to fresh seed if JSON is corrupt
                }
            }

            var today = DateTime.Today;
            var seed = new SchoolDataStore
            {
                Students = new List<Student>
                {
                    new() { Id = 1, AdmissionNo = "ADM-2026-001", FullName = "Aarav Sharma", ClassSection = "10-A", DateOfBirth = new DateTime(2011, today.Month, today.Day), ParentPhone = "+91-9876543210", ParentEmail = "sharma.parent@example.com", IsHostelResident = true, HostelRoomNo = "H1-101", FeeStatus = "Paid", TodayAttendance = "Present" },
                    new() { Id = 2, AdmissionNo = "ADM-2026-002", FullName = "Ananya Verma", ClassSection = "10-A", DateOfBirth = new DateTime(2011, 8, 14), ParentPhone = "+91-9811122233", ParentEmail = "verma.family@example.com", IsHostelResident = false, HostelRoomNo = "-", FeeStatus = "Paid", TodayAttendance = "Present" },
                    new() { Id = 3, AdmissionNo = "ADM-2026-003", FullName = "Rohan Bisht", ClassSection = "9-B", DateOfBirth = new DateTime(2012, 3, 22), ParentPhone = "+91-9755544433", ParentEmail = "bisht.home@example.com", IsHostelResident = true, HostelRoomNo = "H1-102", FeeStatus = "Pending", TodayAttendance = "Absent" },
                    new() { Id = 4, AdmissionNo = "ADM-2026-004", FullName = "Kavya Joshi", ClassSection = "12-Sci", DateOfBirth = new DateTime(2009, 11, 5), ParentPhone = "+91-9897012345", ParentEmail = "joshi.parents@example.com", IsHostelResident = true, HostelRoomNo = "G1-201", FeeStatus = "Paid", TodayAttendance = "Present" }
                },
                Staff = new List<StaffMember>
                {
                    new() { Id = 1, EmployeeCode = "EMP-101", FullName = "Rajeshwar Pant", Role = "Senior Mathematics Teacher", Department = "Mathematics", DateOfBirth = new DateTime(1986, today.Month, today.Day), Phone = "+91-9412011223", Email = "r.pant@schoolcrm.in", BaseSalary = 48000, DaysPresent = 25, TotalWorkingDays = 26, SalaryPaid = false, TodayAttendance = "Present" },
                    new() { Id = 2, EmployeeCode = "EMP-102", FullName = "Meera Rawat", Role = "Computer Science HOD", Department = "Computer Science", DateOfBirth = new DateTime(1989, 5, 19), Phone = "+91-9412099887", Email = "meera.cs@schoolcrm.in", BaseSalary = 55000, DaysPresent = 26, TotalWorkingDays = 26, SalaryPaid = true, TodayAttendance = "Present" },
                    new() { Id = 3, EmployeeCode = "EMP-103", FullName = "Suresh Negi", Role = "Hostel Warden", Department = "Administration", DateOfBirth = new DateTime(1982, 10, 2), Phone = "+91-9760011223", Email = "warden@schoolcrm.in", BaseSalary = 34000, DaysPresent = 24, TotalWorkingDays = 26, SalaryPaid = false, TodayAttendance = "Present" }
                },
                HostelRooms = new List<HostelRoom>
                {
                    new() { RoomNo = "H1-101", BlockName = "Himalaya Boys Block", Capacity = 4, OccupiedCount = 1, OccupantNames = new() { "Aarav Sharma" } },
                    new() { RoomNo = "H1-102", BlockName = "Himalaya Boys Block", Capacity = 4, OccupiedCount = 1, OccupantNames = new() { "Rohan Bisht" } },
                    new() { RoomNo = "G1-201", BlockName = "Sharda Girls Block", Capacity = 4, OccupiedCount = 1, OccupantNames = new() { "Kavya Joshi" } },
                    new() { RoomNo = "G1-202", BlockName = "Sharda Girls Block", Capacity = 4, OccupiedCount = 0, OccupantNames = new() }
                },
                Notifications = new List<NotificationLog>
                {
                    new() { Id = 1, Channel = "SMS + Email", Category = "Attendance", RecipientName = "Rohan Bisht (Parent)", TargetContact = "+91-9755544433", Message = "Dear Parent, Rohan Bisht (9-B) is marked Absent today.", SentAt = DateTime.Now.AddHours(-2), Status = "Delivered" }
                },
                Lectures = new List<LectureSession>
                {
                    new() { Id = 1, Subject = "Mathematics", TeacherName = "Rajeshwar Pant", ClassSection = "10-A", DayOfWeek = "Monday", TimeSlot = "09:00 AM - 09:45 AM", RoomNo = "Room 101", Topic = "Quadratic Equations & Applications", Status = "Completed" },
                    new() { Id = 2, Subject = "Computer Science", TeacherName = "Meera Rawat", ClassSection = "12-Sci", DayOfWeek = "Monday", TimeSlot = "10:00 AM - 10:45 AM", RoomNo = "CS Lab 1", Topic = "C# Object-Oriented Programming & SQL", Status = "Scheduled" },
                    new() { Id = 3, Subject = "Physics", TeacherName = "Rajeshwar Pant", ClassSection = "9-B", DayOfWeek = "Tuesday", TimeSlot = "11:00 AM - 11:45 AM", RoomNo = "Lab 2", Topic = "Laws of Motion & Friction", Status = "Scheduled" }
                }
            };

            SaveUnsafe(seed);
            return seed;
        }

        private void SaveUnsafe(SchoolDataStore store)
        {
            var json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dataFilePath, json);
        }

        public DashboardViewModel GetDashboard()
        {
            lock (_lock)
            {
                return new DashboardViewModel
                {
                    TotalStudents = _store.Students.Count,
                    TotalStaff = _store.Staff.Count,
                    PresentStudentsToday = _store.Students.Count(s => s.TodayAttendance == "Present"),
                    PresentStaffToday = _store.Staff.Count(s => s.TodayAttendance == "Present"),
                    HostelOccupiedBeds = _store.HostelRooms.Sum(r => r.OccupiedCount),
                    HostelTotalBeds = _store.HostelRooms.Sum(r => r.Capacity),
                    MonthlyPayrollTotal = _store.Staff.Sum(s => s.NetPayableSalary),
                    NotificationsSentCount = _store.Notifications.Count,
                    BirthdayStudents = _store.Students.Where(s => s.IsBirthdayToday).ToList(),
                    BirthdayStaff = _store.Staff.Where(s => s.IsBirthdayToday).ToList(),
                    RecentNotifications = _store.Notifications.OrderByDescending(n => n.SentAt).Take(6).ToList()
                };
            }
        }

        public List<Student> GetStudents() { lock (_lock) return _store.Students.ToList(); }
        public List<StaffMember> GetStaff() { lock (_lock) return _store.Staff.ToList(); }
        public List<HostelRoom> GetHostelRooms() { lock (_lock) return _store.HostelRooms.ToList(); }
        public List<NotificationLog> GetNotifications() { lock (_lock) return _store.Notifications.OrderByDescending(n => n.SentAt).ToList(); }
        public List<LectureSession> GetLectures() { lock (_lock) return (_store.Lectures ??= new()).ToList(); }

        // Adds a new lecture slot to the school timetable and persists to JSON store
        public void AddLecture(LectureSession lecture)
        {
            lock (_lock)
            {
                _store.Lectures ??= new();
                lecture.Id = _store.Lectures.Count > 0 ? _store.Lectures.Max(l => l.Id) + 1 : 1;
                _store.Lectures.Add(lecture);
                SaveUnsafe(_store);
            }
        }

        // Toggles a scheduled lecture between Scheduled and Completed
        public void ToggleLectureStatus(int id)
        {
            lock (_lock)
            {
                var lec = (_store.Lectures ??= new()).FirstOrDefault(l => l.Id == id);
                if (lec != null)
                {
                    lec.Status = lec.Status == "Completed" ? "Scheduled" : "Completed";
                    SaveUnsafe(_store);
                }
            }
        }

        public void AddStudent(Student student)
        {
            lock (_lock)
            {
                student.Id = _store.Students.Count > 0 ? _store.Students.Max(s => s.Id) + 1 : 1;
                student.AdmissionNo = $"ADM-{DateTime.Now.Year}-{student.Id:D3}";
                if (student.IsHostelResident && !string.IsNullOrWhiteSpace(student.HostelRoomNo) && student.HostelRoomNo != "-")
                {
                    var room = _store.HostelRooms.FirstOrDefault(r => r.RoomNo == student.HostelRoomNo);
                    if (room != null && room.OccupiedCount < room.Capacity)
                    {
                        room.OccupiedCount++;
                        room.OccupantNames.Add(student.FullName);
                    }
                }
                _store.Students.Add(student);
                SaveUnsafe(_store);
            }
        }

        public void AddStaff(StaffMember staff)
        {
            lock (_lock)
            {
                staff.Id = _store.Staff.Count > 0 ? _store.Staff.Max(s => s.Id) + 1 : 1;
                staff.EmployeeCode = $"EMP-{100 + staff.Id}";
                _store.Staff.Add(staff);
                SaveUnsafe(_store);
            }
        }

        public void UpdateStudentAttendance(int id, string status)
        {
            lock (_lock)
            {
                var s = _store.Students.FirstOrDefault(x => x.Id == id);
                if (s != null) { s.TodayAttendance = status; SaveUnsafe(_store); }
            }
        }

        public void UpdateStaffAttendance(int id, string status)
        {
            lock (_lock)
            {
                var st = _store.Staff.FirstOrDefault(x => x.Id == id);
                if (st != null) { st.TodayAttendance = status; SaveUnsafe(_store); }
            }
        }

        public void ToggleSalaryPaid(int id)
        {
            lock (_lock)
            {
                var st = _store.Staff.FirstOrDefault(x => x.Id == id);
                if (st != null) { st.SalaryPaid = !st.SalaryPaid; SaveUnsafe(_store); }
            }
        }

        // Thread-safe hostel transfer: frees bed in previous room before assigning target room
        public bool AllocateHostelRoom(int studentId, string roomNo)
        {
            lock (_lock)
            {
                var student = _store.Students.FirstOrDefault(s => s.Id == studentId);
                var targetRoom = _store.HostelRooms.FirstOrDefault(r => r.RoomNo == roomNo);
                if (student == null || targetRoom == null || targetRoom.OccupiedCount >= targetRoom.Capacity)
                    return false;

                if (student.IsHostelResident && !string.IsNullOrWhiteSpace(student.HostelRoomNo))
                {
                    var oldRoom = _store.HostelRooms.FirstOrDefault(r => r.RoomNo == student.HostelRoomNo);
                    if (oldRoom != null && oldRoom.OccupantNames.Remove(student.FullName))
                        oldRoom.OccupiedCount = Math.Max(0, oldRoom.OccupiedCount - 1);
                }

                student.IsHostelResident = true;
                student.HostelRoomNo = roomNo;
                targetRoom.OccupiedCount++;
                targetRoom.OccupantNames.Add(student.FullName);
                SaveUnsafe(_store);
                return true;
            }
        }

        public void LogNotification(NotificationLog log)
        {
            lock (_lock)
            {
                log.Id = _store.Notifications.Count > 0 ? _store.Notifications.Max(n => n.Id) + 1 : 1;
                log.SentAt = DateTime.Now;
                _store.Notifications.Add(log);
                SaveUnsafe(_store);
            }
        }
    }
}
