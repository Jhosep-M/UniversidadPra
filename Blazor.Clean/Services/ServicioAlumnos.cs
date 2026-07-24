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
        public async Task<bool> Eliminar (int Cod)
        {
            var Resultado = await Http.DeleteAsync($"api/alumno/Eliminar/{Cod}");
            var respuesta = await Resultado.Content.ReadFromJsonAsync<ResponseAPI<int>>();
            if (respuesta!.EsCorrecto)
                return respuesta.EsCorrecto;
            else 
                throw new Exception(respuesta?.Mensaje);

        }

        public async Task<AlumnoDTO> Buscar(int Cod)
        {
            // Carga los datos correctamente usando la ruta "Buscar"
            var Resultado = await Http.GetFromJsonAsync<ResponseAPI<AlumnoDTO>>($"api/alumno/Buscar/{Cod}");
            if (Resultado!.EsCorrecto)
                return Resultado.Valor;
            else
                throw new Exception(Resultado.Mensaje);
        }
        public async Task<int> Modificar(AlumnoDTO NuevosDatos)
        {
            var Resultado = await Http.PutAsJsonAsync($"api/alumno/Modificar/{NuevosDatos.Codigoalumno}",NuevosDatos);
            var Respuesta = await Resultado.Content.ReadFromJsonAsync<ResponseAPI<int>>();

            if (Respuesta!.EsCorrecto)
                return Respuesta.Valor;
            else
                throw new Exception(Respuesta?.Mensaje); 


        }
    } 
}
