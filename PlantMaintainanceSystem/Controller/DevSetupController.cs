using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApplication.Model;

namespace TestApplication.Controller
{
    /// <summary>
    /// DEVELOPMENT ONLY — Remove this controller before deploying to production.
    /// Visit /DevSetup/ResetPasswords once to set all seed user passwords to known values.
    /// </summary>
    [AllowAnonymous]
    public class DevSetupController : Microsoft.AspNetCore.Mvc.Controller
    {
        private readonly ApplicationDbContext  _db;
        private readonly PasswordHasher<User>  _hasher;

        public DevSetupController(ApplicationDbContext db)
        {
            _db     = db;
            _hasher = new PasswordHasher<User>();
        }

        /// <summary>
        /// GET /DevSetup/ResetPasswords
        /// Resets all three seed accounts to known passwords using the app's own PasswordHasher.
        /// Safe to call multiple times.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ResetPasswords()
        {
            // Define seed accounts: username → plaintext password
            var accounts = new[]
            {
                new { Username = "admin",    Password = "Admin@123"    },
                new { Username = "reporter", Password = "Reporter@123" },
                new { Username = "engineer", Password = "Engineer@123" }
            };

            int updated = 0;
            string report = "<h2>PITS – Password Reset (Dev Only)</h2><table border='1' cellpadding='8'>" +
                            "<tr><th>Username</th><th>Role</th><th>Result</th></tr>";

            foreach (var account in accounts)
            {
                User user = await _db.Users.FirstOrDefaultAsync(u => u.Username == account.Username);
                if (user == null)
                {
                    report += $"<tr><td>{account.Username}</td><td>—</td><td style='color:red'>NOT FOUND in DB</td></tr>";
                    continue;
                }

                // Update password using the exact same PasswordHasher the login uses
                user.Password = _hasher.HashPassword(user, account.Password);

                // Ensure engineer has the correct role for the Dashboard
                if (account.Username == "engineer" && user.Role == RoleNames.Assignee)
                {
                    user.Role = RoleNames.Engineer;
                }

                user.IsActive = true;
                _db.Users.Update(user);
                updated++;

                report += $"<tr><td>{account.Username}</td><td>{user.Role}</td>" +
                          $"<td style='color:green'>✓ Password set to <strong>{account.Password}</strong></td></tr>";
            }

            await _db.SaveChangesAsync();

            report += "</table>" +
                      $"<p><strong>{updated} account(s) updated.</strong></p>" +
                      "<hr/><p style='color:grey;font-size:.85em'>" +
                      "⚠️ Remove <code>DevSetupController.cs</code> before deploying to production.</p>" +
                      "<p><a href='/Account/Login'>→ Go to Login</a></p>";

            return Content(report, "text/html");
        }

