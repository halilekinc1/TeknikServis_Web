using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TeknikServis_Web1.Entity;

namespace TeknikServis_Web1
{
    public partial class NestedMasterPage1 : System.Web.UI.MasterPage
    {
        TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();
        protected void Page_Load(object sender, EventArgs e)
        {
            //var degerler = db.TBLURUNTAKIP.ToList();
            //Repeater1.DataSource = degerler;
          //  Repeater1.DataBind();
         
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            var degerler = db.Tbluruntakıp.Where(x => x.SERİNO == TextBox1.Text);
            Repeater1.DataSource = degerler.ToList();
            Repeater1.DataBind();
        }
    }
}