using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Newtonsoft.Json;
using System;

namespace ATOSIS.Extensions
{
    public static class TempDataExtensions
    {
        public static void SetObject(this ITempDataDictionary tempData, string key, object value)
        {
            tempData[key] = JsonConvert.SerializeObject(value);
        }

        public static T GetObject<T>(this ITempDataDictionary tempData, string key)
        {
            if (tempData.TryGetValue(key, out object o))
            {
                return o == null ? default(T) : JsonConvert.DeserializeObject<T>((string)o);
            }
            return default(T);
        }
    }
}