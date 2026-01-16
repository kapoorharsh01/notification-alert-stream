using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notification.Alert.Stream.Context;
using Notification.Alert.Stream.Models;

namespace Notification.Alert.Stream.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly AppDbContext _context;
        public NotificationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDto dto)
        {
            if (dto == null) return BadRequest();

            var user = await _context.AllUsers.FirstOrDefaultAsync(u => u.Email == dto.Email && u.Password == dto.Password);

            if (user == null) return BadRequest("Invalid credentials");

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetInt32("UserId", user.Id);

            //var test = HttpContext.Session.GetInt32("UserId");
            //Console.WriteLine($"Session UserId: {test}");

            //SessionStore.SessionExpiry = DateTime.Now.AddSeconds(10);

            //Console.WriteLine("=== Incoming Cookies ===");
            //foreach (var c in Request.Cookies)
            //    Console.WriteLine($"{c.Key} = {c.Value}");
            //foreach (var key in HttpContext.Session.Keys)
            //{
            //    Console.WriteLine($"{key} = {HttpContext.Session.GetString(key)}");
            //}

            var token = Guid.NewGuid().ToString("N");
            Store.Tokens[token] = user.Id;

            return Ok(new {token, message = "Logged in" });
        }

        [HttpGet("event")]
        public async Task Notifications([FromQuery] string token)
        {
            if(!Store.Tokens.TryGetValue(token, out var userId))
            {
                Response.StatusCode = 401;
                return;
            }

            Response.ContentType = "text/event-stream";

            //for sending credentials alongwith event-stream we've to use npm install @microsoft/fetch-event-source

            //var userId = HttpContext.Session.GetInt32("UserId");
            //Console.WriteLine($"Session UserId: {userId}");
            //if (userId == null)
            //{
            //    Response.StatusCode = 401;
            //    return;
            //}
            //var remaining = SessionStore.SessionExpiry - DateTime.Now;

            //var user = await _context.AllUsers.FindAsync(userId);

            //single user based notifications
            await Response.WriteAsync($"event: welcome\ndata: Welcome User with Id {userId}!\n\n");
            await Response.Body.FlushAsync();

            //await Task.Delay(5000);

            //if (HttpContext.RequestAborted.IsCancellationRequested) return;

            //await Response.WriteAsync($"data: Your scheduled task is starting now.\n\n");
            //await Response.Body.FlushAsync();

            //await Task.Delay(500);

            //await Response.WriteAsync($"event: complete\ndata: done\n\n");
            //await Response.Body.FlushAsync();


            if (!Store.Connections.ContainsKey(userId))
            {
                Store.Connections[userId] = new List<HttpResponse>();
            }
            Store.Connections[userId].Add(Response);

            try
            {
                while (!HttpContext.RequestAborted.IsCancellationRequested)
                {
                    await Task.Delay(1000);
                }
            }

            finally
            {
                Store.Connections[userId].Remove(Response);
            }
        }

        [HttpPost("broadcast")]
        public async Task<ActionResult> Broadcast([FromQuery] string message)
        {
            foreach(var list in Store.Connections.Values)
            {
                foreach(var res in list)
                {
                    await res.WriteAsync($"event: broadcast\ndata: {message}\n\n"); // try to add user's name in the message
                    await res.Body.FlushAsync();
                }
            }
            return Ok("Sent");
        }

        //[HttpPost("logout")]
        //public IActionResult Logout()
        //{
        //    HttpContext.Session.Clear();
        //    return Ok();
        //}

        //[HttpGet("me")]
        //public IActionResult Me()
        //{
        //    var userId = HttpContext.Session.GetString("UserId");
        //    if (userId == null) return Unauthorized();

        //    var email = HttpContext.Session.GetString("Email");
        //    return Ok(new { userId, email });
        //}
    }
}



// dynamic linking, auth, sse - deep understanding till the core
// if code more than 100-250lines in a file, create new comp or service class
// have meaningful names of variables/methods, add comments/note like work of methods/variable while coding
// work on integration of payment gateway at backend