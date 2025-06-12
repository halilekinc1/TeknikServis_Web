using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TeknikServis_Web1.Entity;

namespace TeknikServis_Web1
{
    public partial class Default : System.Web.UI.Page
    {
         TeknikServisveÜrünTakipEntities db = new TeknikServisveÜrünTakipEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            Repeater1.DataSource = db.TblHakkımızda.ToList();
            Repeater1.DataBind();

            Repeater2.DataSource = db.TblUrun.ToList();
            Repeater2.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Tblİletisim T = new Tblİletisim();
            T.ADSOYAD = TextBox1.Text;
            T.MAIL = TextBox2.Text;
            T.KONU = TextBox3.Text;
            T.MESAJ = TextBox4.Text;
            db.Tblİletisim.Add(T);
            db.SaveChanges();
        }
    }
}