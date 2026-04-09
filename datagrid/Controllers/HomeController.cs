using datagrid.Models;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Web.Mvc;


namespace datagrid.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View(SampleData.Orders);
        }

    }
}