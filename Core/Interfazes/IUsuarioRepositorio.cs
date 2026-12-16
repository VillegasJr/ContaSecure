using Core.Clases;
using Core.Repositorios;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfazes
{
    public interface IUsuarioRepositorio
    {
        Usuario? Autenticar(string correo, string passwordPlano);
        Usuario? ObtenerPorId(int idUsuario);
        IEnumerable<Usuario> ListarTodos();
        int CrearUsuario(Usuario usuario, string passwordPlano);
    }
}
