using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace AppHub
{
    public class ReSizeButton:Button
    {

        public int Value { set; get; } = 10;
        public ReSizeButton()
        {
            this.Click += (s, e) =>
            {
                this.Parent.Width += this.Value;
                this.Parent.Height += this.Value;
            };
        }
    }
}
