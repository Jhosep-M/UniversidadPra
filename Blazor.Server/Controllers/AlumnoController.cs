using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Blazor.Server.Models;
using Blazor.Shared;
using Microsoft.EntityFrameworkCore;

namespace Blazor.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        private readonly BdUniversidadContext Contexto;
        public AlumnoController(BdUniversidadContext  contexto)
        {
            Contexto = contexto;
        }

        [HttpGet]
        [Route("Lista")]
      
        public async Task<IActionResult> Lista()
        {
            var RespuestaApi = new ResponseAPI<List<AlumnoDTO>>();

            var ListaAlumnos = new List<AlumnoDTO>();
            try
            {
                foreach (var Alumno in await Contexto.Alumnos.ToListAsync())
                {
                    ListaAlumnos.Add(new AlumnoDTO
                    {
                        Codigoalumno = Alumno.Codigoalumno,
                        Nombre = Alumno.Nombre,
                        Genero = Alumno.Genero,
                        Fechanacimiento = Alumno.Fechanacimiento,
                        Telefono= Alumno.Telefono,
                        Latitud = Alumno.Latitud,
                        Longitud= Alumno.Longitud,
                    });
                }  
                RespuestaApi.EsCorrecto = true;
                RespuestaApi.Valor = ListaAlumnos;
                RespuestaApi.Mensaje = "Lista de alumnos preparada";
            }
            catch (Exception ex)
            {
                RespuestaApi.EsCorrecto = false;
                RespuestaApi.Mensaje = ex.Message;
            }

            return Ok(RespuestaApi);
        }

        [HttpPost]
        [Route("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] AlumnoDTO ObjAlum)
        {
            var RespuestaAPI = new ResponseAPI<int>();
            try
            {
                var DatosAlumno = new Alumno
                {
                    Codigoalumno= ObjAlum.Codigoalumno,
                    Nombre= ObjAlum.Nombre,
                    Genero=ObjAlum.Genero,
                    Fechanacimiento= ObjAlum.Fechanacimiento,
                    Telefono= ObjAlum.Telefono,
                    Latitud= ObjAlum.Latitud,
                    Longitud= ObjAlum.Longitud,
                };
                Contexto.Alumnos.Add(DatosAlumno);
                await Contexto.SaveChangesAsync();
                if (DatosAlumno.Codigoalumno != 0)
                {
                    RespuestaAPI.EsCorrecto = true;
                    RespuestaAPI.Valor = DatosAlumno.Codigoalumno;
                    RespuestaAPI.Mensaje = "Datos guardados correctamente";
                }
                else
                {
                    RespuestaAPI.EsCorrecto = false;
                    RespuestaAPI.Mensaje = "Datos no guardados";
                }
            }
            catch (Exception ex)
            {
                RespuestaAPI.EsCorrecto = false;
                RespuestaAPI.Mensaje = ex.Message;
            }
            return Ok(RespuestaAPI);
        }
    }
}
