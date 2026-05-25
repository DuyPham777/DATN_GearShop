using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebsiteLaptopphukien.Models;

namespace WebsiteLaptopphukien.Areas.Admin.Controllers
{
    public class ProductController : BaseController
    {
        private WebsiteBanDoGiaDungDbContext db = new WebsiteBanDoGiaDungDbContext();

        // GET: Admin/Product
        public ActionResult Index()
        {
            ViewBag.countTrash = db.Products.Where(m => m.Status == 0).Count();
            var list = from p in db.Products
                       join c in db.Categorys
                       on p.CateID equals c.ID
                       where p.Status != 0
                       where p.CateID == c.ID
                       orderby p.Created_at descending
                       select new ProductCategory()
                       {
                           ProductId = p.ID,
                           ProductImg = p.Image,
                           ProductName = p.Name,
                           ProductStatus = p.Status,
                           ProductDiscount = p.Discount,
                           CategoryName = c.Name,
                           QuantitySum = p.Quantity
                       };
            return View(list.ToList());
        }
        public ActionResult Trash()
        {
            var list = from p in db.Products
                       join c in db.Categorys
                       on p.CateID equals c.ID
                       where p.Status == 0
                       where p.CateID == c.ID
                       orderby p.Created_at descending
                       select new ProductCategory()
                       {
                           ProductId = p.ID,
                           ProductImg = p.Image,
                           ProductName = p.Name,
                           ProductStatus = p.Status,
                           ProductDiscount = p.Discount,
                           CategoryName = c.Name
                       };
            return View(list.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                Notification.set_flash("Không tồn tại!", "warning");
                return RedirectToAction("Index");
            }
            MProduct mProduct = db.Products.Find(id);
            if (mProduct == null)
            {
                Notification.set_flash("Không tồn tại!", "warning");
                return RedirectToAction("Index");
            }
            return View(mProduct);
        }

        public ActionResult Create()
        {
            MCategory mCategory = new MCategory();
            ViewBag.ListCat = new SelectList(db.Categorys.Where(m => m.Status != 0), "ID", "Name", 0);
            ViewBag.ListOwner = new SelectList(db.ProductOwners.Where(x=>x.Status!=0).ToList(), "ID", "Name", 0);
            return View();
        }

        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MProduct mProduct)
        {
            ViewBag.ListCat = new SelectList(db.Categorys.Where(m => m.Status != 0), "ID", "Name", 0);
            
                mProduct.Price = mProduct.Price;
                mProduct.ProPrice = mProduct.ProPrice;

                String strSlug = XString.ToAscii(mProduct.Name);
                mProduct.Slug = strSlug;
                mProduct.NewPromotion = "Khuyến mãi";
                mProduct.Specification = "Đặt món";
                mProduct.MetaKey = "Đặt món";
                mProduct.MetaDesc = "Đặt món";
                mProduct.Discount = 2;
                mProduct.Installment = 2;
                mProduct.Created_at = DateTime.Now;
                mProduct.Created_by = 1;
                mProduct.Updated_at = DateTime.Now;
                mProduct.Updated_by = 1;

                // Upload file
                var file = Request.Files["Image"];
                if (file != null && file.ContentLength > 0)
                {
                    String filename = strSlug + file.FileName.Substring(file.FileName.LastIndexOf("."));
                    mProduct.Image = filename;
                    String Strpath = Path.Combine(Server.MapPath("~/Public/images/products/"), filename);
                    file.SaveAs(Strpath);
                }
                
                db.Products.Add(mProduct);
                db.SaveChanges();
                Notification.set_flash("Thêm mới sản phẩm thành công!", "success");
                return RedirectToAction("Index");
        }

        public ActionResult Edit(int? id)
        {
            ViewBag.ListCat = new SelectList(db.Categorys.Where(x=>x.Status!= 0).ToList(), "ID", "Name", 0);
            ViewBag.ListOwner = new SelectList(db.ProductOwners.Where(x => x.Status != 0).ToList(), "ID", "Name", 0);
            MProduct mProduct = db.Products.Find(id);
            if (mProduct == null)
            {
                Notification.set_flash("404!", "warning");
                return RedirectToAction("Index", "Product");
            }
            return View(mProduct);
        }

