# Circle Clash

This is a little browser game. It's basically Rock Paper Scissors, but you can add more moves if you want.

You play against the computer. No login, no account, just open the page and play.

## How to play

When you open the game you get the normal 3 moves: Rock, Paper, Scissors.

1. The computer already picked a move, but it doesn't show it yet. You only see a long code. That's the HMAC thing, more on that later.
2. You click your move.
3. Then the computer shows what it picked, and you see if you won, lost, or it's a draw.
4. Click Play again if you want another round.

## Settings

There's a Settings page. That's where you can mess with the moves.

- You can rename moves
- You can add 2 moves at a time
- You can delete moves
- You can drag them around to change the order
- Reset puts Rock / Paper / Scissors back

A few rules so the game doesn't break:

- You need at least 3 moves
- the number of moves has to be odd
- Names can't be empty
- Names can't repeat
- Max 51 moves, and a name can be up to 40 characters

The order matters. Each move beats half of the other moves, the ones that come after it in the circle. So if you drag things around, who beats who changes. That's the whole point.

## The HMAC check

The computer is supposed to pick its move *before* you pick yours. To prove it didn't cheat and change later, the game uses HMAC.

Before you play, you see a fingerprint. After the round, you also get a key. Hit **Verify HMAC** and the browser checks if that key + the computer move still match the fingerprint from the start.

If it says match, cool, the computer didn't swap its move. If it says mismatch, something's wrong.

## What's in the project

- `Program.cs` - starts the website
- `Pages/` - the game page and the settings page
- `Game/` - rules, rounds, HMAC, session stuff
- `wwwroot/css/game.css` - the game look
- `wwwroot/js/` - drag and drop + HMAC verify
- `Dockerfile` and `render.yaml` - for putting it on Render

The look uses bootstrap, plus some extra CSS so it feels more like a game than a boring form.

Nothing is saved for later. If you refresh settings go back to the default 3 moves.
