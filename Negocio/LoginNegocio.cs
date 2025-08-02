using Datos;
using Persistencia;

namespace Negocio
{
    public class LoginNegocio
    {
        public LoginResponse login(string username, string password)
        {
            var persistencia = new LoginPersistencia();
            return persistencia.login(username, password);
        }

        public void desbloquearUsuario(string username)
        {
            var persistencia = new LoginPersistencia();
            persistencia.desbloquearUsuario(username);
        }
    }
}
