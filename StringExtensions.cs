using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBanc.Extensions
{
    public static class StringExtensions
    {
        public static string ReplaceFirst(this string texte, string recherche, string remplacement)
        {
            int position = texte.IndexOf(recherche);
            if (position < 0) return texte;

            return texte.Substring(0, position) + remplacement + texte.Substring(position + recherche.Length);
        }
    }
}

