using JobHunter.Presentation.Models;
using static JobHunter.Presentation.Localization.UiText;

namespace JobHunter.Presentation.Localization;

public static class ProfessionalProfileText
{
    public static string KindLabel(ProfileEntryKind kind) => kind switch
    {
        ProfileEntryKind.Skill => T("Skills", "Készségek"),
        ProfileEntryKind.Experience => T("Work experience", "Munkatapasztalat"),
        ProfileEntryKind.Education => T("Education", "Tanulmányok"),
        ProfileEntryKind.Project => T("Projects", "Projektek"),
        ProfileEntryKind.Language => T("Languages", "Nyelvek"),
        ProfileEntryKind.Certification => T("Certifications", "Tanúsítványok"),
        _ => T("Unknown", "Ismeretlen")
    };

    public static string TitleLabel(ProfileEntryKind kind) => kind switch
    {
        ProfileEntryKind.Skill => T("Skill name", "Készség neve"),
        ProfileEntryKind.Experience => T("Position", "Munkakör"),
        ProfileEntryKind.Education => T("Degree / field of study", "Végzettség / szak"),
        ProfileEntryKind.Project => T("Project name", "Projekt neve"),
        ProfileEntryKind.Language => T("Language name", "Nyelv neve"),
        ProfileEntryKind.Certification => T("Certificate name", "Tanúsítvány neve"),
        _ => T("Title", "Megnevezés")
    };

    public static string OrganizationLabel(ProfileEntryKind kind) => kind switch
    {
        ProfileEntryKind.Experience => T("Employer", "Munkáltató"),
        ProfileEntryKind.Education => T("Institution", "Oktatási intézmény"),
        ProfileEntryKind.Certification => T("Issuing organization", "Kibocsátó szervezet"),
        _ => T("Organization", "Szervezet")
    };

    public static IReadOnlyList<string> SkillLevels { get; } = new[]
        { "Beginner", "Elementary", "Intermediate", "Advanced", "Expert" };
    public static IReadOnlyList<string> LanguageLevels { get; } = new[]
        { "A1", "A2", "B1", "B2", "C1", "C2", "Native" };

    public static string LevelLabel(string level) => level switch
    {
        "Beginner" => T("Beginner", "Kezdő"),
        "Elementary" => T("Elementary", "Alapfokú"),
        "Intermediate" => T("Intermediate", "Középhaladó"),
        "Advanced" => T("Advanced", "Haladó"),
        "Expert" => T("Expert", "Szakértő"),
        "Native" => T("Native", "Anyanyelvi"),
        _ => level
    };

    public static string ProfileErrorText(string code) => code switch
    {
        "ProfileRequired" => T("Profile and entries are required.", "A profil és az elemek megadása kötelező."),
        "ProfileTooManyEntries" => T("A profile can contain up to 200 entries.", "Egy profil legfeljebb 200 elemet tartalmazhat."),
        "ProfileDuplicateEntry" => T("Duplicate entry identifiers are not allowed.", "Duplikált elemazonosítók nem engedélyezettek."),
        "ProfileInvalidEvidenceLink" => T("Evidence must reference an existing project or work experience.", "A bizonyíték csak létező projektre vagy munkatapasztalatra hivatkozhat."),
        "ProfileEntryKindImmutable" => T("The type of an existing entry cannot be changed.", "A meglévő elem típusa nem módosítható."),
        "ProfileInvalidEmail" => T("Enter a valid email address.", "Adj meg érvényes e-mail-címet."),
        "ProfileNameRequired" => T("Full name is required.", "A teljes név megadása kötelező."),
        "ProfileInvalidEntry" => T("An entry is invalid.", "Az egyik elem érvénytelen."),
        "ProfileTitleRequired" => T("Every entry needs a name.", "Minden elemnek szüksége van megnevezésre."),
        "ProfileCategoryRequired" => T("Every skill needs a category.", "Minden készséghez kategóriát kell megadni."),
        "ProfileInvalidSkillLevel" => T("Select a valid skill level.", "Válassz érvényes készségszintet."),
        "ProfileInvalidLanguageLevel" => T("Select a valid language level.", "Válassz érvényes nyelvi szintet."),
        "ProfileInvalidDates" => T("An end date cannot be earlier than its start date.", "A záródátum nem lehet korábbi a kezdődátumnál."),
        "ProfileEvidenceRequired" => T("A confirmed skill must have supporting evidence or a link.", "A megerősített készséghez bizonyíték vagy hivatkozás szükséges."),
        "ProfileTextTooLong" => T("One or more fields exceed their maximum length.", "Legalább egy mező túllépi a megengedett hosszt."),
        "ProfileInvalidUrl" => T("Use a valid HTTP or HTTPS link without credentials.", "Érvényes HTTP- vagy HTTPS-hivatkozást adj meg, belépési adatok nélkül."),
        "ProfileInvalidVersion" => T("Invalid profile version.", "Érvénytelen profilverzió."),
        "ProfileConflict" => T("The saved profile has changed. Your draft was kept. Copy any unsaved edits before reloading.", "A mentett profil megváltozott. A piszkozat megmaradt. Újratöltés előtt másold ki a nem mentett módosításokat."),
        "ProfileNotFound" => T("No saved profile exists.", "Nincs mentett profil."),
        "ProfileInvalidRequest" => T("Check the entered values and try again.", "Ellenőrizd a megadott adatokat, majd próbáld újra."),
        _ => T("The profile operation failed. Check the API connection and database migration.", "A profilművelet sikertelen. Ellenőrizd az API-kapcsolatot és az adatbázis-migrációt.")
    };
}
