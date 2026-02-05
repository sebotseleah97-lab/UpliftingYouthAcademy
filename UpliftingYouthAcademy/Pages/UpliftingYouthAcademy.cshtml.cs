using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System;

public class UpliftingYouthAcademyModel : PageModel
{
    [BindProperty] public string CandidateName { get; set; }
    [BindProperty] public string GuardianName { get; set; }
    [BindProperty] public string HomeLanguage { get; set; }
    [BindProperty] public string Address { get; set; }
    [BindProperty] public string Contact { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public DateTime DateOfBirth { get; set; }
    [BindProperty] public IFormFile Certificate { get; set; }
    [BindProperty] public string PositionA { get; set; }
    [BindProperty] public string PositionB { get; set; }
    [BindProperty] public string PositionC { get; set; }
    [BindProperty] public string DeclarationName { get; set; }

    public string SuccessMessage { get; set; }

    public void OnGet() { }

    public void OnPost()
    {
        // Optional: save to database or upload certificate
        SuccessMessage = "Application submitted successfully!";
    }
}
