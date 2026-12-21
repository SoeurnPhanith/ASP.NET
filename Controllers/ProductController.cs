
using Newtonsoft.Json;
using Product_Management_ADO.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Product_Management_ADO.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult GetAllProduct()
        {
            DataTable dt = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // IN Parameter
                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "GET_PRODUCT";

                    // OUT Parameter
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value = DBNull.Value;

                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;

                    conn.Open();

                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }

                    string status = Convert.ToString(cmd.Parameters["P_STATUS"].Value);
                    string message = Convert.ToString(cmd.Parameters["P_MESSAGE"].Value);

                    if (status != "1")
                    {
                        ViewBag.ErrorMessage = message;
                    }
                }
            }

            return View(dt);
        }

        public ActionResult GetProductById(int id)
        {
            DataTable dt = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using(OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "GET_ONE_PRODUCT";
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = id;

                    // OUT Parameter
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;

                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                    string status = Convert.ToString(cmd.Parameters["P_STATUS"].Value);
                    string message = Convert.ToString(cmd.Parameters["P_MESSAGE"].Value);

                    if (status != "1")
                    {
                        ViewBag.ErrorMessage = message;
                    }
                }

                //return with json for web browser can allow Js or Ajax fetch data from Json to View
                string json = JsonConvert.SerializeObject(dt);

                return Content(json, "application/json");
            }
        }
    
        //return add new product form
        public ActionResult Create()
        {
            return View(new Products());
        }

        //post data into DB
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Products product)
        {
            //check model Validation on all column
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            //insert product after valid to procedure
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "INSERT_PRODUCT";

                    //send product data to procedure
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = product.ProductName;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = product.Category;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = product.Price;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = product.Quantity;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value =
                        (object)product.Description ?? DBNull.Value;

                    //add output parameters
                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;

                    conn.Open();

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (OracleException ex)
                    {
                        ViewBag.ErrorMessage = ex.Message;
                    }

                    // Read output parameters
                    string status = Convert.ToString(cmd.Parameters["P_STATUS"].Value);
                    string message = Convert.ToString(cmd.Parameters["P_MESSAGE"].Value);

                    // Check result
                    if (status != "1")
                    {
                        ViewBag.ErrorMessage = message;
                    }

                    TempData["SuccessMessage"] = message;
                }
            }

            // Redirect to Product List
            return RedirectToAction("GetAllProduct");
        }


        // Get : Edit product
        public ActionResult Edit(int id)
        {
            DataTable dt = new DataTable();
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "GET_ONE_PRODUCT";
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = id;
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value = DBNull.Value;

                    //out param
                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 10).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;

                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt); 
                    }
                }

                //check exit data or not
                if (dt.Rows.Count == 0)
                {
                    return HttpNotFound(); 
                }

                Products p = new Products();

                p.ProductId = Convert.ToInt32(dt.Rows[0]["PRODUCT_ID"]);
                p.ProductName = Convert.ToString(dt.Rows[0]["PRODUCT_NAME"]);
                p.Category = Convert.ToString(dt.Rows[0]["CATEGORY"]);
                p.Price = Convert.ToDecimal(dt.Rows[0]["PRICE"]);
                p.Quantity = Convert.ToInt32(dt.Rows[0]["QUANTITY"]);
                p.Description = Convert.ToString(dt.Rows[0]["DESCRIPTION"]);

                return View(p);
            }
        } 


        // Post : Update product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Products p)
        {
            //check model validate 
            if (!ModelState.IsValid)
            {
                return View(p);
            }

            //update data after valid
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    //Send to procedure
                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "UPDATE_PRODUCT";
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = p.ProductId;
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = p.ProductName;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = p.Category;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = p.Price;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = p.Quantity;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value = (object)p.Description ?? DBNull.Value;

                    //add output parameters
                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction = ParameterDirection.Output;

                    conn.Open();

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (OracleException ex)
                    {
                        ViewBag.ErrorMessage = ex.Message;
                    }
                }
                return RedirectToAction("GetAllProduct");
            }
        }


        [HttpPost]
        public ActionResult DeleteProduct(int id)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                using (OracleCommand cmd = new OracleCommand("PROC_PRODUCTION_SPHN_TESTING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // IN Parameter
                    cmd.Parameters.Add("P_CMD", OracleType.VarChar).Value = "DELETE";
                    cmd.Parameters.Add("P_PRODUCT_ID", OracleType.Number).Value = id;
                    cmd.Parameters.Add("P_PRODUCT_NAME", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_CATEGORY", OracleType.VarChar).Value = DBNull.Value;
                    cmd.Parameters.Add("P_PRICE", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_QUANTITY", OracleType.Number).Value = DBNull.Value;
                    cmd.Parameters.Add("P_DESCRIPTION", OracleType.VarChar).Value = DBNull.Value;

                    // OUT Parameter
                    cmd.Parameters.Add("P_RESULT", OracleType.Cursor).Direction =
                        ParameterDirection.Output;

                    cmd.Parameters.Add("P_STATUS", OracleType.VarChar, 10).Direction =
                        ParameterDirection.Output;

                    cmd.Parameters.Add("P_MESSAGE", OracleType.VarChar, 4000).Direction =
                        ParameterDirection.Output;

                    conn.Open();

                    cmd.ExecuteNonQuery();

                    string status =
                        Convert.ToString(cmd.Parameters["P_STATUS"].Value);

                    string message =Convert.ToString(cmd.Parameters["P_MESSAGE"].Value);

                    return Json(new
                    {
                        status = status,
                        message = message
                    });
                }
            }
        }


    }
}
