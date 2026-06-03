# ⚽ Soccer Elite - Browser Based Football Manager

Soccer Elite is a comprehensive, multiplayer web-based football manager game built with modern .NET technologies. Players can create their own clubs, build tactics, buy/sell players on the open market, and compete in dynamic leagues where matches are automatically simulated by an advanced background match engine.

## 🌟 Key Features

* **Advanced Match Engine:** Calculates match results based on team overalls, tactical advantages (Rock-Paper-Scissors mechanics), and a randomized form factor.
* **Live Match Room & Lineup Lock:** Lineups are locked at 18:45. From this moment, managers can access the "Live Match Room" to inspect opponent tactics and see a live countdown.
* **Automated Background Simulation:** Matches are automatically played exactly at 19:00 every day via a custom `IHostedService` background job. No manual triggers required!
* **Dynamic Transfer Market:** Buy and upgrade players based on dynamic market values and team budget.
* **Interactive Pitch UI:** Drag-and-drop mechanics (using SortableJS) to build your starting 11 directly on a visual football pitch.
* **Smart Standings & Fixtures:** Automated fixture generation (Round Robin algorithm) and real-time standings calculations with goal difference tracking.

## 🛠️ Tech Stack

* **Backend:** C# / .NET 9 (or your specific version), ASP.NET Core MVC
* **Architecture:** N-Layered Architecture, Repository Pattern
* **Database:** Microsoft SQL Server, Entity Framework Core
* **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript (Fetch API, DOM Manipulation)
* **Libraries:** Sortable.js (for drag & drop)

## 🚀 Installation & Setup

Follow these steps to run the project locally on your machine.

**1. Clone the repository:**
```bash
git clone [https://github.com/yourusername/SoccerElite.git](https://github.com/arslantalha79/SoccerElite.git)
cd SoccerElite

**2. Configure Database Connection**
Update the DefaultConnection string inside your appsettings.json file to match your local SQL Server instance.

**3. Apply Migrations:**
Open your terminal/command prompt in the project directory and create the database schema:

dotnet ef database update

**4. Populate Initial Data:**
The database is currently empty. Open SQL Server Management Studio (SSMS), open a New Query against your newly created soccerDb database, and execute the contents of the sql.txt file included in the root directory. This will populate the system with base players, teams, and active leagues.

**5. Run the Application:**
Start the application via terminal:
dotnet run

The application will start, and the background match simulation service will immediately begin listening for the 19:00 kickoff!



**How To Play?**
Register a new manager account.
Form your team and select your tactical style.
Go to the "League Center" and join an existing league using an invite code (or create your own).
Wait for 18:45 to see your opponent's lineup in the Match Room.
Check back after 19:00 to see the simulated match results!