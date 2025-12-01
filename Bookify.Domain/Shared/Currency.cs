using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Bookify.Domain.Shared
{
    public record Currency
    {
    internal static readonly Currency None=new(" ");
    public static readonly Currency USD = new("USD");
    public static readonly Currency EUR = new("EUR");
    public static readonly Currency EGP = new("EGP");

        private Currency(string code) => Code=code;
        public string Code { get; init; } 

        public static readonly Currency[] AllCurrencies = new[]
        {
            USD,
            EUR,
            EGP
        };
        public static Currency FromCode(string code) { 
        
        return AllCurrencies.FirstOrDefault(c=>c.Code==code)??
                throw new ApplicationException($"Currency with code {code} is not supported.");


        }




    }
}