        [HttpPost, ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MProduct mProduct)
        {
            ViewBag.ListCat = new SelectList(db.Categorys.Where(x => x.Status != 0).ToList(), "ID", "Name", 0);
            ViewBag.ListOwner = new SelectList(db.ProductOwners.Where(x => x.Status != 0).ToList(), "ID", "Name", 0);
                String strSlug = XString.ToAscii(mProduct.Name);
                mProduct.Slug = strSlug;
                mProduct.NewPromotion = "Khuyến mãi";
                mProduct.Specification = "Đặt món";
                mProduct.MetaKey = "Đặt món";
                mProduct.MetaDesc = "Đặt món";
                mProduct.Discount = 2;
                mProduct.Installment = 2;
                mProduct.Updated_at = DateTime.Now;
                mProduct.Updated_by = 1;

                // Upload file
                var file = Request.Files["Image"];
                if (file != null && file.ContentLength > 0)
                {
                    String filename = strSlug + file.FileName.Substring(file.FileName.LastIndexOf("."));
                    mProduct.Image = filename;
                    String Strpath = Path.Combine(Server.MapPath("~/Public/images/products/"), filename);
                    file.SaveAs(Strpath);
                }
                
                db.Entry(mProduct).State = EntityState.Modified;
                db.SaveChanges();
                Notification.set_flash("Đã cập nhật lại thông tin sản phẩm!", "success");
                return RedirectToAction("Index");
        }

