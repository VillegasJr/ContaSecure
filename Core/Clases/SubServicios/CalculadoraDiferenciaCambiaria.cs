using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Clases.SubServicios
{
    public sealed record ResultadoCalculoPagoCfdi(
        decimal SaldoAnteriorMoneda,
        decimal MontoPagadoMoneda,
        decimal SaldoInsolutoMoneda,
        decimal MontoPagadoMxn,
        decimal DiferenciaCambiariaMxn);
    public class CalculadoraDiferenciaCambiaria
    {
        public decimal CalcularSaldoInsoluto(decimal saldoAnteriorMoneda, decimal montoPagadoMoneda)
        {
            ValidarMontos(saldoAnteriorMoneda, montoPagadoMoneda);

            if (montoPagadoMoneda > saldoAnteriorMoneda)
                throw new ArgumentException("El monto pagado no puede exceder el saldo anterior.");

            return Math.Round(saldoAnteriorMoneda - montoPagadoMoneda, 2, MidpointRounding.AwayFromZero);
        }

        public decimal CalcularMontoEnMxn(decimal montoMoneda, decimal tipoCambio)
        {
            if (montoMoneda < 0)
                throw new ArgumentException("El monto no puede ser negativo.", nameof(montoMoneda));

            if (tipoCambio <= 0)
                throw new ArgumentException("El tipo de cambio debe ser mayor a cero.", nameof(tipoCambio));

            return Math.Round(montoMoneda * tipoCambio, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Calcula la diferencia cambiaria en MXN entre el tipo de cambio de origen (CFDI)
        /// y el tipo de cambio aplicado en el pago.
        /// </summary>
        public decimal CalcularDiferenciaCambiariaMxn(
            decimal montoPagadoMoneda,
            decimal tipoCambioOrigen,
            decimal tipoCambioPago)
        {
            if (montoPagadoMoneda < 0)
                throw new ArgumentException("El monto pagado no puede ser negativo.", nameof(montoPagadoMoneda));

            if (tipoCambioOrigen <= 0 || tipoCambioPago <= 0)
                throw new ArgumentException("Los tipos de cambio deben ser mayores a cero.");

            decimal diferencia = montoPagadoMoneda * (tipoCambioPago - tipoCambioOrigen);
            return Math.Round(diferencia, 2, MidpointRounding.AwayFromZero);
        }

        public ResultadoCalculoPagoCfdi CalcularDetallePago(
            decimal saldoAnteriorMoneda,
            decimal montoPagadoMoneda,
            decimal tipoCambioOrigen,
            decimal tipoCambioPago)
        {
            decimal saldoInsoluto = CalcularSaldoInsoluto(saldoAnteriorMoneda, montoPagadoMoneda);
            decimal montoPagadoMxn = CalcularMontoEnMxn(montoPagadoMoneda, tipoCambioPago);
            decimal diferenciaMxn = CalcularDiferenciaCambiariaMxn(montoPagadoMoneda, tipoCambioOrigen, tipoCambioPago);

            return new ResultadoCalculoPagoCfdi(
                SaldoAnteriorMoneda: Math.Round(saldoAnteriorMoneda, 2, MidpointRounding.AwayFromZero),
                MontoPagadoMoneda: Math.Round(montoPagadoMoneda, 2, MidpointRounding.AwayFromZero),
                SaldoInsolutoMoneda: saldoInsoluto,
                MontoPagadoMxn: montoPagadoMxn,
                DiferenciaCambiariaMxn: diferenciaMxn
            );
        }

        private static void ValidarMontos(decimal saldoAnterior, decimal montoPagado)
        {
            if (saldoAnterior < 0)
                throw new ArgumentException("El saldo anterior no puede ser negativo.", nameof(saldoAnterior));

            if (montoPagado <= 0)
                throw new ArgumentException("El monto pagado debe ser mayor a cero.", nameof(montoPagado));
        }
    }
}
