using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FIM.APIServiceBAL
{
    public class CommonBAL
    {
        public static string GetColumValue(object ColumValue)
        {
            string sColumValue = string.Empty;
            if (ColumValue == DBNull.Value)
                sColumValue = string.Empty;
            else
                sColumValue = Convert.ToString(ColumValue);
            return sColumValue;
        }

    }
}