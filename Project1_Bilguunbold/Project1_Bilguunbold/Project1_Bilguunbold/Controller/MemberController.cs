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
    public class MemberController : ControllerBase
    {
        private readonly HackathonContext _context;

        public MemberController(HackathonContext context)
        {
            _context = context;
        }

        // GET: api/Member
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMembers()
        {
            var memeberDTO = await _context.Members
                .Include(m => m.Region)
                .Include(m => m.Challenge)
                .Select(m => new MemberDTO
                {
                    ID = m.ID,
                    FirstName = m.FirstName,
                    MiddleName = m.MiddleName,
                    LastName = m.LastName,
                    MemberCode = m.MemberCode,
                    DOB = m.DOB,
                    SkillRating = m.SkillRating,
                    YearsExperience = m.YearsExperience,
                    Category = m.Category,
                    Organization = m.Organization,
                    RowVersion = m.RowVersion,
                    RegionID = m.RegionID,
                    Region = m.Region != null ? new RegionDTO
                    {
                        ID = m.Region.ID,
                        Code = m.Region.Code,
                        Name = m.Region.Name
                    } : null,
                    ChallengeID = m.ChallengeID,
                    Challenge = m.Challenge != null ? new ChallengeDTO
                    {
                        ID = m.Challenge.ID,
                        Code = m.Challenge.Code,
                        Name = m.Challenge.Name
                    } : null
                })
                .ToListAsync();

            if(memeberDTO.Count() > 0)
            {
                return memeberDTO;
            }
            else
            {
                return NotFound(new {message = "Error: No Member records found in the database"});
            }

        }

        // GET: api/Member/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDTO>> GetMember(int id)
        {
            var memberDTO = await _context.Members
                .Include(m => m.Region)
                .Include(m => m.Challenge)
                .Select(m => new MemberDTO
                {
                    ID = m.ID,
                    FirstName = m.FirstName,
                    MiddleName = m.MiddleName,
                    LastName = m.LastName,
                    MemberCode = m.MemberCode,
                    DOB = m.DOB,
                    SkillRating = m.SkillRating,
                    YearsExperience = m.YearsExperience,
                    Category = m.Category,
                    Organization = m.Organization,
                    RowVersion = m.RowVersion,
                    RegionID = m.RegionID,
                    Region = m.Region != null ? new RegionDTO
                    {
                        ID = m.Region.ID,
                        Code = m.Region.Code,
                        Name = m.Region.Name,
                        RowVersion = m.RowVersion
                    } : null,
                    ChallengeID = m.ChallengeID,
                    Challenge = m.Challenge != null ? new ChallengeDTO
                    {
                        ID = m.Challenge.ID,
                        Code = m.Challenge.Code,
                        Name = m.Challenge.Name
                    } : null
                })
                .FirstOrDefaultAsync(m => m.ID == id);

            if (memberDTO == null)
            {
                return NotFound(new { message = "Error: No Member records found in the database" });
            }

            return memberDTO;
        }

        // GET: api/Member/ByRegion/5
        [HttpGet("ByRegion/{id}")]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMembersByRegion(int id)
        {
            var memberDTOs = await _context.Members
                .Include(e => e.Region)
                .Select(m => new MemberDTO
                {
                    ID = m.ID,
                    FirstName = m.FirstName,
                    MiddleName = m.MiddleName,
                    LastName = m.LastName,
                    MemberCode = m.MemberCode,
                    DOB = m.DOB,
                    SkillRating = m.SkillRating,
                    YearsExperience = m.YearsExperience,
                    Category = m.Category,
                    Organization = m.Organization,
                    RowVersion = m.RowVersion,
                    RegionID = m.RegionID,
                    Region = m.Region != null ? new RegionDTO
                    {
                        ID = m.Region.ID,
                        Code = m.Region.Code,
                        Name = m.Region.Name
                    } : null
                })
                .Where(e => e.RegionID == id).ToListAsync();

            if (memberDTOs.Count() > 0)
            {
                return memberDTOs;
            }
            else
            {
                return NotFound(new { message = "Error: No Members for the specified Region." });
            }

        }
        // GET: api/Member/ByChallenge/5
        [HttpGet("ByChallenge/{id}")]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMembersByChallenge(int id)
        {
            var memberDTOs = await _context.Members
                .Include(e => e.Region)
                .Select(m => new MemberDTO
                {
                    ID = m.ID,
                    FirstName = m.FirstName,
                    MiddleName = m.MiddleName,
                    LastName = m.LastName,
                    MemberCode = m.MemberCode,
                    DOB = m.DOB,
                    SkillRating = m.SkillRating,
                    YearsExperience = m.YearsExperience,
                    Category = m.Category,
                    Organization = m.Organization,
                    RowVersion = m.RowVersion,
                    ChallengeID = m.ChallengeID,
                    Challenge = m.Challenge != null ? new ChallengeDTO
                    {
                        ID = m.Challenge.ID,
                        Code = m.Challenge.Code,
                        Name = m.Challenge.Name,
                    } : null
                })
                .Where(e => e.ChallengeID == id).ToListAsync();

            if (memberDTOs.Count() > 0)
            {
                return memberDTOs;
            }
            else
            {
                return NotFound(new { message = "Error: No Members for the specified Challenge." });
            }

        }


        // PUT: api/Member/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMember(int id, MemberDTO memberDTO)
        {
            if (id != memberDTO.ID)
            {
                return BadRequest(new {message  = "Error: Member ID mismatch."});
            }

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //Get the existing member from the database
            var memberToUpdate = await _context.Members.FindAsync(id);

            //Check that the member exists
            if(memberToUpdate == null)
            {
                return NotFound(new {message = "Error: That Member was not found in the database."});
            }

            //rowversion check for concurrency
            if(memberDTO.RowVersion != null)
            {
                if(!memberToUpdate.RowVersion.SequenceEqual(memberDTO.RowVersion))
                {
                    return Conflict(new {message = "Error: The record you attempted to edit was modified by another user after you got the original value. Your edit operation was canceled."});
                }
            }

            memberToUpdate.ID = memberDTO.ID;
            memberToUpdate.FirstName = memberDTO.FirstName;
            memberToUpdate.MiddleName = memberDTO.MiddleName;
            memberToUpdate.LastName = memberDTO.LastName;
            memberToUpdate.MemberCode = memberDTO.MemberCode;
            memberToUpdate.DOB = memberDTO.DOB;
            memberToUpdate.SkillRating = memberDTO.SkillRating;
            memberToUpdate.YearsExperience = memberDTO.YearsExperience;
            memberToUpdate.Category = memberDTO.Category;
            memberToUpdate.Organization = memberDTO.Organization;
            memberToUpdate.RegionID = memberDTO.RegionID;
            memberToUpdate.ChallengeID = memberDTO.ChallengeID;
            memberToUpdate.RowVersion = memberDTO.RowVersion;


            _context.Entry(memberToUpdate).Property("RowVersion").OriginalValue = memberDTO.RowVersion;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MemberExists(id))
                {
                    return NotFound(new {message = "Concurrency Error: Member has been removed"});
                }
                else
                {
                    return Conflict(new {message = "Concurrency Error: The record you attempted to edit was modified by another user after you got the original value. Your edit operation was canceled."});
                }
            }
            catch (DbUpdateException dex)
            {
                if (dex.GetBaseException().Message.Contains("UNIQUE"))
                {
                    return BadRequest(new { message = "Error: A Member with that MemberCode already exists in the database." });
                }
                else
                {
                    return BadRequest(new { message = "An error occurred while updating the database." });
                }
            }
        }

        // POST: api/Member
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MemberDTO>> PostMember(MemberDTO memberDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Member member = new Member
            {
                FirstName = memberDTO.FirstName,
                MiddleName = memberDTO.MiddleName,
                LastName = memberDTO.LastName,
                MemberCode = memberDTO.MemberCode,
                DOB = memberDTO.DOB,
                SkillRating = memberDTO.SkillRating,
                YearsExperience = memberDTO.YearsExperience,
                Category = memberDTO.Category,
                Organization = memberDTO.Organization,
                RegionID = memberDTO.RegionID,
                ChallengeID = memberDTO.ChallengeID,
                RowVersion = memberDTO.RowVersion
            };

            try
            {
                _context.Members.Add(member);
                await _context.SaveChangesAsync();
                //Assign Database Generated values back into the DTO to return to the client
                memberDTO.ID = member.ID;
                memberDTO.RowVersion = member.RowVersion;

                return CreatedAtAction("GetMember", new { id = member.ID }, memberDTO);

            }
            catch(DbUpdateException dex)
            {
                if(dex.GetBaseException().Message.Contains("UNIQUE"))
                {
                    return BadRequest(new { message = "Error: A Member with that MemberCode already exists in the database." });
                }
                else
                {
                    return BadRequest(new { message = "An error occurred while updating the database." });
                }

            }

        }

        // DELETE: api/Member/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound(new {message = "Delete Error: Member has already bee removed"});
            }
            try
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { message = "Delete Error: Unable to delete the Member. Ensure that there are no related records in the database." });
            }

        }

        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.ID == id);
        }
    }
}
