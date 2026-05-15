using projeto1.Models;

namespace projeto1.internal interface
{
    public interface IUsuarioRepositorio
    {
        /*
         * interface funciona como um contrato define o que uma classe deve fazer e quais metodos e
         * propriedades terá, mas nao diz como deve fazer*/

        LoginViewModel validar(string email, string senha);
    }
}
