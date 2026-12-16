using Core.Clases;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfazes
{
    public interface ICuentaContableRepositorio
    {
        IEnumerable<CuentaContable> ListarTodas(bool soloActivas = true);
        IEnumerable<CuentaContable> ListarQuePermitenMovimientos(bool soloActivas = true);
        IEnumerable<CuentaContable> ListarPorTipo(string tipo, bool soloActivas = true);
        CuentaContable? ObtenerPorId(int idCuenta);
        CuentaContable? ObtenerPorCodigo(string codigoCuenta);
    }
}
