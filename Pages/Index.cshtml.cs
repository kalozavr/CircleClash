using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Game.Pages
{
    public class IndexModel : PageModel
    {
        public List<string> Moves = new List<string>();
        public string Fingerprint = "";
        public bool ShowResult = false;
        public string PlayerMove = "";
        public string ComputerMove = "";
        public string Key = "";
        public string ResultText = "";
        public string Error = "";

        public void OnGet()
        {
            LoadPage();
        }

        public IActionResult OnPostPlay(int choice)
        {
            string roundId = GameSession.GetRoundId(HttpContext.Session);
            Round round = RoundStore.Take(roundId);

            if (round == null)
            {
                return RedirectToPage("/Index");
            }
            if (choice < 0 || choice >= round.Moves.Count)
            {
                return RedirectToPage("/Index");
            }

            PlayResult result = new PlayResult();
            result.PlayerMove = round.Moves[choice];
            result.ComputerMove = round.ChoiceName;
            result.Key = Convert.ToHexString(round.Key);
            result.Fingerprint = round.Fingerprint;
            result.Result = GameRules.ChooseWinner(choice, round.ChoiceIndex, round.Moves.Count);

            GameSession.SetResult(HttpContext.Session, result);
            GameSession.ClearRoundId(HttpContext.Session);

            return RedirectToPage("/Index");
        }

        public IActionResult OnPostAgain()
        {
            GameSession.ClearResult(HttpContext.Session);
            GameSession.ClearRoundId(HttpContext.Session);
            return RedirectToPage("/Index");
        }

        private void LoadPage()
        {
            Moves = GameSession.GetMoves(HttpContext.Session);
            PlayResult result = GameSession.GetResult(HttpContext.Session);

            if (result != null)
            {
                ShowResult = true;
                PlayerMove = result.PlayerMove;
                ComputerMove = result.ComputerMove;
                Key = result.Key;
                Fingerprint = result.Fingerprint;

                if (result.Result == "Player Wins")
                {
                    ResultText = "YOU WIN!";
                }
                else if (result.Result == "Computer Wins")
                {
                    ResultText = "YOU LOSE";
                }
                else
                {
                    ResultText = "DRAW";
                }

                return;
            }

            string roundId = GameSession.GetRoundId(HttpContext.Session);
            Round round = RoundStore.Get(roundId);
            if (round == null)
            {
                round = RoundStore.Start(Moves);
                GameSession.SetRoundId(HttpContext.Session, round.Id);
            }
            Fingerprint = round.Fingerprint;
        }
    }
}