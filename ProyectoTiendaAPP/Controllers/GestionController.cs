using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace ProyectoTiendaAPP.Controllers
{
    public class GestionController : Controller
    {
        
        public ActionResult GestionAdministrador()
        {
           
            ViewBag.rolUsuario = 1;
            return View();
        }

        
        public ActionResult GestionUsuario()
        {
            
            ViewBag.rolUsuario = 2;
            return View();
        }

       
        public ActionResult CerrarSesion()
        {
            
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Home");
        }
    }
}