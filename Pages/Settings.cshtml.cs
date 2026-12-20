using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Game.Pages
{
    public class SettingsModel : PageModel
    {
        public List<string> Moves = new List<string>();
        public string Error = "";
        public void OnGet()
        {
            Moves = GameSession.GetMoves(HttpContext.Session);
        }

        public IActionResult OnPostSave(List<string> moves)
        {
            Moves = GameRules.TrimMoves(moves);
            Error = GameRules.Validate(Moves);
            if (Error != "")
            {
                return Page();
            }

            GameSession.SetMoves(HttpContext.Session, Moves);

            GameSession.ClearResult(HttpContext.Session);
            GameSession.ClearRoundId(HttpContext.Session);

            return RedirectToPage("/Index");
        }

        public IActionResult OnPostAdd(List<string> moves)
        {
            Moves = GameRules.TrimMoves(moves);

            string firstName = GameRules.MakeMoveName(Moves);
            Moves.Add(firstName);
            string secondName = GameRules.MakeMoveName(Moves);
            Moves.Add(secondName);

            Error = GameRules.Validate(Moves);
            return Page();
        }

        public IActionResult OnPostDelete(List<string> moves, int deleteIndex)
        {
            Moves = GameRules.TrimMoves(moves);

            if (deleteIndex >= 0 && deleteIndex < Moves.Count)
            {
                Moves.RemoveAt(deleteIndex);
            }
            Error = GameRules.Validate(Moves);
            return Page();
        }

        public IActionResult OnPostReset()
        {
            Moves = GameRules.CopyDefaultMoves();
            Error = "";
            return Page();
        }
    }
}