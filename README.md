# Holy Child Public School — Website & School Management CRM

A full-stack **Public School Website & Admin CRM Portal** built with **C# and ASP.NET Core MVC (.NET 10)**.

## Technologies Used
- **Backend & Framework:** C#, ASP.NET Core MVC (.NET 10), Dependency Injection
- **Security & Authentication:** ASP.NET Core Cookie Authentication (`[Authorize]` / `[AllowAnonymous]` role-based access control)
- **Frontend & UI:** Razor Views (`.cshtml`), HTML5, CSS3 (Bright Responsive Public School Theme + 3D Mouse-Parallax Hero Slider + Glassmorphism Admin CRM Dashboard), Vanilla JavaScript
- **Notifications & Integrations:** `System.Net.Mail` SMTP Email Dispatch + SMS Alert & Automated Birthday Wishes Service
- **Persistence:** Thread-safe JSON-backed `SchoolDataService` (`App_Data/school_data.json` — zero external DB setup required)

## Key Modules
1. **Public School Website (`/`):**
   - Multi-dropdown navigation (`Home`, `About Us`, `Academics`, `Campus Life`, `Notices`, `Admissions`, `Admin CRM Login`)
   - Interactive 3D mouse-tilt campus showcase slider
   - Academic Wings, Campus & Hostel Overview, Live Notice Board, and Online Admission Inquiry form (auto-logged into CRM)
2. **Protected Admin CRM Portal (`/Home/Dashboard`):**
   - **Dashboard:** Live student/staff attendance, hostel occupancy, monthly payroll summary, and today's birthday celebrants
   - **Students & Admission:** Student enrollment, parent contacts, fee tracking, and admission confirmation alerts
   - **Faculty & Teacher Salary:** Attendance-linked net payable salary calculation and 1-click Pay & Notify
   - **Daily Attendance:** Student & Staff attendance with automatic parent SMS/Email alerts when marked Absent
   - **Lecture & Timetable Management:** Subject, teacher, class, time slot, room/lab scheduling, and syllabus topic completion tracking
   - **Hostel Management:** Boys & Girls hostel blocks, bed capacity tracking, and room transfers
   - **SMS / Email & Birthday Wishes:** Custom alert composer, 1-click Birthday Wishes for students & staff, and delivery logs

## Demo Admin Credentials
- **Login URL:** `/Home/Login`
- **Username:** `admin@schoolcrm.in`
- **Password:** `Admin@123`

## Run Locally
```bash
dotnet run
```
Then open `http://localhost:5155` in your browser.
