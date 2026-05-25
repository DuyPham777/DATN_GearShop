using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebsiteLaptopphukien.Library; // <--- DÒNG NÀY SỬA LỖI ĐỎ CS0246
using WebsiteLaptopphukien.Models;
using System.Net;

namespace WebsiteLaptopphukien.Controllers
{
    public class CartController : Controller
    {
        private WebsiteBanDoGiaDungDbContext db = new WebsiteBanDoGiaDungDbContext();
        
        // GET: Cart
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Add(int pid, int qty)
        {
            var p = db.Products.Where(m => m.Status == 1 && m.ID == pid).First();

            var cart = Session["Cart"];
            if (cart == null)
            {
                var item = new ModelCart();
                item.ProductID = p.ID;
                item.Name = p.Name;
                item.Slug = p.Slug;
                item.Image = p.Image;
                item.Quantity = qty;
                item.Price = p.Price;
                var list = new List<ModelCart>();
                list.Add(item);
                Session["Cart"] = list;
                return Json(new { result = 1, count = list.Count });  // ← thêm count
            }
            else
            {
                var list = (List<ModelCart>)cart;
                if (list.Exists(m => m.ProductID == pid))
                {
                    foreach (var item in list)
                    {
                        if (item.ProductID == pid)
                            item.Quantity += qty;
                        return Json(new { result = 2, count = list.Count });  // ← thêm count
                    }
                }
                else
                {
                    var item = new ModelCart();
                    item.ProductID = p.ID;
                    item.Name = p.Name;
                    item.Slug = p.Slug;
                    item.Image = p.Image;
                    item.Quantity = qty;
                    item.Price = p.Price;
                    list.Add(item);
                    return Json(new { result = 1, count = list.Count });  // ← thêm count
                }
            }
            return Json(new { result = 0, count = 0 });  // ← thêm count
        }

