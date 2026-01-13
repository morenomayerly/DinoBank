using DinoBank.Domain.User;
using DinoBank.Persistence.Database;
using Microsoft.AspNetCore.Mvc;

namespace DinoBankAPI.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IDataBaseService _dataBaseService;
        public UserController(IDataBaseService dataBaseService)

        {
            _dataBaseService = dataBaseService;
        }

        [HttpGet("get-all")]
        public IActionResult GetAll()
        {
            var data = _dataBaseService.GetAll();

            if (data == null || data.Count == 0)
                return StatusCode(StatusCodes.Status404NotFound);

            return StatusCode(StatusCodes.Status200OK, data);

        }
        [HttpGet("get-by-id/{id}")]
        public IActionResult GetById(int id)
        {
            var data = _dataBaseService.GetAll();

            if (data == null || data.Count == 0)
                return StatusCode(StatusCodes.Status404NotFound);

            var user =data.FirstOrDefault(x => x.Id == id);

            if (user == null )
                return StatusCode(StatusCodes.Status404NotFound);



            return StatusCode(StatusCodes.Status200OK, user);

        }

        [HttpGet("get-by-userName/{userName}")]
        public IActionResult GetByusername(string userName)
        {
            var data = _dataBaseService.GetAll();

            if (data == null || data.Count == 0)
                return StatusCode(StatusCodes.Status404NotFound);

            var user = data.FirstOrDefault(x => x.UserName == userName);

            if (user == null)
                return StatusCode(StatusCodes.Status404NotFound);



            return StatusCode(StatusCodes.Status200OK, user);

        }

        [HttpGet("get-by-type/{type}")]
        public IActionResult GetBytype(string type)
        {
            var data = _dataBaseService.GetAll();

            if (data == null || data.Count == 0)
                return StatusCode(StatusCodes.Status404NotFound);

            var users = data.Where(x => x.Type == type).ToList();

            if (users == null || users.Count == 0)
                return StatusCode(StatusCodes.Status404NotFound);



            return StatusCode(StatusCodes.Status200OK, users);

        }

        [HttpPost("create")]
        public IActionResult create([FromBody] UserEntity user)
        {
            if (string.IsNullOrEmpty(user.UserName) ||
                string.IsNullOrEmpty(user.Password) ||
                string.IsNullOrEmpty(user.Type))
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Parametros no validos");
            }
        var data = _dataBaseService.create(user);

            if(!data)
                return StatusCode(StatusCodes.Status500InternalServerError);

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("update")]
        public IActionResult Update([FromBody] UserEntity user)
        {
            if (string.IsNullOrEmpty(user.UserName) ||
               string.IsNullOrEmpty(user.Password) ||
               string.IsNullOrEmpty(user.Type) || 
               user.Id == 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Parametros no validos");
            }

            var data = _dataBaseService.Update(user);

                if(!data)
                return StatusCode(StatusCodes.Status500InternalServerError);

                return StatusCode(StatusCodes.Status200OK);

        }

        [HttpDelete("dalete/{Id}")]

        public IActionResult Delete(int id)
        {
            if(id == 0)
                return StatusCode(StatusCodes.Status400BadRequest, "Id no validos");

            var data = _dataBaseService.Dalate(id);
            if(!data)
                return StatusCode(StatusCodes.Status500InternalServerError);
            return StatusCode(StatusCodes.Status200OK);



        }


    }
}
