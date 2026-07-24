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
                if (ObjAlum.Codigoalumno == 0)
                {
                    // ES UN ALUMNO NUEVO
                    var DatosAlumno = new Alumno
                    {
                        Nombre = ObjAlum.Nombre,
                        Genero = ObjAlum.Genero,
                        Fechanacimiento = ObjAlum.Fechanacimiento,
                        Telefono = ObjAlum.Telefono,
                        Latitud = ObjAlum.Latitud,
                        Longitud = ObjAlum.Longitud,
                    };
                    Contexto.Alumnos.Add(DatosAlumno);
                    await Contexto.SaveChangesAsync();

                    RespuestaAPI.EsCorrecto = true;
                    RespuestaAPI.Valor = DatosAlumno.Codigoalumno;
                    RespuestaAPI.Mensaje = "Datos guardados correctamente";
                }
                else
                {
                    // ES UNA MODIFICACIÓN
                    var AlumnoBd = await Contexto.Alumnos.FirstOrDefaultAsync(a => a.Codigoalumno == ObjAlum.Codigoalumno);
                    if (AlumnoBd != null)
                    {
                        AlumnoBd.Nombre = ObjAlum.Nombre;
                        AlumnoBd.Genero = ObjAlum.Genero;
                        AlumnoBd.Fechanacimiento = ObjAlum.Fechanacimiento;
                        AlumnoBd.Telefono = ObjAlum.Telefono;
                        AlumnoBd.Latitud = ObjAlum.Latitud;
                        AlumnoBd.Longitud = ObjAlum.Longitud;

                        Contexto.Alumnos.Update(AlumnoBd);
                        await Contexto.SaveChangesAsync();

                        RespuestaAPI.EsCorrecto = true;
                        RespuestaAPI.Valor = AlumnoBd.Codigoalumno;
                        RespuestaAPI.Mensaje = "Datos modificados correctamente";
                    }
                    else
                    {
                        RespuestaAPI.EsCorrecto = false;
                        RespuestaAPI.Mensaje = "No se encontró el alumno a modificar";
                    }
                }
            }
            catch (Exception ex)
            {
                RespuestaAPI.EsCorrecto = false;
                RespuestaAPI.Mensaje = ex.Message;
            }
            return Ok(RespuestaAPI);
        }

        [HttpDelete]
        [Route("Eliminar/{Cod}")]
        public async Task<IActionResult> Delete(int Cod)
        {
            var RespuestaApi = new ResponseAPI<int>();
            try
            {
                var AlumnoEliminar = await Contexto.Alumnos.FirstOrDefaultAsync(a => a.Codigoalumno == Cod);
                if (AlumnoEliminar != null)
                {
                    Contexto.Alumnos.Remove(AlumnoEliminar);
                    await Contexto.SaveChangesAsync();
                    RespuestaApi.EsCorrecto = true;
                    RespuestaApi.Mensaje = "Datos del alumno elimnado";
                }
                else
                {
                    RespuestaApi.EsCorrecto = false;
                    RespuestaApi.Mensaje = "Alumno no encontrado";
                }
            }
            catch (Exception ex)
            { 
            
            RespuestaApi.EsCorrecto= false;
            RespuestaApi.Mensaje= ex.Message;
            }

            return Ok(RespuestaApi);

        }

        [HttpGet]
        [Route("Buscar/{Cod}")]
        public async Task<IActionResult> Buscar(int Cod)
        {
            var RespuestaApi = new ResponseAPI<AlumnoDTO>();
            var AlumnoBuscado = new AlumnoDTO();
            try
            {
                var AlumnoBd = await Contexto.Alumnos.FirstOrDefaultAsync(a => a.Codigoalumno == Cod);

                // ¡Aquí estaba el error! Debe ser AlumnoBd, no AlumnoBuscado
                if (AlumnoBd != null)
                {
                    AlumnoBuscado.Codigoalumno = AlumnoBd.Codigoalumno;
                    AlumnoBuscado.Nombre = AlumnoBd.Nombre;
                    AlumnoBuscado.Genero = AlumnoBd.Genero;
                    AlumnoBuscado.Fechanacimiento = AlumnoBd.Fechanacimiento;
                    AlumnoBuscado.Telefono = AlumnoBd.Telefono;
                    AlumnoBuscado.Latitud = AlumnoBd.Latitud;
                    AlumnoBuscado.Longitud = AlumnoBd.Longitud;

                    RespuestaApi.EsCorrecto = true;
                    RespuestaApi.Valor = AlumnoBuscado;
                }
                else
                {
                    RespuestaApi.EsCorrecto = false;
                    RespuestaApi.Mensaje = "Alumno no encontrado";
                }
            }
            catch (Exception ex)
            {
                RespuestaApi.EsCorrecto = false;
                RespuestaApi.Mensaje = ex.Message;
            }

            return Ok(RespuestaApi);
        }
        [HttpPut]
        [Route("Modificar/{Cod}")]
        public async Task<IActionResult> Modificar(AlumnoDTO NuevosDatos,int Cod)
        {
            var RespuestaApi=new ResponseAPI<int>();

            try
            {
                var ALumnoBd = await Contexto.Alumnos.FirstOrDefaultAsync(a=>a.Codigoalumno==Cod);
                if (ALumnoBd != null)
                {
                    ALumnoBd.Codigoalumno = NuevosDatos.Codigoalumno;
                    ALumnoBd.Nombre = NuevosDatos.Nombre;
                    ALumnoBd.Genero = NuevosDatos.Genero;
                    ALumnoBd.Fechanacimiento = NuevosDatos.Fechanacimiento;
                    ALumnoBd.Telefono = NuevosDatos.Telefono;
                    ALumnoBd.Latitud = NuevosDatos.Latitud;
                    ALumnoBd.Longitud = NuevosDatos.Longitud;


                    Contexto.Alumnos.Update(ALumnoBd);
                    await Contexto.SaveChangesAsync();

                    RespuestaApi.EsCorrecto = true;
                    RespuestaApi.Valor = ALumnoBd.Codigoalumno;
                    RespuestaApi.Mensaje = "ALumno modificado";

                }
                else
                {
                    RespuestaApi.EsCorrecto = false;
                    RespuestaApi.Mensaje = "ALumno no enocntrado";

                }




            }
            catch (Exception ex)
            {

                RespuestaApi.EsCorrecto = false;
                RespuestaApi.Mensaje = ex.Message;

            }
            return Ok(RespuestaApi);
        }



    }
}
