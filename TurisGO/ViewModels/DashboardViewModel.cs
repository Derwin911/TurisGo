namespace TurisGO.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsuarios { get; set; }

        public int TotalVehiculos { get; set; }

        public int TotalDestinos { get; set; }

        public int TotalReservaciones { get; set; }

        public int TotalViajes { get; set; }

        public int ReservacionesPendientes { get; set; }

        public int ReservacionesConfirmadas { get; set; }

        public int ReservacionesCanceladas { get; set; }

        public int VehiculosDisponibles { get; set; }

        public int ViajesActivos { get; set; }
    }
}