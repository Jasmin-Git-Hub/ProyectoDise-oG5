
using Microsoft.EntityFrameworkCore;
using ProyectoLuisRebazaNeira.Models;

namespace ProyectoLuisRebazaNeira.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Carrera> Carreras { get; set; }

        public DbSet<Consulta> Consultas { get; set; }
        public DbSet<RespuestaConsulta> RespuestasConsultas { get; set; }

        public DbSet<SolicitudAcademica> SolicitudesAcademicas { get; set; }
        public DbSet<HistorialSolicitud> HistorialSolicitudes { get; set; }
        public DbSet<DocumentoSolicitud> DocumentosSolicitudes { get; set; }

        public DbSet<TipoCita> TiposCita { get; set; }
        public DbSet<HorarioAtencion> HorariosAtencion { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<HistorialCita> HistorialCitas { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict);


    
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Carrera)
                .WithMany(c => c.Usuarios)
                .HasForeignKey(u => u.IdCarrera)
                .OnDelete(DeleteBehavior.Restrict);


           
            modelBuilder.Entity<Consulta>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Consultas)
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


           
            modelBuilder.Entity<RespuestaConsulta>()
                .HasOne(rc => rc.Consulta)
                .WithMany(c => c.RespuestaConsultas)
                .HasForeignKey(rc => rc.IdConsulta)
                .OnDelete(DeleteBehavior.Restrict);


       
            modelBuilder.Entity<RespuestaConsulta>()
                .HasOne(rc => rc.Usuario)
                .WithMany(u => u.RespuestasConsultas)
                .HasForeignKey(rc => rc.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


        
            modelBuilder.Entity<SolicitudAcademica>()
                .HasOne(sa => sa.Usuario)
                .WithMany(u => u.SolicitudesAcademicas)
                .HasForeignKey(sa => sa.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


            
            modelBuilder.Entity<HistorialSolicitud>()
                .HasOne(hs => hs.SolicitudAcademica)
                .WithMany(sa => sa.HistorialSolicitudes)
                .HasForeignKey(hs => hs.IdSolicitud)
                .OnDelete(DeleteBehavior.Restrict);


          
            modelBuilder.Entity<HistorialSolicitud>()
                .HasOne(hs => hs.Usuario)
                .WithMany(u => u.HistorialesSolicitudes)
                .HasForeignKey(hs => hs.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


         
            modelBuilder.Entity<DocumentoSolicitud>()
                .HasOne(ds => ds.SolicitudAcademica)
                .WithMany(sa => sa.DocumentosSolicitudes)
                .HasForeignKey(ds => ds.IdSolicitud)
                .OnDelete(DeleteBehavior.Restrict);


          
            modelBuilder.Entity<DocumentoSolicitud>()
                .HasOne(ds => ds.Usuario)
                .WithMany(u => u.DocumentosSolicitudes)
                .HasForeignKey(ds => ds.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Cita>()
                .HasOne(c => c.TipoCita)
                .WithMany(tc => tc.Citas)
                .HasForeignKey(c => c.IdTipoCita)
                .OnDelete(DeleteBehavior.Restrict);


          
            modelBuilder.Entity<HorarioAtencion>()
                .HasOne(h => h.Usuario)
                .WithMany(u => u.HorariosAtencion)
                .HasForeignKey(h => h.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


    
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.HorarioAtencion)
                .WithMany(h => h.Citas)
                .HasForeignKey(c => c.IdHorario)
                .OnDelete(DeleteBehavior.Restrict);


    
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Citas)
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


         
            modelBuilder.Entity<HistorialCita>()
                .HasOne(hc => hc.Cita)
                .WithMany(c => c.HistorialCitas)
                .HasForeignKey(hc => hc.IdCita)
                .OnDelete(DeleteBehavior.Restrict);


         
            modelBuilder.Entity<HistorialCita>()
                .HasOne(hc => hc.Usuario)
                .WithMany(u => u.HistorialesCitas)
                .HasForeignKey(hc => hc.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);


         
            modelBuilder.Entity<HistorialCita>()
                .HasOne(hc => hc.HorarioAnterior)
                .WithMany(h => h.HistorialesComoHorarioAnterior)
                .HasForeignKey(hc => hc.IdHorarioAnterior)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<HistorialCita>()
                .HasOne(hc => hc.HorarioNuevo)
                .WithMany(h => h.HistorialesComoHorarioNuevo)
                .HasForeignKey(hc => hc.IdHorarioNuevo)
                .OnDelete(DeleteBehavior.Restrict);


            

            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.NombreRol)
                .IsUnique();

            modelBuilder.Entity<Carrera>()
                .HasIndex(c => c.NombreCarrera)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<TipoCita>()
                .HasIndex(tc => tc.Nombre)
                .IsUnique();

            modelBuilder.Entity<Cita>()
                .HasIndex(c => c.CodigoSeguimiento)
                .IsUnique();


       
            modelBuilder.Entity<TipoCita>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_TipoCita_Duracion",
                        "[DuracionMinutos] BETWEEN 1 AND 1440");

                    t.HasCheckConstraint(
                        "CK_TipoCita_Modalidad",
                        "[PermitePresencial] = 1 OR [PermiteVirtual] = 1");
                });


  
            modelBuilder.Entity<HorarioAtencion>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_HorarioAtencion_Horas",
                        "[HoraInicio] < [HoraFin]");

                    t.HasCheckConstraint(
                        "CK_HorarioAtencion_DiaSemana",
                        "[DiaSemana] BETWEEN 0 AND 6");

                    t.HasCheckConstraint(
                        "CK_HorarioAtencion_Modalidad",
                        "[ModalidadDisponible] IN ('Presencial', 'Virtual', 'Ambas')");
                });


            modelBuilder.Entity<Cita>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Cita_Duracion",
                        "[DuracionMinutos] BETWEEN 1 AND 1440");

                    t.HasCheckConstraint(
                        "CK_Cita_Modalidad",
                        "[Modalidad] IN ('Presencial', 'Virtual')");

                    t.HasCheckConstraint(
                        "CK_Cita_Estado",
                        "[Estado] IN ('Confirmada', 'Atendida', 'Cancelada')");
                });



            modelBuilder.Entity<Rol>().HasData(
                new Rol
                {
                    IdRol = 1,
                    NombreRol = "Administrador",
                    Descripcion = "Administra y configura el sistema."
                },
                new Rol
                {
                    IdRol = 2,
                    NombreRol = "Personal Administrativo",
                    Descripcion = "Gestiona consultas, solicitudes y citas."
                },
                new Rol
                {
                    IdRol = 3,
                    NombreRol = "Postulante",
                    Descripcion = "Usuario interesado en ingresar al instituto."
                },
                new Rol
                {
                    IdRol = 4,
                    NombreRol = "Estudiante",
                    Descripcion = "Usuario que pertenece al instituto."
                }
            );
        }
    }
}
