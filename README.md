# FAQs Application

A dynamic Frequently Asked Questions (FAQs) web application built with **ASP.NET Core MVC** and **Entity Framework Core**. This application allows users to browse, filter, and search through categorized questions and answers seamlessly.

This project demonstrates multi-criteria filtering (by Topic and Category), custom attribute/convention-based routing with lowercase URLs and trailing slashes, relational data modeling, and responsive UI design using Bootstrap.

## 📋 Table of Contents

* [Features](#-features)

* [Technologies Used](#-technologies-used)

* [Prerequisites](#-prerequisites)

* [Getting Started](#-getting-started)

* [Usage](#-usage)

* [Project Structure](#-project-structure)

* [Future Improvements](#-future-improvements)

* [License](#-license)

## ✨ Features

* **Topic & Category Filtering:** Users can filter FAQs dynamically by specific **Topics** (e.g., Bootstrap, C#, JavaScript) via the top navigation bar or by **Categories** (e.g., General, History) via the sidebar.

* **Combined Filtering:** Supports filtering by both Topic and Category simultaneously (e.g., viewing only *History* questions related to *C#*).

* **Clean, SEO-Friendly URLs:** Configured with custom routing rules to generate clean, lowercase URLs with trailing slashes (e.g., `/topic/csharp/category/general/`).

* **Database Seeding:** Pre-populated with initial Topics, Categories, and FAQs using Entity Framework Core's `HasData` configuration.

* **Responsive Layout:** Styled with Bootstrap 5, featuring a clean navigation bar, category sidebar, and structured list groups for easy reading across all devices.

## 🛠 Technologies Used

* **Framework:** ASP.NET Core MVC (.NET 8.0 / .NET 9.0)

* **Language:** C#

* **Database & ORM:** Entity Framework Core (Code-First approach) with SQL Server / SQLite

* **Frontend:** Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5

## 📦 Prerequisites

Before running this project locally, ensure you have the following installed:

* [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)

* [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or LocalDB)

* An IDE such as [Visual Studio 2022](https://visualstudio.microsoft.com/), [JetBrains Rider](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/)

## 🚀 Getting Started

1. **Clone the repository:**

   ```
   git clone https://github.com/shagiya17/FAQs-App.git
   cd FAQs-App
   
   ```

2. **Configure the Database Connection:**
   Open `appsettings.json` and verify or update the `ConnectionStrings` section to match your local SQL Server instance:

   ```
   "ConnectionStrings": {
     "FaqsContext": "Server=(localdb)\\mssqllocaldb;Database=FaqsDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   
   ```

3. **Apply Database Migrations:**
   Run the following command to create the database and seed the initial Topics, Categories, and FAQs:

   ```
   dotnet ef database update
   
   ```

   *(Note: In Visual Studio, you can run `Update-Database` in the Package Manager Console).*

4. **Run the application:**

   ```
   dotnet run
   
   ```

5. **Access the app:**
   Open your browser and navigate to `https://localhost:5001` or `http://localhost:5000` (check your terminal output for the exact port number).

## 💻 Usage

* **View All FAQs:** Upon loading the home page, all available questions and answers are displayed along with their associated Topic and Category tags.

* **Filter by Topic:** Click any topic link in the top navigation bar (or click **All FAQs** to reset filters).

* **Filter by Category:** Click any category in the left-hand list group to narrow down the displayed questions.

* **Combine Filters:** Select a Topic first, then click a Category (or vice versa) to view questions matching both criteria.

## 📁 Project Structure

```
FaqsApp/
├── Controllers/
│   └── HomeController.cs          # Handles filtering logic by Topic and Category
├── Models/
│   ├── FAQ.cs                     # FAQ entity model (Question, Answer, Foreign Keys)
│   ├── Topic.cs                   # Topic entity model (e.g., C#, Bootstrap)
│   ├── Category.cs                # Category entity model (e.g., General, History)
│   └── FaqsContext.cs             # EF Core DbContext and initial seed data
├── Migrations/                    # EF Core database migration files
├── Views/
│   ├── Home/
│   │   └── Index.cshtml           # Main view displaying topic navbar, category sidebar, and FAQ list
│   └── Shared/
│       └── _Layout.cshtml         # Common layout wrapper (Bootstrap, Header, Footer)
├── wwwroot/
│   ├── css/                       # Custom stylesheets
│   └── lib/                       # Client-side libraries (Bootstrap, jQuery)
├── appsettings.json               # Database connection strings and app settings
└── Program.cs                     # Service registration (DbContext, Lowercase URL routing)

```

## 🔮 Future Improvements

* \[ \] Add a keyword search bar to search within question titles and answers.

* \[ \] Implement an Admin portal (CRUD operations) to add, edit, or delete FAQs, Topics, and Categories.

* \[ \] Add accordion-style collapsible answers for a more compact UI.

* \[ \] Include a "Helpful / Not Helpful" voting counter for each FAQ.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
