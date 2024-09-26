using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ZusiMeterGaugesLib.Extensions
{
    public static class ObjectEx
    {
        //---------------------------------------------------------------------
        public static T GetPropertyValue<T>(this object obj, string propertyName)
        {
            PropertyInfo pi = obj.GetType().GetProperty(propertyName);
            return pi is not null ? (T)pi.GetValue(obj) : default;
        }

        //---------------------------------------------------------------------
        public static void SetPropertyValueIf(this object obj, string propertyName, object value, bool condition)
        {
            if (condition)
            {
                PropertyInfo pi = obj.GetType().GetProperty(propertyName);
                if (pi is not null)
                {
                    pi.SetValue(obj, value);
                }
            }
        }
    }
}
