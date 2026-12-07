using System.Globalization;
using System.Text;
using InnovationHub.ServidorNet.Modelos;

namespace InnovationHub.ServidorNet.Servicios;

public static partial class InitiativeSearch
{
    private static readonly CultureInfo Spanish=CultureInfo.GetCultureInfo("es");
    public static string Normalize(string value)
    {
        var runes=value.Normalize(NormalizationForm.FormD).EnumerateRunes()
            .Where(r=>!Contains(Diacritic,r.Value)).ToArray();
        var result=new StringBuilder();
        for(var i=0;i<runes.Length;i++)
        {
            // ECMAScript aplica Final_Sigma al convertir a minúsculas en español.
            if(runes[i].Value==0x03A3&&CasedBefore(runes,i)&&!CasedAfter(runes,i))result.Append('ς');
            else result.Append(Rune.ToLower(runes[i],Spanish).ToString());
        }
        return result.ToString();
    }
    // SQL compara NVARCHAR rellenando espacios finales. Un terminador no blanco
    // conserva la igualdad exacta de las claves y permite una normalización vacía.
    public static string TagKey(string value)=>Normalize(value)+"\u0001";

    public static void Apply(Initiative initiative,IEnumerable<string> orderedTags)
    {
        initiative.TitleNormalized=Normalize(initiative.Title);
        var key=Encoding.UTF8.GetBytes(initiative.TitleNormalized);
        if(initiative.TitleSortKey is null||!initiative.TitleSortKey.AsSpan().SequenceEqual(key))initiative.TitleSortKey=key;
        initiative.PublicSearchText=Normalize(initiative.Title+" "+initiative.Summary);
        initiative.SearchText=Normalize(string.Join(" ",new[]{initiative.Title,initiative.Summary}.Concat(orderedTags)));
    }
    private static bool CasedBefore(Rune[] runes,int index)
    {
        for(var i=index-1;i>=0;i--)if(!Contains(CaseIgnorable,runes[i].Value))return Contains(Cased,runes[i].Value);
        return false;
    }
    private static bool CasedAfter(Rune[] runes,int index)
    {
        for(var i=index+1;i<runes.Length;i++)if(!Contains(CaseIgnorable,runes[i].Value))return Contains(Cased,runes[i].Value);
        return false;
    }
    private static bool Contains(int[] ranges,int value)
    {
        var low=0;var high=ranges.Length/2-1;
        while(low<=high)
        {
            var mid=(low+high)/2;
            if(value<ranges[mid*2])high=mid-1;
            else if(value>ranges[mid*2+1])low=mid+1;
            else return true;
        }
        return false;
    }
}
