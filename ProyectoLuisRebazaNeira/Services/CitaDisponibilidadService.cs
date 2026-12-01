
using ProyectoLuisRebazaNeira.Data;
using ProyectoLuisRebazaNeira.Models;
using Microsoft.EntityFrameworkCore;

namespace ProyectoLuisRebazaNeira.Services
{
    public class CitaDisponibilidadService
    {
        private readonly AppDbContext _appDbContext;



        public CitaDisponibilidadService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }



        public async Task<(HorarioAtencion? Horario, DateTime? FechaHora)>
            BuscarHorarioDisponibleAsync(
                DateTime fecha,
                string modalidad,
                int duracionMinutos,
                int? idCitaExcluir = null)
        {
     

            if (duracionMinutos < 1 || duracionMinutos > 1440)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(duracionMinutos),
                    "La duración debe estar entre 1 y 1440 minutos."
                );
            }

            if (modalidad != "Presencial" &&
                modalidad != "Virtual")
            {
                throw new ArgumentException(
                    "La modalidad debe ser Presencial o Virtual.",
                    nameof(modalidad)
                );
            }


            if (fecha.Date < DateTime.Today)
            {
                return (null, null);
            }


       

            int diaSemana = (int)fecha.DayOfWeek;


            var horarios = await _appDbContext.HorariosAtencion
                .AsNoTracking()
                .Where(h =>
                    h.Activo &&
                    h.DiaSemana == diaSemana &&
                    h.Usuario.Activo &&
                    h.Usuario.Rol.NombreRol == "Personal Administrativo" &&
                    (h.ModalidadDisponible == "Ambas" ||
                     h.ModalidadDisponible == modalidad))
                .OrderBy(h => h.HoraInicio)
                .ToListAsync();


            if (!horarios.Any())
            {
                return (null, null);
            }



            DateTime fechaInicio = fecha.Date;
            DateTime fechaFin = fechaInicio.AddDays(1);


            var citasDia = await _appDbContext.Citas
                .AsNoTracking()
                .Where(c =>
                    c.FechaHoraProgramada >= fechaInicio &&
                    c.FechaHoraProgramada < fechaFin &&
                    c.Estado != "Cancelada" &&
                    (!idCitaExcluir.HasValue ||
                     c.IdCita != idCitaExcluir.Value))
                .Select(c => new
                {
                    IdUsuario = c.HorarioAtencion.IdUsuario,
                    c.FechaHoraProgramada,
                    c.DuracionMinutos
                })
                .OrderBy(c => c.FechaHoraProgramada)
                .ToListAsync();



            var opciones =
                new List<(HorarioAtencion Horario, DateTime FechaHora)>();


            DateTime ahora = DateTime.Now;


       

            foreach (var horario in horarios)
            {
            
                DateTime inicioDisponible = fecha.Date.Add(
                    horario.HoraInicio.ToTimeSpan()
                );


                DateTime finHorario = fecha.Date.Add(
                    horario.HoraFin.ToTimeSpan()
                );


               

                if (fecha.Date == ahora.Date)
                {
                    DateTime siguienteMinuto = new DateTime(
                        ahora.Year,
                        ahora.Month,
                        ahora.Day,
                        ahora.Hour,
                        ahora.Minute,
                        0
                    );

                   
                    if (ahora > siguienteMinuto)
                    {
                        siguienteMinuto = siguienteMinuto.AddMinutes(1);
                    }


              
                    if (inicioDisponible < siguienteMinuto)
                    {
                        inicioDisponible = siguienteMinuto;
                    }
                }


              
                var citasPersonal = citasDia
                    .Where(c =>
                        c.IdUsuario == horario.IdUsuario)
                    .ToList();



                foreach (var cita in citasPersonal)
                {
                    DateTime finCita = cita.FechaHoraProgramada
                        .AddMinutes(cita.DuracionMinutos);


                    if (finCita <= inicioDisponible)
                    {
                        continue;
                    }


                   
                    if (cita.FechaHoraProgramada >=
                        inicioDisponible.AddMinutes(duracionMinutos))
                    {
                        break;
                    }


                 
                    inicioDisponible = finCita;
                }



                DateTime finNuevaCita = inicioDisponible
                    .AddMinutes(duracionMinutos);


                if (finNuevaCita <= finHorario)
                {
                    opciones.Add((horario, inicioDisponible));
                }
            }


            if (!opciones.Any())
            {
                return (null, null);
            }


            var mejorOpcion = opciones
                .OrderBy(o => o.FechaHora)
                .ThenBy(o => o.Horario.IdUsuario)
                .ThenBy(o => o.Horario.IdHorario)
                .First();


            return (
                mejorOpcion.Horario,
                mejorOpcion.FechaHora
            );
        }
    }
}
