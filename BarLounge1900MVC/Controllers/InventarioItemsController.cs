using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using BarLounge1900Web.Models;

namespace BarLounge1900MVC.Controllers
{
    public class InventarioItemsController : Controller
    {
        private BarLoungeContext db = new BarLoungeContext();

        // GET: InventarioItems
        public ActionResult Index()
        {
            return View(db.InventarioItems.ToList());
        }

        // GET: InventarioItems/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventarioItem inventarioItem = db.InventarioItems.Find(id);
            if (inventarioItem == null)
            {
                return HttpNotFound();
            }
            return View(inventarioItem);
        }

        // GET: InventarioItems/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InventarioItems/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Producto,Cantidad")] InventarioItem inventarioItem)
        {
            if (ModelState.IsValid)
            {
                db.InventarioItems.Add(inventarioItem);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(inventarioItem);
        }

        // GET: InventarioItems/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventarioItem inventarioItem = db.InventarioItems.Find(id);
            if (inventarioItem == null)
            {
                return HttpNotFound();
            }
            return View(inventarioItem);
        }

        // POST: InventarioItems/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Producto,Cantidad")] InventarioItem inventarioItem)
        {
            if (ModelState.IsValid)
            {
                db.Entry(inventarioItem).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(inventarioItem);
        }

        // GET: InventarioItems/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InventarioItem inventarioItem = db.InventarioItems.Find(id);
            if (inventarioItem == null)
            {
                return HttpNotFound();
            }
            return View(inventarioItem);
        }

        // POST: InventarioItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            InventarioItem inventarioItem = db.InventarioItems.Find(id);
            db.InventarioItems.Remove(inventarioItem);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
