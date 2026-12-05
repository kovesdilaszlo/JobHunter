using System.Globalization;

namespace JobHunter.Presentation.Localization;

public static class UiText
{
    public static bool IsHungarian =>
        CultureInfo.CurrentUICulture
            .TwoLetterISOLanguageName == "hu";

    public static string LanguageCode =>
        IsHungarian ? "hu" : "en";

    public static string T(
        string english,
        string hungarian)
    {
        return IsHungarian ? hungarian : english;
    }

    public static string Translate(string text)
    {
        if (!IsHungarian)
            return text;

        return Hungarian.TryGetValue(text, out var value)
            ? value
            : text;
    }

    private static readonly Dictionary<string, string>
        Hungarian = new(StringComparer.Ordinal)
        {
            // Navigation

            ["Dashboard"] = "Áttekintés",
            ["Job Postings"] = "Álláshirdetések",
            ["Applications"] = "Jelentkezések",
            ["Search Profiles"] = "Keresési profilok",
            ["Search History"] = "Keresési előzmények",
            ["Job Details"] = "Álláshirdetés adatlapja",
            ["Manual Job Entry"] = "Manuális álláshirdetés-felvétel",
            ["Application Tracking"] = "Jelentkezéskövetés",

            // Common actions

            ["Save"] = "Mentés",
            ["Saved"] = "Mentett",
            ["Not saved"] = "Nem mentett",
            ["Unsave"] = "Mentés visszavonása",
            ["Edit"] = "Szerkesztés",
            ["Delete"] = "Törlés",
            ["Cancel"] = "Mégse",
            ["Close"] = "Bezárás",
            ["Back"] = "Vissza",
            ["Refresh"] = "Frissítés",
            ["Reset"] = "Alaphelyzet",
            ["Reset Filters"] = "Szűrők törlése",
            ["Details"] = "Részletek",
            ["Manage"] = "Kezelés",
            ["Actions"] = "Műveletek",
            ["Create"] = "Létrehozás",
            ["Update"] = "Frissítés",
            ["Add Job"] = "Álláshirdetés hozzáadása",
            ["+ Add Job"] = "+ Új álláshirdetés",
            ["Manage Application"] = "Jelentkezés kezelése",
            ["Manage Applications"] = "Jelentkezések kezelése",
            ["Save Changes"] = "Módosítások mentése",

            // Job properties

            ["Position"] = "Pozíció",
            ["Title"] = "Pozíció megnevezése",
            ["Company"] = "Vállalat",
            ["Location"] = "Helyszín",
            ["Description"] = "Leírás",
            ["Work Arrangement"] = "Munkavégzés módja",
            ["Arrangement"] = "Munkavégzés",
            ["Source"] = "Forrás",
            ["Sources"] = "Források",
            ["Source URL"] = "Forrás URL",
            ["Unknown"] = "Ismeretlen",
            ["Unknown company"] = "Ismeretlen vállalat",
            ["Unknown location"] = "Ismeretlen helyszín",
            ["OnSite"] = "Helyszíni",
            ["On-site"] = "Helyszíni",
            ["Hybrid"] = "Hibrid",
            ["Remote"] = "Távoli",
            ["Manual"] = "Manuális",

            // Interaction states

            ["Viewed"] = "Megtekintett",
            ["Unread"] = "Olvasatlan",
            ["Never viewed"] = "Még nem megtekintett",
            ["Viewing Status"] = "Megtekintési állapot",
            ["Saved Status"] = "Mentési állapot",
            ["Ignored"] = "Mellőzött",
            ["Archived"] = "Archivált",
            ["Ignore"] = "Mellőzés",
            ["Unignore"] = "Mellőzés visszavonása",
            ["Archive"] = "Archiválás",
            ["Restore"] = "Visszaállítás",
            ["Mark unread"] = "Olvasatlannak jelölés",
            ["Mark viewed"] = "Megtekintettnek jelölés",
            ["Include ignored"] = "Mellőzöttek megjelenítése",
            ["Include archived"] = "Archiváltak megjelenítése",

            // Application stages

            ["Application Stage"] = "Jelentkezési állapot",
            ["Stage"] = "Állapot",
            ["Not applied"] = "Nincs jelentkezés",
            ["NotApplied"] = "Nincs jelentkezés",
            ["Applied"] = "Jelentkezve",
            ["Response received"] = "Válasz érkezett",
            ["ResponseReceived"] = "Válasz érkezett",
            ["Response"] = "Válasz",
            ["Screening"] = "Előszűrés",
            ["Interview scheduled"] = "Interjú egyeztetve",
            ["InterviewScheduled"] = "Interjú egyeztetve",
            ["Interview completed"] = "Interjú teljesítve",
            ["InterviewCompleted"] = "Interjú teljesítve",
            ["Technical assessment"] = "Szakmai feladat",
            ["TechnicalAssessment"] = "Szakmai feladat",
            ["Rejected before interview"] = "Elutasítva interjú előtt",
            ["RejectedBeforeInterview"] = "Elutasítva interjú előtt",
            ["Rejected after interview"] = "Elutasítva interjú után",
            ["RejectedAfterInterview"] = "Elutasítva interjú után",
            ["RejectedUnknown"] = "Elutasítva",
            ["InterviewUnknown"] = "Interjú",
            ["Offer received"] = "Ajánlat érkezett",
            ["OfferReceived"] = "Ajánlat érkezett",
            ["Offer accepted"] = "Ajánlat elfogadva",
            ["OfferAccepted"] = "Ajánlat elfogadva",
            ["Offer declined"] = "Ajánlat visszautasítva",
            ["OfferDeclined"] = "Ajánlat visszautasítva",
            ["Withdrawn"] = "Visszavont",
            ["No response"] = "Nincs válasz",
            ["NoResponse"] = "Nincs válasz",
            ["Rejected"] = "Elutasítva",
            ["Interview"] = "Interjú",
            ["Offer"] = "Ajánlat",
            ["Closed"] = "Lezárt",

            // Filters

            ["Filters"] = "Szűrők",
            ["Global Search"] = "Általános keresés",
            ["Advanced Filters"] = "Speciális szűrők",
            ["Hide Advanced"] = "Speciális szűrők elrejtése",
            ["Date Filters"] = "Dátumszűrők",
            ["All"] = "Összes",
            ["All stages"] = "Összes állapot",
            ["All sources"] = "Összes forrás",
            ["All arrangements"] = "Összes munkavégzési mód",
            ["Unknown company only"] = "Csak ismeretlen vállalat",
            ["Unknown location only"] = "Csak ismeretlen helyszín",
            ["Never viewed only"] = "Csak még nem megtekintett",
            ["Unknown applied date"] = "Ismeretlen jelentkezési dátum",
            ["Unknown interview date"] = "Ismeretlen interjúidőpont",
            ["No next action"] = "Nincs következő teendő",
            ["Job Results"] = "Találatok",
            ["Auto-fit Columns"] = "Automatikus oszlopszélesség",
            ["Table"] = "Táblázat",
            ["Kanban"] = "Kanban",

            // Dates

            ["Discovered"] = "Felfedezve",
            ["Discovered From"] = "Felfedezés kezdődátuma",
            ["Discovered To"] = "Felfedezés záródátuma",
            ["Last Viewed"] = "Utoljára megtekintve",
            ["Last Viewed From"] = "Megtekintés kezdődátuma",
            ["Last Viewed To"] = "Megtekintés záródátuma",
            ["Applied From"] = "Jelentkezés kezdődátuma",
            ["Applied To"] = "Jelentkezés záródátuma",
            ["Interview From"] = "Interjú kezdődátuma",
            ["Interview To"] = "Interjú záródátuma",
            ["Interview Date"] = "Interjú időpontja",
            ["Updated"] = "Frissítve",
            ["Created"] = "Létrehozva",
            ["Reset At"] = "Visszaállítás időpontja",

            // Application details

            ["Next Action"] = "Következő teendő",
            ["Notes"] = "Jegyzetek",
            ["Contact Name"] = "Kapcsolattartó neve",
            ["Contact Email"] = "Kapcsolattartó e-mail-címe",
            ["Application History"] = "Jelentkezési előzmények",
            ["Change Stage"] = "Állapot módosítása",
            ["Event Date"] = "Esemény dátuma",
            ["Start Tracking"] = "Követés indítása",

            // Dashboard

            ["Job Overview"] = "Álláshirdetések áttekintése",
            ["Application Overview"] = "Jelentkezések áttekintése",
            ["Total Jobs"] = "Összes állás",
            ["Active Jobs"] = "Aktív állások",
            ["Tracked"] = "Követett",
            ["Active"] = "Aktív",
            ["Submitted"] = "Beadott jelentkezések",
            ["In Progress"] = "Folyamatban",
            ["Interview Stage"] = "Interjús szakasz",
            ["Interviews"] = "Interjúk",
            ["Offers"] = "Ajánlatok",
            ["Pending Offers"] = "Függő ajánlatok",
            ["Accepted Offers"] = "Elfogadott ajánlatok",
            ["Declined Offers"] = "Visszautasított ajánlatok",
            ["No Response"] = "Nincs válasz",
            ["Application Distribution"] = "Jelentkezési állapotok eloszlása",
            ["Application Metrics"] = "Jelentkezési mutatók",
            ["Rejection Rate"] = "Elutasítási arány",
            ["Accepted Offer Rate"] = "Ajánlatelfogadási arány",
            ["Viewed Active Jobs"] = "Megtekintett aktív állások",
            ["Upcoming Interviews"] = "Közelgő interjúk",
            ["Recent Job Postings"] = "Legfrissebb álláshirdetések",
            ["All Jobs"] = "Összes álláshirdetés",
            ["All Applications"] = "Összes jelentkezés",
            ["Yes"] = "Igen",
            ["No"] = "Nem",

            // Search profiles and history

            ["Name"] = "Név",
            ["Keywords"] = "Kulcsszavak",
            ["Include Remote"] = "Távoli munkavégzés",
            ["Enabled"] = "Engedélyezve",
            ["Disabled"] = "Letiltva",
            ["Enable"] = "Engedélyezés",
            ["Disable"] = "Letiltás",
            ["Total Profiles"] = "Összes profil",
            ["Enabled Profiles"] = "Engedélyezett profilok",
            ["Disabled Profiles"] = "Letiltott profilok",
            ["Run Search"] = "Keresés indítása",
            ["Max Results"] = "Maximális találatszám",
            ["Jooble API Quota"] = "Jooble API-kvóta",
            ["Provider"] = "Szolgáltató",
            ["Status"] = "Állapot",
            ["Started"] = "Indítva",
            ["Completed"] = "Befejezve",
            ["Pending"] = "Függőben",
            ["Running"] = "Folyamatban",
            ["Failed"] = "Sikertelen",
            ["PartiallyCompleted"] = "Részben sikeres",
            ["Partially completed"] = "Részben sikeres",
            ["Cancelled"] = "Megszakítva",
            ["Retrieved"] = "Lekért",
            ["Inserted"] = "Importált",
            ["Duplicates"] = "Duplikált",
            ["Errors"] = "Hibák",
            ["Duration"] = "Időtartam",

            // Messages

            ["Processing request..."] = "Művelet folyamatban...",
            ["Loading dashboard..."] = "Áttekintés betöltése...",
            ["Loading..."] = "Betöltés...",
            ["No matching job postings found."] =
            "Nincs a szűrésnek megfelelő álláshirdetés.",
            ["No matching applications found."] =
            "Nincs a szűrésnek megfelelő jelentkezés.",
            ["No tracked applications."] =
            "Nincs követett jelentkezés.",
            ["No upcoming interviews scheduled."] =
            "Nincs ütemezett közelgő interjú.",
            ["No recent job postings."] =
            "Nincs új álláshirdetés.",
            ["No applications"] = "Nincs jelentkezés",
            ["Daily API quota exhausted."] =
            "A napi API-kvóta elfogyott."
        };
}