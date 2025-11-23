using BackendAPI.Data;
using BackendAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using System;
using System.Security.Claims;
using System.Text;

namespace BackendAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserManageController : ControllerBase
    {


        private readonly ILogger<UserManageController> _logger;
        private readonly AppDBcontext _context;
       
        private readonly IConfiguration _config;
        public UserManageController(ILogger<UserManageController> logger, AppDBcontext context,IConfiguration config)
        {
            _logger = logger;
            _context = context;
            _config = config;
   
        }

        [HttpGet]
        public IActionResult GetData() => new JsonResult(_context.Users.ToList());


        [HttpGet("{id}")]
        public IActionResult GetDataView(int id) {

            var user = _context.Users.Where(a => a.id == id).ToList();
            return user == null ? NotFound() : new JsonResult(user);

        }

        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] UserInfo user)
        {
            try
            {


                var userInfo = new UserInfo { fname = user.fname, lname = user.lname ,bd = user.bd , age = user.age , address = user.address };

               

                _context.Users.Add(userInfo);
                _context.SaveChangesAsync();

                return Ok("Register success");
            }
            catch (Exception ex) 
            {

                return BadRequest(ex.Message);
            }

         
        }

    
    }
}
