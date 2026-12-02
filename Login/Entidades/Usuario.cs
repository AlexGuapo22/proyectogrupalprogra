namespace ProyectoGrupal.Entidades
{
    public class Usuario
    {
        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }

        // Datos de acceso (solo se usan al crear el usuario; la contraseña nunca se lee de la base).
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }
    }
}
