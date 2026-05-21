using BidOneAssessment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace BidOneAssessment.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new Person()); //Return view with empty fields
        }

        public IActionResult PersonSubmitSuccess()
        {
            return View();
        }

        public async Task<IActionResult> HandlePersonForm(Person person)
        {
            //Check if submission is valid, if not, return view with the current populated fields
            if (!ModelState.IsValid)
            {
                return View("Index", person);
            }

            //Look for Data folder with submissions
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "submissions.json");

            //Create Data folder if doesn't exist
            Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "Data"));

            var submissions = new List<Person>();

            //Check if we already have submissions, if we do, extract so we can append, else we can just write the first submission
            if (System.IO.File.Exists(filePath))
            {
                var existing = await System.IO.File.ReadAllTextAsync(filePath);
                //If file is empty, handle gracefully
                if (!string.IsNullOrWhiteSpace(existing))
                {
                    submissions = JsonSerializer.Deserialize<List<Person>>(existing) ?? new();
                }
            }

            submissions.Add(person);
            await System.IO.File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(submissions, new JsonSerializerOptions { WriteIndented = true }));

            //return success view
            TempData["FirstName"] = person.FirstName;
            return RedirectToAction("PersonSubmitSuccess");

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
