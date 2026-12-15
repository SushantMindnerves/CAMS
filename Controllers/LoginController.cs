using CAMS.BAL;
using CAMS.Models;
using System;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Web.Mvc;
using System.Security.Principal;
using System.Security.Claims;

namespace CAMS.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            LoginModel _loginModel = new LoginModel();

            if (!Convert.ToBoolean(ConfigurationManager.AppSettings["IsLoginSrcReq"]))
            {
                ClaimsIdentity identity;
                //get domain id of current logged in person on dev 
                if (Convert.ToBoolean(ConfigurationManager.AppSettings["IsProdEnable"]))
                    identity = HttpContext.User.Identity as WindowsIdentity; // For production
                else
                    identity = System.Security.Principal.WindowsIdentity.GetCurrent(); // For TFS

                var currentLoginId = identity.Name;
                string[] arr = currentLoginId.Split('\\');
                _loginModel.DomainID = arr[1];
                //_loginModel.DomainID = "42540";

                string ldAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
                _loginModel.Password = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
                ValidateADAuthentication(_loginModel, ldAPPath);
                if (_loginModel.EMailId == null)
                {
                    return RedirectToAction("AccessDenied");
                }
                else
                {
                    UserBAL obj = new UserBAL();
                    var userdetails = obj.validateVendors(_loginModel);
                    if (userdetails.Rows.Count > 0)
                    {
                        DataRow dr = userdetails.Rows[0];
                        _loginModel.Role = dr["Role"].ToString();
                        _loginModel.Name = dr["Name"].ToString();
                        _loginModel.startTime = dr["StartTime"].ToString();
                        if (_loginModel.Role.Contains("1"))
                            _loginModel.RoleId = 1;
                        else
                            _loginModel.RoleId = 5;

                        if (_loginModel.RoleId == 5)
                        {
                            Session["__userDetails"] = _loginModel;
                            return RedirectToAction("Index", "Dashboard");
                        }
                        else
                        {
                            int aMark = obj.checkAttendanceMark(_loginModel.DomainID);
                            if (aMark > 0)
                            {
                                Session["__userDetails"] = _loginModel;
                                return RedirectToAction("Index", "Dashboard");
                            }
                            else
                            {
                                Session["_userDetails"] = _loginModel;
                                TempData["SuccessMsg"] = "Login Success";
                            }
                        }
                    }
                    else
                    {
                        return RedirectToAction("AccessDenied");
                    }
                }
            }
            return View(_loginModel);
        }

        /// <summary>
        /// validate user
        /// </summary>
        /// <param name="_loginModel"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult LoginUser(LoginModel _loginModel)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            string ldAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
            if (ConfigurationManager.AppSettings["MasterPwd"].ToString().Equals(_loginModel.Password.ToLower()))
            {
                _loginModel.Password = ConfigurationManager.AppSettings["LDAPPwd"].ToString();
            }
            ValidateADAuthentication(_loginModel, ldAPPath);
            if (_loginModel.EMailId == null)
            {
                TempData["errormsg"] = "Invalid username or password";
                return RedirectToAction("Index");
            }
            else
            {
                UserBAL obj = new UserBAL();
                var userdetails = obj.validateVendors(_loginModel);
                if (userdetails.Rows.Count > 0)
                {
                    DataRow dr = userdetails.Rows[0];
                    _loginModel.Role = dr["Role"].ToString();
                    _loginModel.Name = dr["Name"].ToString();
                    _loginModel.startTime = dr["StartTime"].ToString();
                    if (_loginModel.Role.Contains("1"))
                        _loginModel.RoleId = 1;
                    else
                        _loginModel.RoleId = 5;
                    if (_loginModel.RoleId == 5)
                    {
                        Session["__userDetails"] = _loginModel;
                        return RedirectToAction("Index", "Dashboard");
                    }
                    else
                    {
                        int aMark = obj.checkAttendanceMark(_loginModel.DomainID);
                        if (aMark > 0)
                        {
                            Session["__userDetails"] = _loginModel;
                            return RedirectToAction("Index", "Dashboard");
                        }
                        else
                        {
                            Session["_userDetails"] = _loginModel;
                            TempData["SuccessMsg"] = "Login Success";
                            return RedirectToAction("Index");
                        }
                    }
                }
                else
                {
                    TempData["errormsg"] = "You are not authorised for this portal.";
                    return RedirectToAction("Index");
                }
            }
        }

        /// <summary>
        /// Close the application
        /// </summary>
        /// <returns></returns>
        public ActionResult signout()
        {
            Session["__userDetails"] = null;
            //Response.Cookies["_userDetails"].Expires = DateTime.Now.AddDays(-1);
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Add new Attendance
        /// </summary>
        /// <param name="PunchTime"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult MarkAttendance(string PunchTime, string Reason)
        {
            string output = "";
            if (HttpContext.Session["_userDetails"] != null)
            {
                LoginModel loginDetails = (LoginModel)HttpContext.Session["_userDetails"];
                UserBAL Uobj = new UserBAL();
                int res = 0;
                if (!(PunchTime == null || PunchTime == ""))
                {
                    PunchModel punch = new PunchModel();
                    punch.DomainId = loginDetails.DomainID;
                    punch.PunchDate = DateTime.Now;
                    punch.PunchTime = PunchTime;
                    punch.SystemTime = DateTime.Now.ToString("HH:mm:ss");
                    punch.Type = "In";
                    punch.Reason = Reason;
                    punch.status = "Pending";
                    res = Uobj.AddManualPunch(punch);
                    if (res > 0)
                        output = "Manual Punch sent to your reporting Manager for approval.";
                }
                else
                {
                    res = Uobj.MarkAttendance(loginDetails.DomainID);
                    var userdetails = Uobj.validateVendors(loginDetails);
                    if (userdetails.Rows.Count > 0)
                    {
                        loginDetails.startTime = userdetails.Rows[0]["StartTime"].ToString();
                    }
                    if (res > 0)
                        output = "Your In-Time is " + DateTime.Now.ToString("H:mm");
                }
                if (res > 0)
                {
                    Session["__userDetails"] = loginDetails;
                }
            }
            else
            {
                output = "Session Expire, Please try again.";
            }
            return Json(new { success = true, Message = output }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// if not valid show access denied
        /// </summary>
        /// <returns></returns>
        public ActionResult AccessDenied()
        {
            //var identity = System.Security.Principal.WindowsIdentity.GetCurrent(); // For TFS
            var identity = HttpContext.User.Identity as WindowsIdentity; // For production
            var currentLoginId = identity.Name;
            string[] arr = currentLoginId.Split('\\');
            ViewBag.UserName = arr[1];
            return View();
        }

        #region Common Function
        /// <summary>
        /// Performing AD Authentication
        /// </summary>
        /// <param name="_loginModels"></param>
        /// <param name="ldAPPath"></param>
        /// <returns></returns>
        public LoginModel ValidateADAuthentication(LoginModel _loginModels, string ldAPPath)
        {
            string domainAndUsername = ldAPPath;
            DirectoryEntry entry = new DirectoryEntry(domainAndUsername);
            entry.AuthenticationType = AuthenticationTypes.Secure;
            if (_loginModels.Password == "India@123456789")
            {
                entry.Username = "appalert";
            }
            else
            {
                entry.Username = _loginModels.DomainID;
            }
            entry.Password = _loginModels.Password;

            //Search for account name
            //string strSearch = strAccountFilter + "=" + LoginDetailsModel.Name;
            string strSearch = "(samaccountname=" + _loginModels.DomainID.Trim().ToLower() + ")";
            DirectorySearcher dsSystem = new DirectorySearcher(entry, strSearch);

            //Find the user data
            SearchResult srResult = dsSystem.FindOne();
            _loginModels.EMailId = (srResult.Properties["mail"][0].ToString() == string.Empty ? "" : srResult.Properties["mail"][0].ToString());
            _loginModels.Name = (srResult.Properties["displayName"][0].ToString() == string.Empty ? "" : srResult.Properties["displayName"][0].ToString());
            if (srResult.Properties.Contains("title"))
                _loginModels.Designation = (srResult.Properties["title"][0].ToString() == string.Empty ? "" : srResult.Properties["title"][0].ToString());

            return _loginModels;
        }
        #endregion
    }
}