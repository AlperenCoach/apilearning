using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameApi;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace VideoGameApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameController : ControllerBase
    {
        static private List<VideoGame> videoGames = new List<VideoGame>()
        {
            new VideoGame
            {
                Id = 1,
                Title = "Spider-Man 2",
                Platform = "Insomniac Games",
            },
            new VideoGame
            {
                Id = 2,
                Title = "Spider-Man 3",
                Platform = "Insomniac Games",
            },

            new VideoGame
            {
                Id = 3,
                Title = "Spider-Man 4",
                Platform = "Insomniac Games",
            },



};
        private static object updatedGame;
        private object _context;
        private object _mapper;

        [HttpGet]
        public ActionResult<List<VideoGame>> GetVideoGames()
        {

            return Ok(videoGames);
        }
        [HttpGet("{id}")]
        public ActionResult<VideoGame> GetVideoGameById(int id)
        {

            var game = videoGames.FirstOrDefault(g => g.Id == id);
            if (game is null)
                return NotFound();
            return Ok(game);

        }

        [HttpPost]

        public ActionResult<VideoGame> AddVideoGame(VideoGame newGame)
        {
            if (newGame is null)
                return BadRequest();
            newGame.Id = videoGames.Max(g => g.Id) + 1;
            videoGames.Add(newGame);

            return CreatedAtAction(nameof(GetVideoGameById), new { id = newGame.Id }, newGame);

        }


        [HttpPut("{id}")]

        public IActionResult UpdateVideoGame(int id, VideoGame updatedGame)
        {
            var game = videoGames.FirstOrDefault(g => g.Id == id);
            if (game is null)
                return NotFound();

            game.Title = updatedGame.Title;
            game.Platform = updatedGame.Platform;
            game.Developer = updatedGame.Developer;
            game.Publisher = updatedGame.Publisher;

            return NoContent();
        }

        [HttpDelete("{id}")]


        public IActionResult DeleteVideoGame(int id)
        {


            var game = videoGames.FirstOrDefault(g => g.Id == id);
            if (game is null)
                return NotFound();

            videoGames.Remove(game);
            return NoContent();
        }
        [HttpPost]
        public async Task<IActionResult> CreateGame(GameCreateDto dto)
        {
            var game = _mapper.Map<Game>(dto);
            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetGame), new { id = game.Id }, _mapper.Map<GameReadDto>(game));
        }

        private object GetGame()
        {
            throw new NotImplementedException();
        }

        private IActionResult CreatedAtAction(string v, object value1, object value2)
        {
            throw new NotImplementedException();
        }
    }


}
    








