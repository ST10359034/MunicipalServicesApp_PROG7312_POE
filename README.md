# Municipal Services — Citizen Engagement App (Part 1)

Windows Forms (.NET Framework 4.8) application for citizen reporting of municipal service issues.

This repository implements **Task 2 – Part 1** from the brief. On startup the app shows **three tasks**, with **only “Report Issues” enabled**. The other two menu items are visible but disabled for later parts.

---

## Table of Contents

* [Key Features](#key-features)
* [How This Meets The Assignment](#how-this-meets-the-assignment)
* [Tech Stack](#tech-stack)
* [Project Structure](#project-structure)
* [Build and Run](#build-and-run)
* [Using the Application](#using-the-application)
* [Data Model and Data Structures](#data-model-and-data-structures)
* [Event Handling Implemented](#event-handling-implemented)
* [Responsiveness and Design](#responsiveness-and-design)
* [Rubric Alignment (Quick Map)](#rubric-alignment-quick-map)
* [Packaging for Submission (ZIP)](#packaging-for-submission-zip)
* [Troubleshooting](#troubleshooting)
* [Roadmap (Part 2 / PoE)](#roadmap-part-2--poe)
* [License](#license)

---

## Key Features

* **Main Menu (on startup)**
  * **Report Issues** (implemented)
  * **Local Events & Announcements** (disabled placeholder)
  * **Service Request Status** (disabled placeholder)

* **Report Issues form**
  * **Location** (TextBox)
  * **Category** (ComboBox)
  * **Description** (RichTextBox)
  * **Attach media…** using OpenFileDialog (multi-select; images and common documents)
  * **Submit** button creates a ticket (GUID) and shows staged progress
  * **Back** buttons (header and bottom)
  * **Status bar** messages and **ErrorProvider** validation

* **User engagement**
  * Rotating encouragement tips (Timer)
  * ProgressBar stages: **Submitted → Triaged → Assigned**

* **Responsive layout and polish**
  * **F11** toggles full screen on all forms
  * Centered “card” layout scales to ~60% of window width (clamped 640–1100 px)
  * Description box grows vertically on taller windows
  * Rounded main-menu buttons and subtle card shadow on the report form

* **No external NuGet packages** required (runs offline on a clean Windows machine)

---

## How This Meets The Assignment

* **Startup with 3 tasks; only “Report Issues” enabled** — implemented.
* **Prompt for details** — Location (TextBox), Category (ComboBox), Description (RichTextBox).
* **Allow media attachment** — OpenFileDialog for images/docs; multi-select; paths listed.
* **Submit button** — validates, creates issue with GUID, shows success and staged progress.
* **Chosen user engagement strategy** — rotating encouragement label + ProgressBar.
* **Navigation** — Back to main menu buttons.
* **Data structure** — List<Issue> via a simple IssueStore.
* **Readme** — this document explains compile, run, and usage as required.

---

## Tech Stack

* **Language:** C# 7.3  
* **Framework:** .NET Framework 4.8  
* **UI:** Windows Forms  
* **IDE:** Visual Studio 2022 (recommended)

---

## Project Structure

MunicipalServicesApp/  
• Controls/  
 • RoundedButton.cs — rounded modern button for main menu  
 • ShadowPanel.cs — rounded “card” with subtle shadow  
• Data/  
 • IssueStore.cs — static List<Issue> repository  
• Models/  
 • Issue.cs — Issue model and status stages  
• Forms/  
 • FormMain.cs — main menu logic (events, fullscreen, responsive heights)  
 • FormMain.Designer.cs  
 • FormReportIssue.cs — event handlers, validation, centered responsive layout  
 • FormReportIssue.Designer.cs  
• Program.cs  
• App.config  
• MunicipalServicesApp.csproj  
• README.md

---

## Build and Run

1. Install **Visual Studio 2022** on Windows with the **.NET Framework 4.8 Developer Pack**.  
2. Open `MunicipalServicesApp.sln`.  
3. In Solution Explorer, right-click **MunicipalServicesApp** → **Set as Startup Project**.  
4. Build: **Build → Build Solution** (Ctrl+Shift+B).  
5. Run: **Debug → Start Without Debugging** (Ctrl+F5).

**From a ZIP**

* Unzip the project anywhere (avoid restricted OneDrive folders if possible).  
* Open the solution and follow steps 3–5. No package restore required.

---

## Using the Application

1. Launch the app to the **Main Menu**.  
2. Click **Report Issues**.  
3. Enter:
   * **Location** — street/intersection/landmark.
   * **Category** — Sanitation, Roads, Water & Utilities, Street Lighting, Illegal Dumping, Other.
   * **Description** — clear explanation of the problem.
4. Click **Attach media…** to select one or more files (images/docs). Paths are listed.  
5. Click **Submit**. A ticket with a **GUID** is created and stored in memory. The **ProgressBar** advances **Submitted → Triaged → Assigned** and a success message is shown.  
6. Use **Back** to return to the **Main Menu**.  
7. Press **F11** any time to toggle **full screen**.

---

## Data Model and Data Structures

**Issue fields**

* Id (Guid)  
* Location (string)  
* Category (string)  
* Description (string)  
* Attachments (List<string> of file paths)  
* CreatedAt (DateTime)  
* StatusHistory (List<IssueStage> with Submitted, Triaged, Assigned)

**Repository**

* `IssueStore` maintains a static `List<Issue>` for the session.  
* Methods: `Add(Issue)` for storage and `All` as a read-only view.

---

## Event Handling Implemented

* **Main Menu**
  * Report button click → open report form  
  * View → Full Screen and **F11** → toggle borderless full screen  
  * File → Exit → close app; Help → About → show app info

* **Report Issues Form**
  * Attach media click → OpenFileDialog (multi-select; image/doc filters)  
  * Submit click → validate, create `Issue`, add to `IssueStore`, animate ProgressBar, confirm success  
  * Back buttons (header and footer) → close form  
  * Timer → rotate encouragement tips  
  * **F11** → toggle full screen on the form

---

## Responsiveness and Design

* **Centered card layout** using spacer columns; core controls remain centered at any width.  
* **Width scaling** ~60% of window width with sensible lower/upper bounds (640–1100 px).  
* **Vertical growth** for the Description area on tall windows.  
* **Rounded main menu buttons** with hover/press feedback; extra padding prevents clipping.  
* **Consistent palette** and clear labels; feedback via StatusStrip, ErrorProvider, and MessageBox.

---

## Rubric Alignment (Quick Map)

* **App functionality (main menu)** — Implemented; only Report Issues enabled; stable.  
* **Report Issues page** — Fully implemented with required inputs, validation, and submit flow.  
* **User input** — Location, Category, Description captured correctly.  
* **Media attachment** — Working multi-select OpenFileDialog with filters and list display.  
* **User engagement strategy** — Encouragement label + staged ProgressBar.  
* **Data structures** — `List<Issue>` used consistently via `IssueStore`.  
* **Readme quality** — Complete compile, run, and usage instructions.  
* **Design** — Consistency, clarity, feedback, and responsiveness addressed.

---

## Packaging for Submission (ZIP)

1. In Visual Studio, **Clean** and then **Build** the solution.  
2. Zip the **project folder** (you may exclude `bin`, `obj`, `.vs` to reduce size).  
3. Ensure **README.md** is at the repository root so it displays on GitHub.

---

## Troubleshooting

* **Targeting .NET 4.8 not available** — install the **.NET Framework 4.8 Developer Pack** and reopen the solution.  
* **Designer doesn’t show custom controls** — build once to load control types.  
* **Rounded buttons look clipped** — ensure latest responsive padding/row-height logic is present in FormMain.  
* **File dialog filters** — switch to “All files (*.*)” or adjust the filter string if needed.

---

## Roadmap (Part 2 / PoE)

* Persistence to disk (JSON or SQLite) for issues and attachment metadata.  
* Implement **Local Events & Announcements**.  
* Implement **Service Request Status** with filtering and updates.  
* Optional **View All Issues** and export to **CSV/PDF**.

---

## License

Academic/educational use for PROG7312 submission. Not licensed for commercial use.
