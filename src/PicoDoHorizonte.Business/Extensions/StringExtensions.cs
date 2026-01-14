using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace PicoDoHorizonte.Business.Extensions;

/// <summary>
/// Métodos de extensão para manipulação de strings.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Gera um slug SEO-friendly a partir de uma string.
    /// Remove acentos, espaços e caracteres especiais.
    /// Exemplo: "Café Premium Especial" -> "cafe-premium-especial"
    /// </summary>
    /// <param name="text">Texto para gerar o slug.</param>
    /// <returns>Slug normalizado em minúsculas com hífens.</returns>
    public static string GenerateSlug(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        var withoutAccents = stringBuilder.ToString().Normalize(NormalizationForm.FormC);

        var lowerCase = withoutAccents.ToLowerInvariant();

        var alphanumeric = Regex.Replace(lowerCase, @"[^a-z0-9\s-]", "");

        var slug = Regex.Replace(alphanumeric, @"[\s-]+", "-");

        slug = slug.Trim('-');

        return slug;
    }
}
