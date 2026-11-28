using Microsoft.AspNetCore.Mvc;
using Service;
using Services;
using Entity;
using DTO;
using AutoMapper;

namespace webAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _usersService;
        private readonly IMapper _mapper;
        ILogger<UsersController> _logger;
        public UsersController(IUserService usersService, ILogger<UsersController> _logger, IMapper mapper)
        {
            _mapper = mapper;
            _usersService = usersService;
            this._logger = _logger;
        }

        // GET: api/<UsersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {

            User user = await _usersService.GetUserById(id);
            if (user == null) return NoContent();
            UserDto userdto = _mapper.Map<UserDto>(user);
            return Ok(userdto);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<ActionResult<UserDtoRegister>> Post([FromBody] UserDtoRegister user)
        {

            User added = await _usersService.AddUser(_mapper.Map<User>(user));
            if (added == null) 
                return BadRequest();
            return CreatedAtAction(nameof(Get), new { id = added.Id },
            added);
        }


        // POST api/User/login
        [HttpPost("login")]
        public async Task<ActionResult<UserDtoLogin>> Post([FromBody] UserDtoLogin loginUser)
        {
            
            User login = await _usersService.Login(_mapper.Map<UserLogIn>(loginUser));
            if (login == null) return Unauthorized();
            _logger.LogInformation("user login BF");
            UserDto userDto=_mapper.Map<UserDto>(login);
            return Ok(userDto);
        }

        [HttpPost("password")]
        public IActionResult Post([FromBody] string password)
        {
            return Ok(_usersService.ValidatePassword(password));
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserDto userdto)
        {
            User user=_mapper.Map<User>(userdto);
            User update = await _usersService.UpdateUser(id, user);
            if (update == null) return BadRequest();
            UserDto userdtou=_mapper.Map<UserDto>(update);
            return Ok(userdtou);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete]
        public void Delete(int id)
        {
        }
    }
}
