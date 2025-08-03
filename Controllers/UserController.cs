using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoldanRestAPi.Data;
using NoldanRestAPi.Models;
using NoldanRestAPi.Services.Users;

namespace NoldanRestAPi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]

    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet("/order-by/")]
        public ActionResult<IQueryable<User>> GetAllOrderedByName()
        {
            // Console.WriteLine($"Received name: {name}");
            IQueryable<User> users = _userService.RetrieveAll().OrderBy(u => u.Id);
            return Ok(users);
        }        
        [HttpPost]
        public async Task<IActionResult> PostAsync(User user)
        {
            User addedUser = await _userService.AddAsync(user);
            return Ok(addedUser);
        }
        /// <summary>
        /// Get All Devices - Barcha qurilmalarni olish
        /// </summary>
        [HttpGet()]
        public ActionResult<IQueryable<User>> GetAll()
        {
            IQueryable<User> users = _userService.RetrieveAll();
            return Ok(users);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            try
            {
                User user = await _userService.RetrieveByIdAsync(id);
                return Ok(user);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(User user)
        {
            try
            {
                User updatedUser = await _userService.ModifyAsync(user);
                if (updatedUser == null)
                {
                    return NotFound();
                }
                return Ok(updatedUser);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
 
        }
        [HttpDelete("{id}", Name = "DeleteUserById")]
        public async Task<IActionResult> DeleteByIdAsync(Guid id)
        {
            try
            {
                User deletedUser = await _userService.RemoveByIdAsync(id);
                if (deletedUser == null)
                {
                    return NotFound();
                }
                return Ok(deletedUser);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }

}