        /// <summary>
        /// GET /DevSetup/SeedEquipment
        /// Creates the PLANT_EQUIPMENT table if it does not exist, then seeds dummy data.
        /// Safe to call multiple times.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> SeedEquipment()
        {
            var log = "<h2>PITS – Equipment Setup</h2><ul>";

            // ── Step 1: Create PLANT_EQUIPMENT table if it does not already exist ──
            try
            {
                _db.Database.ExecuteSqlCommand(@"
                    DECLARE v_count NUMBER;
                    BEGIN
                        SELECT COUNT(*) INTO v_count
                        FROM user_tables
                        WHERE table_name = 'PLANT_EQUIPMENT';

                        IF v_count = 0 THEN
                            EXECUTE IMMEDIATE '
                                CREATE TABLE PLANT_EQUIPMENT (
                                    EQUIPMENT_ID   VARCHAR2(100) NOT NULL,
                                    EQUIPMENT_NAME VARCHAR2(255) NOT NULL,
                                    SECTION_ID     NUMBER(10)    NOT NULL,
                                    CONSTRAINT PK_PLANT_EQUIPMENT PRIMARY KEY (EQUIPMENT_ID),
                                    CONSTRAINT FK_PLANT_EQUIPMENT_SECTION
                                        FOREIGN KEY (SECTION_ID)
                                        REFERENCES PLANT_SECTIONS(SECTION_ID)
                                )
                            ';
                        END IF;
                    END;");

                log += "<li style='color:green'>✓ PLANT_EQUIPMENT table verified / created.</li>";
            }
            catch (System.Exception ex)
            {
                log += $"<li style='color:red'>✗ Error creating table: {ex.Message}</li></ul>";
                return Content(log, "text/html");
            }

            // ── Step 2: Add FK on ISSUES.EQUIPMENT_ID if it does not already exist ──
            try
            {
                _db.Database.ExecuteSqlCommand(@"
                    DECLARE v_count NUMBER;
                    BEGIN
                        SELECT COUNT(*) INTO v_count
                        FROM user_constraints
                        WHERE constraint_name = 'FK_ISSUES_EQUIPMENT'
                          AND table_name = 'ISSUES';

                        IF v_count = 0 THEN
                            EXECUTE IMMEDIATE '
                                ALTER TABLE ISSUES
                                ADD CONSTRAINT FK_ISSUES_EQUIPMENT
                                    FOREIGN KEY (EQUIPMENT_ID)
                                    REFERENCES PLANT_EQUIPMENT(EQUIPMENT_ID)
                            ';
                        END IF;
                    END;");

                log += "<li style='color:green'>✓ FK_ISSUES_EQUIPMENT constraint verified / added.</li>";
            }
            catch (System.Exception ex)
            {
                // Non-fatal — existing ISSUES data may block the FK; log and continue
                log += $"<li style='color:orange'>⚠ FK constraint skipped (existing data conflict?): {ex.Message}</li>";
            }

            // ── Step 3: Seed equipment records if table is empty ──────────────
            try
            {
                bool hasData = await _db.PlantEquipments.AnyAsync();
                if (!hasData)
                {
                    var equipments = new[]
                    {
                        new PlantEquipment { EquipmentID = "EQ-AMM-001", EquipmentName = "Ammonia Feed Pump A",           SectionID = 1 },
                        new PlantEquipment { EquipmentID = "EQ-AMM-002", EquipmentName = "Synthesis Gas Compressor",      SectionID = 1 },
                        new PlantEquipment { EquipmentID = "EQ-AMM-003", EquipmentName = "Condensate Stripper Column",    SectionID = 1 },
                        new PlantEquipment { EquipmentID = "EQ-URE-101", EquipmentName = "Urea Reactor Stirrer Motor",    SectionID = 2 },
                        new PlantEquipment { EquipmentID = "EQ-URE-102", EquipmentName = "High-Pressure Carbamate Pump",  SectionID = 2 },
                        new PlantEquipment { EquipmentID = "EQ-URE-103", EquipmentName = "Prilling Tower Fan B",           SectionID = 2 },
                        new PlantEquipment { EquipmentID = "EQ-PWR-201", EquipmentName = "Steam Turbine Generator 1",     SectionID = 3 },
                        new PlantEquipment { EquipmentID = "EQ-PWR-202", EquipmentName = "Cooling Water Circulation Pump",SectionID = 3 },
                        new PlantEquipment { EquipmentID = "EQ-WTR-301", EquipmentName = "RO Membrane Filtration Skid A", SectionID = 4 },
                        new PlantEquipment { EquipmentID = "EQ-WTR-302", EquipmentName = "Clarifier Agitator Drive",      SectionID = 4 },
                        new PlantEquipment { EquipmentID = "EQ-UTL-401", EquipmentName = "Auxiliary Boiler Draft Fan",    SectionID = 5 },
                        new PlantEquipment { EquipmentID = "EQ-UTL-402", EquipmentName = "Instrument Air Dryer Skid",     SectionID = 5 }
                    };

                    await _db.PlantEquipments.AddRangeAsync(equipments);
                    await _db.SaveChangesAsync();
                    log += $"<li style='color:green'>✓ {equipments.Length} equipment records seeded successfully.</li>";
                }
                else
                {
                    int count = await _db.PlantEquipments.CountAsync();
                    log += $"<li style='color:blue'>ℹ Equipment table already has {count} record(s) — skipping seed.</li>";
                }
            }
            catch (System.Exception ex)
            {
                log += $"<li style='color:red'>✗ Error seeding data: {ex.Message}</li>";
            }

            log += "</ul><hr/>" +
                   "<p><a href='/Issue/Create'>→ Test the Equipment Dropdown on Log Issue</a></p>" +
                   "<p><a href='/'>→ Go to App Home</a></p>" +
                   "<p style='color:grey;font-size:.85em'>⚠️ Remove DevSetupController.cs before deploying to production.</p>";

            return Content(log, "text/html");
        }
    }
}
