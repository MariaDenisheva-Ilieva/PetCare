using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCare.Data;
using PetCare.Data.Entities;
using PetCare.Web.Models;

namespace PetCare.Web.Controllers;

[Authorize(Roles = "User")]
public class MedicalHistoryController : Controller
{
    private readonly PetCareDbContext dbContext;
    private readonly UserManager<IdentityUser> userManager;

    public MedicalHistoryController(
        PetCareDbContext dbContext,
        UserManager<IdentityUser> userManager)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var userId = userManager.GetUserId(User);

        if (userId is null)
        {
            return Challenge();
        }

        var petName = await dbContext.Pets
            .AsNoTracking()
            .Where(pet => pet.Id == id && pet.Owner.UserId == userId)
            .Select(pet => pet.Name)
            .SingleOrDefaultAsync();

        if (petName is null)
        {
            return NotFound();
        }

        var records = await dbContext.MedicalRecords
            .AsNoTracking()
            .Where(record =>
                record.Appointment.PetId == id &&
                record.Appointment.Pet.Owner.UserId == userId &&
                record.Appointment.Status == AppointmentStatus.Completed)
            .Include(record => record.Appointment)
                .ThenInclude(appointment => appointment.Veterinarian)
            .Include(record => record.Treatments.OrderBy(treatment => treatment.Id))
            .OrderByDescending(record => record.Appointment.StartsAt)
            .ThenByDescending(record => record.Id)
            .ToListAsync();

        return View(new PetMedicalHistoryViewModel
        {
            PetName = petName,
            Records = records
        });
    }
}