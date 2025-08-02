using Datos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;

namespace Persistencia
{
    public class LoginPersistencia
    {
        // Control de intentos fallidos por usuario
        private static Dictionary<string, int> intentosFallidos = new Dictionary<string, int>();
        private static HashSet<string> usuariosBloqueados = new HashSet<string>();

        public LoginResponse login(string username, string password)
        {
            if (usuariosBloqueados.Contains(username))
                throw new Exception("El usuario se encuentra bloqueado. Contacte al administrador.");

            var datos = new LoginRequest { user = username, password = password };
            var jsonData = JsonConvert.SerializeObject(datos);
            HttpResponseMessage response = WebHelper.Post("tpIntensivo/login", jsonData);

            if (response.IsSuccessStatusCode)
            {
                intentosFallidos.Remove(username);
                usuariosBloqueados.Remove(username);

                string result = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<LoginResponse>(result);
            }
            else
            {
                if (!intentosFallidos.ContainsKey(username))
                    intentosFallidos[username] = 0;

                intentosFallidos[username]++;

                if (intentosFallidos[username] >= 3)
                    usuariosBloqueados.Add(username);

                throw new Exception("Usuario o contraseña incorrectos.");
            }
        }

        public void desbloquearUsuario(string username)
        {
            usuariosBloqueados.Remove(username);
            intentosFallidos.Remove(username);
        }
    }
}
