using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestApplication.Model;

namespace TestApplication.Repository
{
    /// <summary>
    /// Data-access operations related to Issues and associated master registries.
    /// </summary>
    public interface IIssueRepository
    {
        /// <summary>
        /// Asynchronously retrieves a filtered list of plant equipment items matching a search query.
        /// </summary>
        /// <param name="term">The search term to match against Equipment ID or Name.</param>
        /// <returns>A list of matching <see cref="PlantEquipment"/> items.</returns>
        Task<List<PlantEquipment>> GetEquipmentBySearchAsync(string term);
    }

    public class IssueRepository : IIssueRepository
    {
        private readonly ApplicationDbContext _db;

        public IssueRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<PlantEquipment>> GetEquipmentBySearchAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return new List<PlantEquipment>();
            }

            string searchLower = term.ToLower();

            // Filter equipment where the ID or Name contains the search string
            return await _db.PlantEquipments
                .Where(e => e.EquipmentID.ToLower().Contains(searchLower) || e.EquipmentName.ToLower().Contains(searchLower))
                .OrderBy(e => e.EquipmentID)
                .Take(30) // Cap results for performance efficiency
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