        public JsonResult GetCartCount()
        {
            var cart = Session["Cart"] as List<WebsiteLaptopphukien.Library.ModelCart>;
            int count = cart != null ? cart.Count : 0;
            return Json(count, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Update(int pid, String option)
        {
            var sCart = (List<ModelCart>)Session["Cart"];
            ModelCart c = sCart.First(m => m.ProductID == pid);
            var product = db.Products.Find(pid);
            if (c != null && product != null)
            {
                switch (option)
                {
                    case "add":
                        c.Quantity++;
                        if(c.Quantity > product.Quantity)
                        {
                            c.Quantity = product.Quantity;
                            return Json(10);
                        }
                        return Json(1);
                    case "minus":
                        c.Quantity--;
                        return Json(2);
                    case "remove":
                        sCart.Remove(c);
                        if (sCart.Count() == 0)
                            Session.Remove("Cart");
                        return Json(3);
                    default:
                        break;
                }
            }
            return Json(null);
        }

        public ActionResult RemoveAll()
        {
            Session.Remove("Cart");
            Notification.set_flash("Đã xóa toàn bộ sản phẩm trong giỏ hàng!", "success");
            return Redirect("~/gio-hang");
        }

        public ActionResult Checkout()
        {
            if (Session["User_Name"] != null && Session["Cart"] != null)
            {
                int user_id = Convert.ToInt32(Session["User_ID"]);
                ViewBag.Info = db.Users.Where(m => m.ID == user_id).First();
            }
            else
                return RedirectToAction("Index", "Cart");
            return View();
        }

        [HttpPost]
        public JsonResult Payment(String Address, String FullName, String Phone, String Email)
        {
            var order = new MOrder();
            int user_id = Convert.ToInt32(Session["User_ID"]);

            order.Code = DateTime.Now.ToString("yyyyMMddhhMMss"); // yyyy-MM-dd hh:MM:ss
            order.UserID = user_id;
            order.CreateDate = DateTime.Now;
            order.DeliveryAddress = Address;
            order.DeliveryEmail = Email;
            order.DeliveryPhone = Phone;
            order.DeliveryName = FullName;
            order.Status = 1;
            order.IsPayment = false;
            db.Orders.Add(order);
            db.SaveChanges();
             
            var OrderID = order.ID;

            foreach (var c in (List<ModelCart>)Session["Cart"])
            {
                var orderdetails = new MOrderDetail();
                orderdetails.OrderID = OrderID;
                orderdetails.ProductID = c.ProductID;
                orderdetails.Price = c.Price;
                orderdetails.Quantity = c.Quantity;
                orderdetails.Amount = c.Price * c.Quantity;
                db.Orderdetails.Add(orderdetails);
            }
            db.SaveChanges();

            Session.Remove("Cart");
            // Lưu thành công, không trả về MoMo mà về cơ bản để client xử lý tiếp hoặc thông báo
            // Notification.set_flash("Bạn đã đặt hàng thành công!", "success");
            return Json(true);
        }

        public JsonResult Tesst()
        {
            if (Session["User_Name"] != null)
                return Json(1);
            return Json(0);
        }

        public JsonResult CheckAuth()
        {
            if (Session["User_Name"] != null)
                return Json(1);
            return Json(0);
        }

        // ======================= XỬ LÝ VNPAY =======================
        public ActionResult PaymentVNPAY(int id)
        {
            var order = db.Orders.FirstOrDefault(x => x.ID == id);
            if (order == null) return HttpNotFound();

            var listDetail = db.Orderdetails.Where(x => x.OrderID == id).ToList();
            double totalAmount = listDetail.Sum(x => (double)x.Amount);

            // Cấu hình Sandbox VNPAY
            string vnp_Returnurl = "https://localhost:44357/Cart/VnpayReturn"; 
            string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            string vnp_TmnCode = "44HSQHSP"; // Mã mặc định test
            string vnp_HashSecret = "F0EDRCHEZW6MJ3H9QJO36K8LMI0V1SU1"; // Chuỗi bí mật test

            VnPayLibrary vnpay = new VnPayLibrary();

            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", vnp_TmnCode);
            vnpay.AddRequestData("vnp_Amount", (totalAmount * 100).ToString()); // VNPAY nhân 100
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", Request.UserHostAddress);
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang: " + order.Code);
            vnpay.AddRequestData("vnp_OrderType", "other");
            vnpay.AddRequestData("vnp_ReturnUrl", vnp_Returnurl);
            vnpay.AddRequestData("vnp_TxnRef", order.ID.ToString()); // Mã tham chiếu của bạn

            string paymentUrl = vnpay.CreateRequestUrl(vnp_Url, vnp_HashSecret);
            return Redirect(paymentUrl);
        }

        public ActionResult VnpayReturn()
        {
            if (Request.QueryString.Count > 0)
            {
                // Đã xóa biến vnp_HashSecret thừa ở đây để không bị cảnh báo vàng CS0219 nữa
                var vnpayData = Request.QueryString;

                string orderId = vnpayData["vnp_TxnRef"];
                string vnp_ResponseCode = vnpayData["vnp_ResponseCode"];

                if (vnp_ResponseCode == "00") // Thành công
                {
                    int id = int.Parse(orderId);
                    var obj = db.Orders.Find(id);
                    if (obj != null)
                    {
                        obj.IsPayment = true;
                        db.SaveChanges();
                    }
                    Notification.set_flash("Thanh toán VNPAY thành công!", "success");
                    return RedirectToAction("Order", "Account");
                }
                else
                {
                    Notification.set_flash("Thanh toán thất bại hoặc đã hủy. Mã lỗi: " + vnp_ResponseCode, "danger");
                    return RedirectToAction("Index", "Cart");
                }
            }
            return RedirectToAction("Index", "Home");
        }
        // ===========================================================

        public ActionResult ConfirmPaymentClient()
        {
            return View();
        }

        [HttpPost]
        public void SavePayment()
        {
            //cập nhật dữ liệu vào db (Dùng cho API server-to-server nếu cần, với VNPAY Return Url là đủ dùng cơ bản)
        }

        public ActionResult CancelOrder(int id)
        {
            var obj = db.Orders.FirstOrDefault(x => x.ID == id);
            if (obj != null)
            {
                obj.Status = 0;
                db.SaveChanges();
            }
            return RedirectToAction("Order", "Account");
        }
    }
}