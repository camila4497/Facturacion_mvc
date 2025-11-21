using Facturacion_mvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Facturacion_mvc.Controllers
{
    public class TBLclientesController : Controller
    {
        // GET: TBLclientes
        public ActionResult Index()
        {
            BDFacturacion db = new BDFacturacion();
            var clientes = db.TBLCLIENTES;
            return View(clientes.ToList());
        }
        public ActionResult Nuevo()
        {
            BDFacturacion db = new BDFacturacion();
            return View();
        }
        [HttpPost]
        public ActionResult Nuevo(FormCollection collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    BDFacturacion db = new BDFacturacion();
                    var NuevoDatos = new TBLCLIENTES();
                    NuevoDatos.StrNombre = collection["strNombre"];
                    NuevoDatos.NumDocumento = long.Parse(collection["NumDocumento"]);
                    NuevoDatos.StrDireccion = collection["StrDireccion"];
                    NuevoDatos.StrTelefono = collection["StrTelefono"];
                    NuevoDatos.StrEmail = collection["StrEmail"];
                    NuevoDatos.DtmFechaModifica = DateTime.Now.Date;
                    NuevoDatos.StrUsuarioModifica = "javier";
                    db.TBLCLIENTES.Add(NuevoDatos);
                    db.SaveChanges();
                    return Redirect("/TBLclientes/index");
                }
                return View(collection);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public ActionResult Editar(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "TBLclientes");
            }
            BDFacturacion db = new BDFacturacion();
            var DatosEmple = db.TBLCLIENTES.Find(id.Value);
            if (DatosEmple == null)
            {
                return HttpNotFound();
            }
           return View(DatosEmple);
        }
        [HttpPost]
        public ActionResult Editar(TBLCLIENTES model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (BDFacturacion db = new BDFacturacion())
                    {
                        var DatosModifi = db.TBLCLIENTES.Find(model.IdCliente);
                        DatosModifi.StrNombre = model.StrNombre;
                        DatosModifi.NumDocumento = model.NumDocumento;
                        DatosModifi.StrDireccion = model.StrDireccion;
                        DatosModifi.StrTelefono = model.StrTelefono;
                        DatosModifi.StrEmail = model.StrEmail;
                        DatosModifi.DtmFechaModifica = DateTime.Now.Date;
                        DatosModifi.StrUsuarioModifica = "javier";
                        db.Entry(DatosModifi).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                    }
                    return Redirect("/TBLclientes/Index");
                }
                return View(model);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet]
        public ActionResult Borrar(int id)
        {
            try
            {
                using (BDFacturacion db = new BDFacturacion())
                {
                    var otabla = db.TBLCLIENTES.Find(id);
                    db.TBLCLIENTES.Remove(otabla);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Redirect("/TBLclientes/Index");
        }
    }
}
