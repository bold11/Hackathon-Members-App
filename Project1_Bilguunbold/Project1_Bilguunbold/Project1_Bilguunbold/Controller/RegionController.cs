using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project1_Bilguunbold.Data;
using Project1_Bilguunbold.Models;

namespace Project1_Bilguunbold.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegionController : ControllerBase
    {
        private readonly HackathonContext _context;

        public RegionController(HackathonContext context)
        {
            _context = context;
        }

        // GET: api/Region
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegionDTO>>> GetRegions()
        {
            var regionDTO = await _context.Regions
                 .Select(r => new RegionDTO
                 {
                     ID = r.ID,
                     Code = r.Code,
                     Name = r.Name,
                     RowVersion = r.RowVersion,
                 })
                 .ToListAsync();

            if(regionDTO.Count() > 0)
            {
                return regionDTO;
            }
            else
            {
                return NotFound(new {message = "Error: No region records exists in the database"});
            }
        }

        // GET: api/Region/inc
        [HttpGet("inc")]
        public async Task<ActionResult<IEnumerable<RegionDTO>>> GetRegionsInc()
        {
            var regionDTOs = await _context.Regions
                 .Select(r => new RegionDTO
                 {
                     ID = r.ID,
                     Code = r.Code,
                     Name = r.Name,
                     Members = r.Members.Select(rMember => new MemberDTO
                     {
                         ID = rMember.ID,
                         FirstName = rMember.FirstName,
                         MiddleName = rMember.MiddleName,
                         LastName = rMember.LastName,
                         MemberCode = rMember.MemberCode,
                         DOB = rMember.DOB,
                         SkillRating = rMember.SkillRating,
                         YearsExperience = rMember.YearsExperience,
                         Category = rMember.Category,
                         Organization = rMember.Organization,
                         ChallengeID = rMember.ChallengeID
                     }).ToList()
                 })
                 .ToListAsync();

            if (regionDTOs.Count() > 0)
            {
                return regionDTOs;
            }
            else
            {
                return NotFound(new { message = "Error: No Region records found in the database." });
            }

        }

        // GET: api/Region/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegionDTO>> GetRegion(int id)
        {
            var regionDTO = await _context.Regions
                .Select(r => new RegionDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    RowVersion = r.RowVersion
                })
                .FirstOrDefaultAsync(r => r.ID == id);

            if (regionDTO == null)
            {
                return NotFound(new {message = "Error: No Region records are shown" });
            }

            return regionDTO;
        }

        // GET: api/Region/inc/5
        [HttpGet("inc/{id}")]
        public async Task<ActionResult<RegionDTO>> GetRegionInc(int id)
        {
            var regionDTO = await _context.Regions
                .Select(r => new RegionDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    RowVersion = r.RowVersion,
                    Members = r.Members.Select(rMember => new MemberDTO
                    {
                        ID = rMember.ID,
                        FirstName = rMember.FirstName,
                        MiddleName = rMember.MiddleName,
                        LastName = rMember.LastName,
                        MemberCode = rMember.MemberCode,
                        DOB = rMember.DOB,
                        SkillRating = rMember.SkillRating,
                        YearsExperience = rMember.YearsExperience,
                        Category = rMember.Category,
                        Organization = rMember.Organization,
                        ChallengeID = rMember.ChallengeID
                    }).ToList()
                })
                .FirstOrDefaultAsync(r => r.ID == id);

            if (regionDTO == null)
            {
                return NotFound(new { message = "Error: That Region was not found in the database." });
            }

            return regionDTO;
        }

        // PUT: api/Region/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegion(int id, RegionDTO regionDTO)
        {
            if (id != regionDTO.ID)
            {
                return BadRequest(new { message = "Error: Region ID mismatch." });
            
            }
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //Get the record to be updated from the database
            var regionToUpdate = await _context.Regions.FindAsync(id);
            //Check if the record exists
            if(regionToUpdate == null)
            {
                return NotFound(new { message = "Error: Region not found in the database." });
            }

            //rowversion check for concurrency
            if (regionDTO.RowVersion != null)
            {
                if (!regionToUpdate.RowVersion.SequenceEqual(regionDTO.RowVersion))
                {
                    return Conflict(new { message = "Concurrency Error: The record you attempted to edit was modified by another user after you got the original value. Your edit operation was canceled." });
                }
            }
            regionToUpdate.ID = regionDTO.ID;
            regionToUpdate.Code = regionDTO.Code;
            regionToUpdate.Name = regionDTO.Name;
            regionToUpdate.RowVersion = regionDTO.RowVersion;

            _context.Entry(regionToUpdate).Property("RowVersion").OriginalValue = regionDTO.RowVersion;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegionExists(id))
                {
                    return Conflict(new {message = "Concurrency Error: Region has been Removed."});
                }
                else
                {
                    return Conflict(new { message = "Concurrency Error: The record you attempted to edit was modified by another user after you got the original value. Your edit operation was canceled." });
                }
            }
            catch(DbUpdateException)
            {
                return BadRequest(new { message = "Error: Unable to update the Region record." });
            }

        }

        // POST: api/Region
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RegionDTO>> PostRegion(RegionDTO regionDTO)
        {

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Region region = new Region
            {
                Code = regionDTO.Code,
                Name = regionDTO.Name
            };

            try
            {
                _context.Regions.Add(region);
                await _context.SaveChangesAsync();

                //Assign Database generated values back to DTO
                regionDTO.ID = region.ID;
                regionDTO.RowVersion = region.RowVersion;
                return CreatedAtAction(nameof(GetRegion), new { id = region.ID }, regionDTO);
            }
            catch(DbUpdateException)
            {
                return BadRequest(new { message = "Error: Unable to create the Region record." });
            }

        }

        // DELETE: api/Region/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegion(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null)
            {
                return NotFound(new { message = "Delete error: Region has already been removed"});
            }
            try
            {
                _context.Regions.Remove(region);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException dex)
            {
                if(dex.InnerException != null && dex.InnerException.Message.Contains("FOREIGN KEY constraint failed"))
                {
                    return BadRequest(new { message = "Delete error: Unable to delete the Region record because it has related Member records. Please delete the related Member records first." });
                }
                else
                {
                    return BadRequest(new { message = "Error: Unable to delete the Region record." });
                }
            }

        }

        private bool RegionExists(int id)
        {
            return _context.Regions.Any(e => e.ID == id);
        }
    }
}
