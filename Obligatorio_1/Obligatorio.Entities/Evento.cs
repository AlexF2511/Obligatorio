namespace Obligatorio.Entities
{
    public class Evento
    {
        public int IdEvento { get; set; }
        public DateTime Fecha { get; set; }
        public string Ubicacion { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
        public int CantAsist {  get; set; }
        public int IdCliente { get; set; }
        public int IdTipoEvento { get; set; }
    }
}