        public ActionResult DelTrash(int? id)
        {
            MProduct mProduct = db.Products.Find(id);
            mProduct.Status = 0;

            mProduct.Updated_at = DateTime.Now;
            mProduct.Updated_by = 1;
            db.Entry(mProduct).State = EntityState.Modified;
            db.SaveChanges();
            Notification.set_flash("Ném thành công vào thùng rác!" + " ID = " + id, "success");
            return RedirectToAction("Index");
        }
        public ActionResult Undo(int? id)
        {
            MProduct mProduct = db.Products.Find(id);
            mProduct.Status = 2;

            mProduct.Updated_at = DateTime.Now;
            mProduct.Updated_by = 1;
            db.Entry(mProduct).State = EntityState.Modified;
            db.SaveChanges();
            Notification.set_flash("Khôi phục thành công!" + " ID = " + id, "success");
            return RedirectToAction("Trash");
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                Notification.set_flash("Không tồn tại !", "warning");
                return RedirectToAction("Trash");
            }
            MProduct mProduct = db.Products.Find(id);
            if (mProduct == null)
            {
                Notification.set_flash("Không tồn tại !", "warning");
                return RedirectToAction("Trash");
            }
            return View(mProduct);
        }

        // POST: Admin/Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            MProduct mProduct = db.Products.Find(id);
            db.Products.Remove(mProduct);
            db.SaveChanges();
            Notification.set_flash("Đã xóa vĩnh viễn sản phẩm!", "danger");
            return RedirectToAction("Trash");
        }

        [HttpPost]
        public JsonResult changeStatus(int id)
        {
            MProduct mProduct = db.Products.Find(id);
            mProduct.Status = (mProduct.Status == 1) ? 2 : 1;

            mProduct.Updated_at = DateTime.Now;
            mProduct.Updated_by = 1;
            db.Entry(mProduct).State = EntityState.Modified;
            db.SaveChanges();
            return Json(new { Status = mProduct.Status });
        }
        [HttpPost]
        public JsonResult changeDiscount(int id)
        {
            MProduct mProduct = db.Products.Find(id);
            mProduct.Discount = (mProduct.Discount == 1) ? 2 : 1;

            mProduct.Updated_at = DateTime.Now;
            mProduct.Updated_by = 1;
            db.Entry(mProduct).State = EntityState.Modified;
            db.SaveChanges();
            
            return Json(new { Discount = mProduct.Discount });
        }

        public ActionResult Statistical()
        {
            var list = from o in db.Orders
                       join od in db.Orderdetails on o.ID equals od.OrderID
                       where o.Trash != 1 && o.Status != 0
                       join p in db.Products on od.ProductID equals p.ID
                       group od by new { p.ID, p.Name, p.Image,od.Quantity } into groupb
                       orderby groupb.Key.ID descending
                       select new ProductTop
                       {
                           Id = groupb.Key.ID,
                           Img = groupb.Key.Image,
                           Name = groupb.Key.Name,
                           Count = groupb.Sum(m => m.Quantity)
                       };

            return View(list.ToList());
        }
        [HttpGet]
        public JsonResult GetVariantConfig(int id)
        {
            var cfg = db.ProductVariantConfigs.FirstOrDefault(c => c.ProductID == id);
            if (cfg == null) return Json(null, JsonRequestBehavior.AllowGet);
            return Json(new
            {
                cfg.Attr1Label,
                cfg.Attr1HasColor,
                cfg.Attr2Label
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveVariantConfig(int productID, string attr1Label, bool attr1HasColor, string attr2Label)
        {
            try
            {
                var cfg = db.ProductVariantConfigs.FirstOrDefault(c => c.ProductID == productID);
                if (cfg == null)
                {
                    cfg = new MProductVariantConfig { ProductID = productID };
                    db.ProductVariantConfigs.Add(cfg);
                }
                cfg.Attr1Label = attr1Label;
                cfg.Attr1HasColor = attr1HasColor;
                cfg.Attr2Label = string.IsNullOrWhiteSpace(attr2Label) ? null : attr2Label;
                db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        // ===============================================================
        // VARIANT CRUD ACTIONS
        // ===============================================================

        [HttpGet]
        public JsonResult GetVariants(int id)
        {
            var list = db.ProductVariants
                .Where(v => v.ProductID == id)
                .OrderBy(v => v.Attr1Value).ThenBy(v => v.Attr2Value)
                .Select(v => new {
                    v.ID,
                    v.Attr1Value,
                    v.Attr1Color,
                    v.Attr2Value,
                    v.Price,
                    v.ProPrice,
                    v.Image,
                    v.Quantity,
                    v.Status
                }).ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult AddVariant(int productID, string attr1Value, string attr1Color,
                                      string attr2Value, double price, double proPrice, int quantity)
        {
            try
            {
                // Kiểm tra trùng
                bool exists = db.ProductVariants.Any(v =>
                    v.ProductID == productID &&
                    v.Attr1Value == attr1Value &&
                    v.Attr2Value == attr2Value);
                if (exists)
                    return Json(new { success = false, message = "Biến thể này đã tồn tại!" });

                db.ProductVariants.Add(new MProductVariant
                {
                    ProductID = productID,
                    Attr1Value = attr1Value,
                    Attr1Color = string.IsNullOrEmpty(attr1Color) ? null : attr1Color,
                    Attr2Value = string.IsNullOrEmpty(attr2Value) ? null : attr2Value,
                    Price = price,
                    ProPrice = proPrice,
                    Quantity = quantity,
                    Status = 1
                });
                db.SaveChanges();
                SyncProductQuantity(productID);
                return Json(new { success = true });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        public JsonResult UpdateVariant(int id, double price, double proPrice, int quantity)
        {
            try
            {
                var v = db.ProductVariants.Find(id);
                if (v == null) return Json(new { success = false, message = "Không tìm thấy" });
                v.Price = price; v.ProPrice = proPrice; v.Quantity = quantity;
                db.SaveChanges();
                SyncProductQuantity(v.ProductID);
                return Json(new { success = true });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        [HttpPost]
        public JsonResult DeleteVariant(int id)
        {
            try
            {
                var v = db.ProductVariants.Find(id);
                if (v != null)
                {
                    int pid = v.ProductID;
                    db.ProductVariants.Remove(v);
                    db.SaveChanges();
                    SyncProductQuantity(pid);
                }
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Đồng bộ tổng số lượng lên bảng Product
        private void SyncProductQuantity(int productID)
        {
            var product = db.Products.Find(productID);
            if (product == null) return;
            var variants = db.ProductVariants.Where(v => v.ProductID == productID).ToList();
            product.Quantity = variants.Any() ? variants.Sum(v => v.Quantity) : product.Quantity;
            db.SaveChanges();
        }
        [HttpPost]
        public JsonResult UploadVariantImage(int id)
        {
            try
            {
                var variant = db.ProductVariants.Find(id);
                if (variant == null)
                    return Json(new { success = false, message = "Không tìm thấy biến thể" });

                var file = Request.Files["image"];
                if (file == null || file.ContentLength == 0)
                    return Json(new { success = false, message = "Vui lòng chọn file ảnh" });

                // Tạo tên file: variant_{id}_{tên gốc}
                string ext = Path.GetExtension(file.FileName);
                string filename = $"variant-{id}{ext}";
                string savePath = Path.Combine(Server.MapPath("~/Public/images/products/"), filename);
                file.SaveAs(savePath);

                variant.Image = filename;
                db.SaveChanges();

                return Json(new { success = true, image = filename });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

}
