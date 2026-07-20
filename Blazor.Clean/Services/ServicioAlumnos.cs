using Blazor.Shared;
using System.Net.Http.Json;

namespace Blazor.Clean.Services
{
    public class ServicioAlumnos
    {
        private HttpClient Http;

        public ServicioAlumnos(HttpClient http)
        {
            Http = http; 
           
        }
        public async Task<List<AlumnoDTO>> Lista()
        {
            var Resultado= await Http.GetFromJsonAsync<ResponseAPI<List<AlumnoDTO>>>("api/Alumno/Lista");
            if(Resultado! .EsCorrecto)
                return Resultado.Valor;
            else 
                throw new Exception(Resultado.Mensaje);
        }
        public async Task<int> Guardar( AlumnoDTO ObjAlu)
        {
            var Resultado = await Http.PostAsJsonAsync("api/Alumno/Guardar", ObjAlu);
            var Respuesta = await Resultado.Content.ReadFromJsonAsync<ResponseAPI<int>>();
            if (Respuesta!.EsCorrecto)
                return Respuesta.Valor;
            else
                throw new Exception(Respuesta.Mensaje);
        }
    }
}
