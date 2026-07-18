using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CNPMCK.Models;
using CNPMCK.Models.ViewModels;

namespace CNPMCK.Controllers
{
    public class TaiKhoansController : Controller
    {
        private QLDRLEntities8 db = new QLDRLEntities8();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = db.TaiKhoans
                .Include(x => x.VaiTro)
                .FirstOrDefault(x =>
                    x.TenDangNhap == model.TenDangNhap &&
                    x.MatKhau == model.MatKhau);

            if (user == null)
            {
                ModelState.AddModelError("Lỗi đăng nhập !", "Sai tên đăng nhập hoặc mật khẩu");
                return View(model);
            }

            // Lưu Session
            Session["TaiKhoanId"] = user.TaiKhoanId;
            Session["VaiTro"] = user.VaiTro.TenVaiTro;

            Session["SinhVienId"] = user.SinhVienId;
            Session["CoVanHocTapId"] = user.CoVanHocTapId;
            Session["PhongCTSVId"] = user.PhongCTSVId;
            Session["NguoiGiamSatId"] = user.NguoiGiamSatId;

            return RedirectToAction("RedirectByRole", "Home");
        }
        // GET: TaiKhoans
        public ActionResult Index()
        {
            var taiKhoans = db.TaiKhoans.Include(t => t.VaiTro);
            return View(taiKhoans.ToList());
        }

        // GET: TaiKhoans/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TaiKhoan taiKhoan = db.TaiKhoans.Find(id);
            if (taiKhoan == null)
            {
                return HttpNotFound();
            }
            return View(taiKhoan);
        }

        // GET: TaiKhoans/Create
        public ActionResult Create()
        {
            ViewBag.VaiTroId = new SelectList(db.VaiTroes, "VaiTroId", "TenVaiTro");
            return View();
        }

        // POST: TaiKhoans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "TaiKhoanId,TenDangNhap,MatKhau,VaiTroId,SinhVienId,CoVanHocTapId,PhongCTSVId,NguoiGiamSatId")] TaiKhoan taiKhoan)
        {
            if (ModelState.IsValid)
            {
                db.TaiKhoans.Add(taiKhoan);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.VaiTroId = new SelectList(db.VaiTroes, "VaiTroId", "TenVaiTro", taiKhoan.VaiTroId);
            return View(taiKhoan);
        }

        // GET: TaiKhoans/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TaiKhoan taiKhoan = db.TaiKhoans.Find(id);
            if (taiKhoan == null)
            {
                return HttpNotFound();
            }
            ViewBag.VaiTroId = new SelectList(db.VaiTroes, "VaiTroId", "TenVaiTro", taiKhoan.VaiTroId);
            return View(taiKhoan);
        }

        // POST: TaiKhoans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "TaiKhoanId,TenDangNhap,MatKhau,VaiTroId,SinhVienId,CoVanHocTapId,PhongCTSVId,NguoiGiamSatId")] TaiKhoan taiKhoan)
        {
            if (ModelState.IsValid)
            {
                db.Entry(taiKhoan).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.VaiTroId = new SelectList(db.VaiTroes, "VaiTroId", "TenVaiTro", taiKhoan.VaiTroId);
            return View(taiKhoan);
        }

        // GET: TaiKhoans/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TaiKhoan taiKhoan = db.TaiKhoans.Find(id);
            if (taiKhoan == null)
            {
                return HttpNotFound();
            }
            return View(taiKhoan);
        }

        // POST: TaiKhoans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TaiKhoan taiKhoan = db.TaiKhoans.Find(id);
            db.TaiKhoans.Remove(taiKhoan);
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
