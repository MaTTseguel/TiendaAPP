using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProyectoTiendaAPP.Models;

namespace ProyectoTiendaAPP.Controllers
{
    public class AccesoController : Controller
    {
        
        GestionTiendaEntities conexion = new GestionTiendaEntities();

        
        public ActionResult AccesoUsuario()
        {
            return View();
        }
        
        [HttpPost]
        public ActionResult AccesoUsuario(Usuarios datos)
        {
            
            if (ModelState.IsValid)
            {
                
                var usuario = conexion.Usuarios.FirstOrDefault(u => u.CorreoElectronico == datos.CorreoElectronico && u.Clave == datos.Clave);
                
                if (usuario != null)
                {
                    
                    if (usuario.IdRol == 1)
                    {
                        
                        return RedirectToAction("GestionAdministrador", "Gestion");
                    }
                    else if (usuario.IdRol == 2)
                    {
                        
                        return RedirectToAction("GestionUsuario", "Gestion");
                    }
                    else
                    {
                        
                        return RedirectToAction("Error", "Gestion");
                    }
                }
            }
            
            return View();
        }
    }
}