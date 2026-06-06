using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_4
{
    internal class SimplifiedChinese : Language
    {
        public override string make_guess()
        {
            return "猜一个数字";
        }

        public override string too_low()
        {
            return "太低";
        }

        public override string too_high()
        {
            return "太高";
        }

        public override string correct()
        {
            return "正确";
        }
    }
}
