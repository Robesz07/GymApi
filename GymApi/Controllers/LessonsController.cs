using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }
    }
}
