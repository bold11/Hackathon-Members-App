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
    public class ChallengeController : ControllerBase
    {
        private readonly HackathonContext _context;

        public ChallengeController(HackathonContext context)
        {
            _context = context;
        }

        // GET: api/Challenge
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChallengeDTO>>> GetChallenges()
        {
           var challengeDTO = await _context.Challenges
                .Select(c => new ChallengeDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name
                })
                .ToListAsync();

            if(challengeDTO.Count() > 0)
            {
                return challengeDTO;
            }
            else
            {
                return NotFound(new {message = "Error: No challenge records exists in the database"});
            }
        }

        // GET: api/Challenge/inc
        [HttpGet("inc")]
        public async Task<ActionResult<IEnumerable<ChallengeDTO>>> GetChallengesInc()
        {
            var challengeDTOs = await _context.Challenges
                 .Select(c => new ChallengeDTO
                 {
                     ID = c.ID,
                     Code = c.Code,
                     Name = c.Name,
                     Members = c.Members.Select(cMember => new MemberDTO
                     {
                         ID = cMember.ID,
                         FirstName = cMember.FirstName,
                         MiddleName = cMember.MiddleName,
                         LastName = cMember.LastName,
                         MemberCode = cMember.MemberCode,
                         DOB = cMember.DOB,
                         SkillRating = cMember.SkillRating,
                         YearsExperience = cMember.YearsExperience,
                         Category = cMember.Category,
                         Organization = cMember.Organization,
                         RegionID = cMember.RegionID,
                         ChallengeID = cMember.ChallengeID,
                     }).ToList()
                 })
                 .ToListAsync();

            if (challengeDTOs.Count() > 0)
            {
                return challengeDTOs;
            }
            else
            {
                return NotFound(new { message = "Error: No Challenge records found in the database." });
            }

        }
        // GET: api/Challenge/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ChallengeDTO>> GetChallenge(int id)
        {
            var challengeDTO = await _context.Challenges
                .Select(c => new ChallengeDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name
                })
                .FirstOrDefaultAsync(c => c.ID == id);

            if (challengeDTO == null)
            {
                return NotFound(new {message = "Error: No Challenge records are shown"});
            }

            return challengeDTO;
        }

        // GET: api/Challenge/inc/5
        [HttpGet("inc/{id}")]
        public async Task<ActionResult<ChallengeDTO>> GetChallengeInc(int id)
        {
            var challengeDTO = await _context.Challenges
                .Select(c => new ChallengeDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name,
                    Members = c.Members.Select(cMember => new MemberDTO
                    {
                        ID = cMember.ID,
                        FirstName = cMember.FirstName,
                        MiddleName = cMember.MiddleName,
                        LastName = cMember.LastName,
                        MemberCode = cMember.MemberCode,
                        DOB = cMember.DOB,
                        SkillRating = cMember.SkillRating,
                        YearsExperience = cMember.YearsExperience,
                        Category = cMember.Category,
                        Organization = cMember.Organization,
                        RegionID = cMember.RegionID,
                        ChallengeID = cMember.ChallengeID
                    }).ToList()
                })
                .FirstOrDefaultAsync(c => c.ID == id);

            if (challengeDTO == null)
            {
                return NotFound(new { message = "Error: That Challenge was not found in the database." });
            }

            return challengeDTO;
        }

        // PUT: api/Challenge/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutChallenge(int id, ChallengeDTO challengeDTO)
        {
            if (id != challengeDTO.ID)
            {
                return BadRequest(new {message = "Error: Challenge ID does not match"});
            }
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            //Get the record to be updated from the database
            var challengeToUpdate = await _context.Challenges.FindAsync(id);
            if (challengeToUpdate == null)
            {
                return NotFound(new { message = "Error: That Challenge was not found in the database." });
            }

            challengeToUpdate.ID = challengeDTO.ID;
            challengeToUpdate.Code = challengeDTO.Code;
            challengeToUpdate.Name = challengeDTO.Name;

            _context.Entry(challengeDTO).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ChallengeExists(id))
                {
                    return Conflict(new { message = "Concurrency Error: Challenge has been Removed." });
                }
                else
                {
                    return Conflict(new { message = "Concurrency Error: The record you attempted to edit was modified by another user after you got the original value. Your edit operation was canceled." });
                }
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { message = "Error: Unable to update the Challenge record." });
            }
        }

        // POST: api/Challenge
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ChallengeDTO>> PostChallenge(ChallengeDTO challengeDTO)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Challenge challenge = new Challenge
            {
                Code = challengeDTO.Code,
                Name = challengeDTO.Name
            };

            try
            {
                _context.Challenges.Add(challenge);
                await _context.SaveChangesAsync();

                challengeDTO.ID = challenge.ID;

                return CreatedAtAction(nameof(GetChallenge), new { id = challenge.ID }, challengeDTO);
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { message = "Error: Unable to create the Challenge record." });

            }
        }

        // DELETE: api/Challenge/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChallenge(int id)
        {
            var challenge = await _context.Challenges.FindAsync(id);
            if (challenge == null)
            {
                return NotFound(new { message = "Delete Error: Challenge has already been removed"});
            }
            try
            {
            _context.Challenges.Remove(challenge);
            await _context.SaveChangesAsync();

            return NoContent();
            }
            catch(DbUpdateConcurrencyException dex)
            {
                if(dex.InnerException != null && dex.InnerException.Message.Contains("FOREIGN KEY constraint failed"))
                {
                    return BadRequest(new { message = "Delete Error: Unable to delete the Challenge record because it has related Member records." });
                }
                else
                {
                    return BadRequest(new { message = "Concurrency Error: The record you attempted to delete was modified by another user after you got the original value. Your delete operation was canceled." });
                }
            }


        }

        private bool ChallengeExists(int id)
        {
            return _context.Challenges.Any(e => e.ID == id);
        }
    }
}
