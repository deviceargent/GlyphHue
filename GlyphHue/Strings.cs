using System.Globalization;

namespace GlyphHue;

/// <summary>All texts of the window in one language. "required" makes a missing translation a build error.</summary>
public sealed record Strings
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Accent { get; init; }
    public required string CustomAccent { get; init; }
    public required string ChooseColor { get; init; }
    public required string FollowWindows { get; init; }
    public required string Glyphs { get; init; }
    public required string GlyphsHint { get; init; }
    public required string Classic { get; init; }
    public required string ClassicHint { get; init; }
    public required string Progress { get; init; }
    public required string ProgressHint { get; init; }
    public required string Autostart { get; init; }
    public required string AutostartHint { get; init; }
    public required string Language { get; init; }
    public required string Apply { get; init; }
    public required string Quit { get; init; }
    public required string QuitTip { get; init; }
    public required string Grant { get; init; }
    public required string Current { get; init; }
    public required string Original { get; init; }
    public required string ReopenHint { get; init; }
    public required string NotFound { get; init; }
    public required string NotFoundHint { get; init; }
    public required string Failed { get; init; }
    public required string FailedHint { get; init; }
    public required string Error { get; init; }

    /// <summary>The chosen language, or the Windows display language when code is empty. English if neither is supported.</summary>
    public static Strings Find(string code) =>
        All.FirstOrDefault(s => s.Code == code)
        ?? All.FirstOrDefault(s => s.Code == CultureInfo.CurrentUICulture.TwoLetterISOLanguageName)
        ?? All[0];

    public static readonly Strings[] All =
    [
        new()
        {
            Code = "en", Name = "English",
            Accent = "Windows accent color",
            CustomAccent = "Custom accent color", ChooseColor = "Choose color…", FollowWindows = "Use Windows color",
            Glyphs = "File Explorer icons",
            GlyphsHint = "Turning this off brings back the original colors.",
            Classic = "Classic Windows controls",
            ClassicHint = "Buttons, fields, lists and menus of older apps. Turning this off takes effect after you sign in again.",
            Progress = "Progress bars",
            ProgressHint = "Makes errors harder to tell from normal progress. Turning this off takes effect after you sign in again.",
            Autostart = "Start with Windows",
            AutostartHint = "Runs in the background and follows the accent color.",
            Language = "Language",
            Apply = "Apply now", Quit = "Quit", QuitTip = "Also stops running in the background",
            Grant = "Grant permission",
            Current = "Colors are up to date",
            Original = "Icons have their original colors",
            ReopenHint = "File Explorer windows that are already open may show the old icons until you reopen them.",
            NotFound = "File Explorer icons not found",
            NotFoundHint = "This version of Windows may keep them somewhere else.",
            Failed = "Icons not changed: {0} of {1}",
            FailedHint = "Windows protects their folder. Granting permission requires an administrator.",
            Error = "Couldn't change the colors",
        },
        new()
        {
            Code = "pl", Name = "Polski",
            Accent = "Kolor akcentu Windows",
            CustomAccent = "Własny kolor akcentu", ChooseColor = "Wybierz kolor…", FollowWindows = "Użyj koloru Windows",
            Glyphs = "Ikony Eksploratora plików",
            GlyphsHint = "Po wyłączeniu wracają oryginalne kolory.",
            Classic = "Klasyczne elementy Windows",
            ClassicHint = "Przyciski, pola, listy i menu starszych programów. Wyłączenie działa po ponownym zalogowaniu.",
            Progress = "Paski postępu",
            ProgressHint = "Trudniej wtedy odróżnić błąd od zwykłego postępu. Wyłączenie działa po ponownym zalogowaniu.",
            Autostart = "Uruchamiaj z Windows",
            AutostartHint = "Działa w tle i reaguje na zmianę akcentu.",
            Language = "Język",
            Apply = "Zastosuj teraz", Quit = "Zakończ", QuitTip = "Zamyka też działanie w tle",
            Grant = "Nadaj uprawnienia",
            Current = "Kolory są aktualne",
            Original = "Ikony mają oryginalne kolory",
            ReopenHint = "Otwarte okna Eksploratora mogą pokazywać stare ikony do ponownego otwarcia.",
            NotFound = "Nie znaleziono ikon Eksploratora",
            NotFoundHint = "Ta wersja Windows może trzymać je w innym miejscu.",
            Failed = "Niezmienione ikony: {0} z {1}",
            FailedHint = "Windows chroni ich folder. Nadanie uprawnień wymaga zgody administratora.",
            Error = "Nie udało się zmienić kolorów",
        },
        new()
        {
            Code = "de", Name = "Deutsch",
            Accent = "Windows-Akzentfarbe",
            CustomAccent = "Eigene Akzentfarbe", ChooseColor = "Farbe auswählen…", FollowWindows = "Windows-Farbe verwenden",
            Glyphs = "Symbole im Datei-Explorer",
            GlyphsHint = "Beim Ausschalten kehren die Originalfarben zurück.",
            Classic = "Klassische Windows-Elemente",
            ClassicHint = "Schaltflächen, Felder, Listen und Menüs älterer Programme. Das Ausschalten wirkt erst nach erneuter Anmeldung.",
            Progress = "Fortschrittsbalken",
            ProgressHint = "Fehler sind dann schwerer vom normalen Fortschritt zu unterscheiden. Das Ausschalten wirkt erst nach erneuter Anmeldung.",
            Autostart = "Mit Windows starten",
            AutostartHint = "Läuft im Hintergrund und folgt der Akzentfarbe.",
            Language = "Sprache",
            Apply = "Jetzt anwenden", Quit = "Beenden", QuitTip = "Beendet auch die Ausführung im Hintergrund",
            Grant = "Berechtigung erteilen",
            Current = "Farben sind aktuell",
            Original = "Symbole haben ihre Originalfarben",
            ReopenHint = "Bereits geöffnete Explorer-Fenster zeigen eventuell die alten Symbole, bis sie neu geöffnet werden.",
            NotFound = "Explorer-Symbole nicht gefunden",
            NotFoundHint = "Diese Windows-Version speichert sie möglicherweise an einem anderen Ort.",
            Failed = "Nicht geänderte Symbole: {0} von {1}",
            FailedHint = "Windows schützt ihren Ordner. Zum Erteilen der Berechtigung ist ein Administrator erforderlich.",
            Error = "Farben konnten nicht geändert werden",
        },
        new()
        {
            Code = "fr", Name = "Français",
            Accent = "Couleur d'accentuation de Windows",
            CustomAccent = "Couleur d'accentuation personnalisée", ChooseColor = "Choisir une couleur…", FollowWindows = "Utiliser la couleur de Windows",
            Glyphs = "Icônes de l'Explorateur de fichiers",
            GlyphsHint = "La désactivation rétablit les couleurs d'origine.",
            Classic = "Éléments Windows classiques",
            ClassicHint = "Boutons, champs, listes et menus des anciens programmes. La désactivation prend effet à la prochaine connexion.",
            Progress = "Barres de progression",
            ProgressHint = "Les erreurs se distinguent alors moins bien d'une progression normale. La désactivation prend effet à la prochaine connexion.",
            Autostart = "Démarrer avec Windows",
            AutostartHint = "Fonctionne en arrière-plan et suit la couleur d'accentuation.",
            Language = "Langue",
            Apply = "Appliquer maintenant", Quit = "Quitter", QuitTip = "Arrête aussi l'exécution en arrière-plan",
            Grant = "Accorder l'autorisation",
            Current = "Les couleurs sont à jour",
            Original = "Les icônes ont leurs couleurs d'origine",
            ReopenHint = "Les fenêtres de l'Explorateur déjà ouvertes peuvent afficher les anciennes icônes jusqu'à leur réouverture.",
            NotFound = "Icônes de l'Explorateur introuvables",
            NotFoundHint = "Cette version de Windows les conserve peut-être ailleurs.",
            Failed = "Icônes non modifiées : {0} sur {1}",
            FailedHint = "Windows protège leur dossier. Seul un administrateur peut accorder l'autorisation.",
            Error = "Impossible de changer les couleurs",
        },
        new()
        {
            Code = "es", Name = "Español",
            Accent = "Color de énfasis de Windows",
            CustomAccent = "Color de énfasis personalizado", ChooseColor = "Elegir color…", FollowWindows = "Usar el color de Windows",
            Glyphs = "Iconos del Explorador de archivos",
            GlyphsHint = "Al desactivarlo vuelven los colores originales.",
            Classic = "Elementos clásicos de Windows",
            ClassicHint = "Botones, campos, listas y menús de programas antiguos. La desactivación se aplica al volver a iniciar sesión.",
            Progress = "Barras de progreso",
            ProgressHint = "Resulta más difícil distinguir un error del progreso normal. La desactivación se aplica al volver a iniciar sesión.",
            Autostart = "Iniciar con Windows",
            AutostartHint = "Funciona en segundo plano y sigue el color de énfasis.",
            Language = "Idioma",
            Apply = "Aplicar ahora", Quit = "Salir", QuitTip = "También detiene la ejecución en segundo plano",
            Grant = "Conceder permiso",
            Current = "Los colores están al día",
            Original = "Los iconos tienen sus colores originales",
            ReopenHint = "Las ventanas del Explorador ya abiertas pueden mostrar los iconos antiguos hasta que las vuelvas a abrir.",
            NotFound = "No se encontraron los iconos del Explorador",
            NotFoundHint = "Es posible que esta versión de Windows los guarde en otro lugar.",
            Failed = "Iconos sin cambiar: {0} de {1}",
            FailedHint = "Windows protege su carpeta. Para conceder permiso se necesita un administrador.",
            Error = "No se pudieron cambiar los colores",
        },
        new()
        {
            Code = "pt", Name = "Português",
            Accent = "Cor de destaque do Windows",
            CustomAccent = "Cor de destaque personalizada", ChooseColor = "Escolher cor…", FollowWindows = "Usar a cor do Windows",
            Glyphs = "Ícones do Explorador de Arquivos",
            GlyphsHint = "Ao desativar, as cores originais voltam.",
            Classic = "Elementos clássicos do Windows",
            ClassicHint = "Botões, campos, listas e menus de programas antigos. A desativação vale após entrar novamente.",
            Progress = "Barras de progresso",
            ProgressHint = "Fica mais difícil distinguir um erro do progresso normal. A desativação vale após entrar novamente.",
            Autostart = "Iniciar com o Windows",
            AutostartHint = "Funciona em segundo plano e acompanha a cor de destaque.",
            Language = "Idioma",
            Apply = "Aplicar agora", Quit = "Sair", QuitTip = "Também encerra a execução em segundo plano",
            Grant = "Conceder permissão",
            Current = "As cores estão atualizadas",
            Original = "Os ícones estão com as cores originais",
            ReopenHint = "As janelas do Explorador já abertas podem mostrar os ícones antigos até serem reabertas.",
            NotFound = "Ícones do Explorador não encontrados",
            NotFoundHint = "Esta versão do Windows pode guardá-los em outro lugar.",
            Failed = "Ícones não alterados: {0} de {1}",
            FailedHint = "O Windows protege a pasta deles. Conceder permissão exige um administrador.",
            Error = "Não foi possível mudar as cores",
        },
        new()
        {
            Code = "zh", Name = "简体中文",
            Accent = "Windows 主题色",
            CustomAccent = "自定义主题色", ChooseColor = "选择颜色…", FollowWindows = "使用 Windows 颜色",
            Glyphs = "文件资源管理器图标",
            GlyphsHint = "关闭后恢复原始颜色。",
            Classic = "经典 Windows 控件",
            ClassicHint = "旧版程序的按钮、输入框、列表和菜单。关闭后需重新登录才能生效。",
            Progress = "进度条",
            ProgressHint = "开启后较难区分错误与正常进度。关闭后需重新登录才能生效。",
            Autostart = "随 Windows 启动",
            AutostartHint = "在后台运行，并跟随主题色变化。",
            Language = "语言",
            Apply = "立即应用", Quit = "退出", QuitTip = "同时停止后台运行",
            Grant = "授予权限",
            Current = "颜色已是最新",
            Original = "图标为原始颜色",
            ReopenHint = "已打开的文件资源管理器窗口可能仍显示旧图标，重新打开即可更新。",
            NotFound = "未找到文件资源管理器图标",
            NotFoundHint = "此版本的 Windows 可能将其存放在其他位置。",
            Failed = "未更改的图标：{0} / {1}",
            FailedHint = "Windows 保护了图标所在的文件夹。授予权限需要管理员同意。",
            Error = "无法更改颜色",
        },
    ];
}
