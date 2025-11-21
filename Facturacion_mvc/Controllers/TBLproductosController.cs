using Facturacion_mvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Data.Entity;

namespace Facturacion_mvc.Controllers
{
    public class TBLproductosController : Controller
    {
        // GET: TBLproductos
        private string GetValue(FormCollection collection, string key)
        {
            return collection[key] ?? string.Empty;
        }
        public ActionResult Index()
        {
            BDFacturacion db = new BDFacturacion();
            var productos = db.TBLPRODUCTO;
            return View(productos.ToList());
        }
        public ActionResult Nuevo()
        {
            BDFacturacion db = new BDFacturacion();
            ViewBag.IdCategoria = new SelectList(db.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion");
            return View();
        }
        [HttpPost]
        public ActionResult Nuevo(FormCollection collection, HttpPostedFileBase FotoProducto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    BDFacturacion dbReloadInvalid = new BDFacturacion();
                    ViewBag.IdCategoria = new SelectList(dbReloadInvalid.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion", collection["IdCategoria"]);
                    ModelState.AddModelError("", "Por favor, revise y complete todos los campos requeridos correctamente.");
                    return View();
                }
                BDFacturacion db = new BDFacturacion();
                var NuevoDatos = new TBLPRODUCTO();
                if (FotoProducto != null && FotoProducto.ContentLength > 0)
                {
                    string nombreArchivo = Path.GetFileName(FotoProducto.FileName);
                    string rutaDirectorio = Server.MapPath("~/Images/Productos/");
                    if (!Directory.Exists(rutaDirectorio))
                    {
                        Directory.CreateDirectory(rutaDirectorio);
                    }
                    string rutaCompleta = Path.Combine(rutaDirectorio, nombreArchivo);
                    FotoProducto.SaveAs(rutaCompleta);
                    NuevoDatos.strFoto = "/Images/Productos/" + nombreArchivo;
                }
                else
                {
                    NuevoDatos.strFoto = "/Images/default.png";
                }
                NuevoDatos.StrNombre = GetValue(collection, "StrNombre");
                NuevoDatos.StrCodigo = GetValue(collection, "StrCodigo");
                NuevoDatos.StrDetalle = GetValue(collection, "StrDetalle");
                string precioCompraStr = GetValue(collection, "NumPrecioCompra");
                NuevoDatos.NumPrecioCompra = double.Parse(string.IsNullOrEmpty(precioCompraStr) ? "0" : precioCompraStr);
                string precioVentaStr = GetValue(collection, "NumPrecioVenta");
                NuevoDatos.NumPrecioVenta = double.Parse(string.IsNullOrEmpty(precioVentaStr) ? "0" : precioVentaStr);
                string numStockStr = GetValue(collection, "NumStock");
                NuevoDatos.NumStock = int.Parse(string.IsNullOrEmpty(numStockStr) ? "0" : numStockStr);
                string idCategoriaStr = GetValue(collection, "IdCategoria");
                NuevoDatos.IdCategoria = int.Parse(string.IsNullOrEmpty(idCategoriaStr) ? "0" : idCategoriaStr);
                NuevoDatos.DtmFechaModifica = DateTime.Now.Date; 
                NuevoDatos.StrUsuarioModifica = "javier";
                db.TBLPRODUCTO.Add(NuevoDatos);
                db.SaveChanges();
                return RedirectToAction("Index", "TBLproductos");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al guardar el producto. Causa: " + ex.Message;
                BDFacturacion dbReloadCatch = new BDFacturacion();
                ViewBag.IdCategoria = new SelectList(dbReloadCatch.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion");
                return View();
            }
        }
        [HttpGet]
        public ActionResult Editar(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index", "TBLproductos");
            }
            BDFacturacion db = new BDFacturacion();
            var DatosProducto = db.TBLPRODUCTO.Find(id.Value);
            if (DatosProducto == null)
            {
                return HttpNotFound();
            }
            BDFacturacion db2 = new BDFacturacion();
            ViewBag.IdCategoria = new SelectList(db2.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion",
            DatosProducto.IdCategoria);
            return View(DatosProducto);
        }
        [HttpPost]
        public ActionResult Editar(TBLPRODUCTO model, HttpPostedFileBase FotoProducto)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (BDFacturacion db = new BDFacturacion())
                    {
                        var DatosModifi = db.TBLPRODUCTO.Find(model.IdProducto);
                        if (DatosModifi == null)
                        {
                            return HttpNotFound();
                        }
                        if (FotoProducto != null && FotoProducto.ContentLength > 0)
                        {
                            if (!string.IsNullOrEmpty(DatosModifi.strFoto) && DatosModifi.strFoto != "/Images/default.png")
                            {
                                string rutaAntigua = Server.MapPath(DatosModifi.strFoto);
                                if (System.IO.File.Exists(rutaAntigua))
                                {
                                    System.IO.File.Delete(rutaAntigua);
                                }
                            }
                            string nombreArchivo = Path.GetFileName(FotoProducto.FileName);
                            string rutaDirectorio = Server.MapPath("~/Images/Productos/");
                            if (!Directory.Exists(rutaDirectorio))
                            {
                                Directory.CreateDirectory(rutaDirectorio);
                            }
                            string rutaCompleta = Path.Combine(rutaDirectorio, nombreArchivo);
                            FotoProducto.SaveAs(rutaCompleta);
                            DatosModifi.strFoto = "/Images/Productos/" + nombreArchivo;
                        }
                        DatosModifi.StrNombre = model.StrNombre;
                        DatosModifi.StrCodigo = model.StrCodigo;
                        DatosModifi.StrDetalle = model.StrDetalle;
                        DatosModifi.NumPrecioCompra = model.NumPrecioCompra;
                        DatosModifi.NumPrecioVenta = model.NumPrecioVenta;
                        DatosModifi.NumStock = model.NumStock;
                        DatosModifi.IdCategoria = model.IdCategoria;
                        DatosModifi.DtmFechaModifica = DateTime.Now.Date;
                        DatosModifi.StrUsuarioModifica = "javier";
                        db.Entry(DatosModifi).State = EntityState.Modified;
                        db.SaveChanges();
                    }
                    return RedirectToAction("Index", "TBLproductos");
                }
                using (BDFacturacion dbReload = new BDFacturacion())
                {
                    ViewBag.IdCategoria = new SelectList(dbReload.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion", model.IdCategoria);
                }
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error al editar el producto. Causa: " + ex.Message;
                BDFacturacion dbReloadCatch = new BDFacturacion();
                ViewBag.IdCategoria = new SelectList(dbReloadCatch.TBLCATEGORIA_PROD, "IdCategoria", "StrDescripcion", model.IdCategoria);
                return View(model);
            }
        }

        [HttpGet]
        public ActionResult Borrar(int id)
        {
            try
            {
                using (BDFacturacion db = new BDFacturacion())
                {
                    var otabla = db.TBLPRODUCTO.Find(id);
                    db.TBLPRODUCTO.Remove(otabla);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return Redirect("/TBLproductos/Index");
        }
    }
}