using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProyectoTiendaAPP.Models;

namespace ProyectoTiendaAPP.Controllers
{
    public class TiendaController : Controller
    {
        
        GestionTiendaEntities conexion = new GestionTiendaEntities();

        
        public ActionResult ListaTienda()
        {
            
            ViewBag.rolusuario = 1;

            
            var tiendas = conexion.Tienda.ToList();
            return View(tiendas);
        }
        
        public ActionResult CrearTienda()
        {
           
            ViewBag.rolusuario = 1;
            return View();
        }

        
        [HttpPost]
        
        public ActionResult CrearTienda([Bind(Include = "IdTienda,Nombre,Direccion,Comuna,Ciudad,Activo")] Tienda tiendas)
        {
            
            if (ModelState.IsValid)
            {
                
                conexion.Tienda.Add(tiendas);
                conexion.SaveChanges();
                
                return RedirectToAction("ListaTienda");
            }
            
            return View(tiendas);
        }

        
        public ActionResult EditarTienda(int? id)
        {
            
            ViewBag.rolusuario = 1;
            
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            
            Tienda tiendas = conexion.Tienda.Find(id);
            
            if (tiendas == null)
            {
                return HttpNotFound();
            }
           
            return View(tiendas);
        }

        
        [HttpPost]
        
        public ActionResult EditarTienda([Bind(Include = "IdTienda,Nombre,Direccion,Comuna,Ciudad,Activo")] Tienda tiendas)
        {
            
            if (ModelState.IsValid)
            {
                
                conexion.Entry(tiendas).State = System.Data.Entity.EntityState.Modified;
                conexion.SaveChanges();
                
                return RedirectToAction("ListaTienda");
            }
            
            return View(tiendas);
        }

        
        public ActionResult DetalleTienda(int? id)
        {
            
            ViewBag.rolusuario = 1;
            
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            
            Tienda tiendas = conexion.Tienda.Find(id);
            
            if (tiendas == null)
            {
                return HttpNotFound();
            }
            
            return View(tiendas);
        }

        
        public ActionResult BorrarTienda(int? id)
        {
            
            ViewBag.rolusuario = 1;
            
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Tienda tiendas = conexion.Tienda.Find(id);
            
            if (tiendas == null)
            {
                return HttpNotFound();
            }
            
            return View(tiendas);
        }

        
        [HttpPost, ActionName("BorrarTienda")]

        public ActionResult BorrarTienda(int id)
        {
            
            Tienda tiendas = conexion.Tienda.Find(id);
            
            conexion.Tienda.Remove(tiendas);
            
            conexion.SaveChanges();
            
            return RedirectToAction("ListaTienda");
        }
    }
}