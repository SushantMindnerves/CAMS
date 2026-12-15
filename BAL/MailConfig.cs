using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace CAMS.BAL
{
    public static class MailConfig
    {
        public static void sendMail(string subject,string body,string mailTO,string mailCC)
        {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), "App Alert");
                if (!String.IsNullOrEmpty(mailTO) && mailTO.Contains(","))
                {
                    string[] mailTo = mailTO.Split(',');
                    for (int i = 0; i < mailTo.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailTo[i]))
                            msg.To.Add(Convert.ToString(mailTo[i]));
                    }
                }
                else if (!String.IsNullOrEmpty(mailTO))
                {
                    msg.To.Add(Convert.ToString(mailTO));
                }

                //string mailCC = Convert.ToString(ConfigurationManager.AppSettings["EmailCC"]);
                if (!String.IsNullOrEmpty(mailCC) && mailCC.Contains(","))
                {
                    string[] mailCc = mailCC.Split(',');
                    for (int i = 0; i < mailCc.Length; i++)
                    {
                        if (!String.IsNullOrEmpty(mailCc[i]))
                            msg.CC.Add(Convert.ToString(mailCc[i]));
                    }
                }
                else if (!String.IsNullOrEmpty(mailCC))
                {
                    msg.CC.Add(Convert.ToString(mailCC));
                }
                if (Convert.ToBoolean(Convert.ToInt32(ConfigurationManager.AppSettings["IsUatEnable"].ToString())))
                {
                    msg.To.Clear();
                    msg.CC.Clear();
                    msg.To.Add(ConfigurationManager.AppSettings["toMailId"].ToString());
                    msg.CC.Add(ConfigurationManager.AppSettings["toMailId"].ToString());
                }
                msg.Subject = subject;
                msg.Body = body;
                msg.IsBodyHtml = true;
                SmtpClient client = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                client.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                client.Send(msg);
                client.Dispose();
        }

        public static string LeaveRequesteBody(string RManager, string consultant)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/template/LeaveRequest.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{RManager}", RManager);
            body = body.Replace("{consultant}", consultant);
            return body;
        }

        public static string LeaveChangeStatusBody(string consultant, string status)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/template/LeaveStatus.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{consultant}", consultant);
            body = body.Replace("{status}", status);
            return body;
        }

        public static string SelfApprovedLeaveBody(string manager,string consultant, string leavecode, DateTime leavedate)
        {
            if (leavecode == "PS")
                leavecode = "Personal Short Leave";
            if (leavecode == "TLC")
                leavecode = "Three Late Coming";
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/template/selfApproved.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{RManager}", manager);
            body = body.Replace("{consultant}", consultant);
            body = body.Replace("{LeaveCode}", leavecode);
            body = body.Replace("{leaveDate}", leavedate.ToString("dd-MMM-yyyy"));
            return body;
        }

        public static string VerifiedTimesheet(string RManager, string SManager, string month, string CompName)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/template/TimesheetApprove.html")))
            {
                body = reader.ReadToEnd();
            }
            body = body.Replace("{RManager}", RManager);
            body = body.Replace("{SManager}", SManager);
            body = body.Replace("{month}", month);
            body = body.Replace("{CompName}", CompName);
            return body;
        }
    }
}