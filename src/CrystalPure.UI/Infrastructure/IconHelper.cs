using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace CrystalPure.UI.Infrastructure;

/// <summary>
/// DevExpress Ribbon ve AccordionControl için DPI bağımsız, modern vektörel (SVG) simge deposu.
/// </summary>
public static class IconHelper
{
    private static readonly Dictionary<string, SvgImage> _cache = new(StringComparer.OrdinalIgnoreCase);

    public static SvgImage? Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        if (_cache.TryGetValue(key, out var cached))
            return cached;

        if (!SvgMap.TryGetValue(key, out var inner))
            return null;

        var fullSvg =
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 32 32\" width=\"32\" height=\"32\">{inner}</svg>";
        using var ms = new MemoryStream(Encoding.UTF8.GetBytes(fullSvg));
        var img = SvgImage.FromStream(ms);
        _cache[key] = img;
        return img;
    }

    private static readonly Dictionary<string, string> SvgMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // 1. Yönetici Özeti (Dashboard)
        ["dashboard"] = """
            <rect x="3" y="4" width="26" height="24" rx="4" fill="#E0F2FE" stroke="#0284C7" stroke-width="1.8"/>
            <rect x="7" y="16" width="4" height="8" rx="1.2" fill="#0EA5E9"/>
            <rect x="14" y="12" width="4" height="12" rx="1.2" fill="#0284C7"/>
            <rect x="21" y="8" width="4" height="16" rx="1.2" fill="#0369A1"/>
            <path d="M7 12 L14 9 L21 7" fill="none" stroke="#F59E0B" stroke-width="1.8" stroke-linecap="round"/>
            """,

        // 2. Müşteriler
        ["musteriler"] = """
            <circle cx="12.5" cy="11" r="4.5" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.8"/>
            <path d="M4.5 26 C4.5 20.8 8 18 12.5 18 C17 18 20.5 20.8 20.5 26 Z" fill="#BFDBFE" stroke="#2563EB" stroke-width="1.8" stroke-linejoin="round"/>
            <circle cx="22.5" cy="12.5" r="3.2" fill="#E0F2FE" stroke="#0284C7" stroke-width="1.6"/>
            <path d="M19.5 26 C20 22 21.8 20 24.5 20 C26.8 20 28.5 21.8 28.5 26 Z" fill="#BAE6FD" stroke="#0284C7" stroke-width="1.6" stroke-linejoin="round"/>
            """,

        // 3. Cihaz & Bakım (Su Damlası + Bakım Dişlisi)
        ["cihazlar"] = """
            <path d="M14 4 C14 4 6 13.2 6 18.8 C6 23.4 9.6 27 14 27 C18.4 27 22 23.4 22 18.8 C22 13.2 14 4 14 4 Z" fill="#CFFAFE" stroke="#0891B2" stroke-width="1.9" stroke-linejoin="round"/>
            <path d="M10.5 19.5 C10.5 21.5 12 23 14 23" fill="none" stroke="#0E7490" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="23.5" cy="22.5" r="5" fill="#FEF3C7" stroke="#D97706" stroke-width="1.8"/>
            <circle cx="23.5" cy="22.5" r="1.8" fill="#D97706"/>
            """,

        // 4. Servis İş Emirleri (Pano + Kontrol Listesi)
        ["servisler"] = """
            <rect x="6" y="5" width="20" height="24" rx="3" fill="#FEF3C7" stroke="#D97706" stroke-width="1.8"/>
            <rect x="11" y="2.5" width="10" height="5" rx="1.8" fill="#F59E0B" stroke="#B45309" stroke-width="1.4"/>
            <path d="M10 13.5 L12 15.5 L15.5 11.5" fill="none" stroke="#16A34A" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"/>
            <line x1="17.5" y1="13.5" x2="22.5" y2="13.5" stroke="#92400E" stroke-width="1.8" stroke-linecap="round"/>
            <path d="M10 20.5 L12 22.5 L15.5 18.5" fill="none" stroke="#16A34A" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"/>
            <line x1="17.5" y1="20.5" x2="22.5" y2="20.5" stroke="#92400E" stroke-width="1.8" stroke-linecap="round"/>
            """,

        // 5. + Yeni Müşteri
        ["yeni_musteri"] = """
            <circle cx="13" cy="11" r="4.8" fill="#DBEAFE" stroke="#2563EB" stroke-width="1.8"/>
            <path d="M4.5 26.5 C4.5 21 8.2 18 13 18 C15.2 18 17.2 18.8 18.6 20.2" fill="#BFDBFE" stroke="#2563EB" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="23.5" cy="22.5" r="6" fill="#16A34A"/>
            <line x1="23.5" y1="19.3" x2="23.5" y2="25.7" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            <line x1="20.3" y1="22.5" x2="26.7" y2="22.5" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            """,

        // 6. + Yeni Kurulum (Arıtma Cihazı + Artı)
        ["yeni_kurulum"] = """
            <rect x="5" y="5" width="16" height="22" rx="3" fill="#CFFAFE" stroke="#0891B2" stroke-width="1.8"/>
            <path d="M13 10 C13 10 9.5 14.5 9.5 17.2 C9.5 19.2 11.1 20.8 13 20.8 C14.9 20.8 16.5 19.2 16.5 17.2 C16.5 14.5 13 10 13 10 Z" fill="#0EA5E9"/>
            <circle cx="23.5" cy="22.5" r="6" fill="#16A34A"/>
            <line x1="23.5" y1="19.3" x2="23.5" y2="25.7" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            <line x1="20.3" y1="22.5" x2="26.7" y2="22.5" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            """,

        // 7. + Yeni Servis (İngiliz Anahtarı + Artı)
        ["yeni_servis"] = """
            <path d="M20.5 5.5 C17.8 4.6 14.8 5.8 13.7 8.4 C13.2 9.6 13.3 11 13.8 12.1 L6.2 19.7 C5.1 20.8 5.1 22.6 6.2 23.7 C7.3 24.8 9.1 24.8 10.2 23.7 L17.8 16.1 C18.9 16.6 20.3 16.7 21.5 16.2 C24.1 15.1 25.3 12.1 24.4 9.4 L21.4 12.4 L18.6 9.6 Z" fill="#FDE68A" stroke="#D97706" stroke-width="1.7" stroke-linejoin="round"/>
            <circle cx="23.5" cy="22.5" r="6" fill="#16A34A"/>
            <line x1="23.5" y1="19.3" x2="23.5" y2="25.7" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            <line x1="20.3" y1="22.5" x2="26.7" y2="22.5" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            """,

        // 8. Yenile (F5)
        ["yenile"] = """
            <path d="M25.5 14 A9.5 9.5 0 1 0 24.2 21" fill="none" stroke="#0284C7" stroke-width="2.4" stroke-linecap="round"/>
            <polygon points="27,7 27,15 19,14" fill="#0284C7"/>
            <circle cx="16" cy="16" r="2.2" fill="#38BDF8"/>
            """,

        // 9. Filtre & Parça Stoku
        ["stok"] = """
            <polygon points="16,4 27,9.5 16,15 5,9.5" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.8" stroke-linejoin="round"/>
            <polygon points="5,9.5 16,15 16,27 5,21.5" fill="#DDD6FE" stroke="#7C3AED" stroke-width="1.8" stroke-linejoin="round"/>
            <polygon points="27,9.5 16,15 16,27 27,21.5" fill="#C4B5FD" stroke="#7C3AED" stroke-width="1.8" stroke-linejoin="round"/>
            """,

        // 10. Teknisyenler
        ["teknisyenler"] = """
            <path d="M9 12 C9 7.8 12.1 5 16 5 C19.9 5 23 7.8 23 12 Z" fill="#F59E0B" stroke="#B45309" stroke-width="1.6"/>
            <rect x="7.5" y="11" width="17" height="2.4" rx="1.2" fill="#D97706"/>
            <circle cx="16" cy="15.5" r="3.4" fill="#FEF3C7" stroke="#0F766E" stroke-width="1.6"/>
            <path d="M7.5 27 C7.5 22 11.2 19.5 16 19.5 C20.8 19.5 24.5 22 24.5 27 Z" fill="#CCFBF1" stroke="#0F766E" stroke-width="1.8" stroke-linejoin="round"/>
            """,

        // 11. + Yeni Parça Kartı
        ["yeni_parca"] = """
            <polygon points="13.5,4.5 23,9 13.5,13.5 4,9" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1.7" stroke-linejoin="round"/>
            <polygon points="4,9 13.5,13.5 13.5,24.5 4,20" fill="#DDD6FE" stroke="#7C3AED" stroke-width="1.7" stroke-linejoin="round"/>
            <polygon points="23,9 13.5,13.5 13.5,24.5 23,20" fill="#C4B5FD" stroke="#7C3AED" stroke-width="1.7" stroke-linejoin="round"/>
            <circle cx="23.5" cy="22.5" r="6" fill="#16A34A"/>
            <line x1="23.5" y1="19.3" x2="23.5" y2="25.7" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            <line x1="20.3" y1="22.5" x2="26.7" y2="22.5" stroke="#FFFFFF" stroke-width="2.1" stroke-linecap="round"/>
            """,

        // 12. ML.NET Bakım Riski
        ["ml_risk"] = """
            <path d="M16 4 L26 8 L26 15.5 C26 21.8 21.8 26.2 16 28.5 C10.2 26.2 6 21.8 6 15.5 L6 8 Z" fill="#FFE4E6" stroke="#E11D48" stroke-width="1.8" stroke-linejoin="round"/>
            <polyline points="9.5,17 13,17 15,12.5 17.5,20.5 19.5,16 22.5,16" fill="none" stroke="#BE123C" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
            """,

        // 13. CrystalAI Sohbet Asistanı
        ["ai_asistan"] = """
            <rect x="4" y="6" width="24" height="17" rx="5" fill="#E0E7FF" stroke="#4F46E5" stroke-width="1.8"/>
            <polygon points="10,23 15,23 10,28" fill="#E0E7FF" stroke="#4F46E5" stroke-width="1.6" stroke-linejoin="round"/>
            <path d="M16 9.5 L17.4 13.2 L21 14.5 L17.4 15.8 L16 19.5 L14.6 15.8 L11 14.5 L14.6 13.2 Z" fill="#6366F1"/>
            <circle cx="22.5" cy="10.5" r="1.4" fill="#06B6D4"/>
            """,

        // 14. AI Sağlayıcı Ayarları
        ["ai_ayarlar"] = """
            <circle cx="16" cy="16" r="11" fill="#F1F5F9" stroke="#475569" stroke-width="1.8"/>
            <line x1="10" y1="11.5" x2="22" y2="11.5" stroke="#475569" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="13.5" cy="11.5" r="2.2" fill="#0EA5E9"/>
            <line x1="10" y1="16" x2="22" y2="16" stroke="#475569" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="19" cy="16" r="2.2" fill="#6366F1"/>
            <line x1="10" y1="20.5" x2="22" y2="20.5" stroke="#475569" stroke-width="1.8" stroke-linecap="round"/>
            <circle cx="14.5" cy="20.5" r="2.2" fill="#10B981"/>
            """,

        // 15. Temalar
        ["tema_acik"] = """
            <circle cx="16" cy="16" r="11.5" fill="#F8FAFC" stroke="#0284C7" stroke-width="1.8"/>
            <circle cx="12" cy="13" r="2.3" fill="#0EA5E9"/>
            <circle cx="19.5" cy="12" r="2.3" fill="#22C55E"/>
            <circle cx="20.5" cy="19" r="2.3" fill="#F59E0B"/>
            <circle cx="12.5" cy="20.5" r="2.3" fill="#8B5CF6"/>
            """,

        ["tema_koyu"] = """
            <circle cx="16" cy="16" r="11.5" fill="#1E293B" stroke="#38BDF8" stroke-width="1.8"/>
            <path d="M18.5 9.5 A6.5 6.5 0 1 0 22.5 19.5 A5.2 5.2 0 1 1 18.5 9.5 Z" fill="#FACC15"/>
            """,

        ["tema_renkli"] = """
            <rect x="4" y="5" width="24" height="22" rx="4" fill="#EFF6FF" stroke="#2563EB" stroke-width="1.8"/>
            <rect x="4" y="5" width="24" height="6.5" rx="3" fill="#2563EB"/>
            <rect x="7.5" y="14.5" width="7" height="9" rx="1.5" fill="#38BDF8"/>
            <rect x="17" y="14.5" width="7.5" height="4" rx="1.2" fill="#F59E0B"/>
            <rect x="17" y="20" width="7.5" height="3.5" rx="1.2" fill="#10B981"/>
            """,

        // 16. Hakkında
        ["hakkinda"] = """
            <circle cx="16" cy="16" r="11.5" fill="#E0F2FE" stroke="#0284C7" stroke-width="1.9"/>
            <circle cx="16" cy="10.8" r="1.7" fill="#0369A1"/>
            <line x1="16" y1="15" x2="16" y2="22.5" stroke="#0369A1" stroke-width="2.6" stroke-linecap="round"/>
            """
    };
}
