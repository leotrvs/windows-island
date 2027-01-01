using System;
using System.Globalization;

namespace WindowsIsland
{
    // What is new in the latest release, in a few lines, for the card at the top of Settings. The full history is the changelog.
    // On each release that has something worth telling: change Key and Version and the text below (and CHANGELOG.md and CHANGELOG.pt-BR.md).
    static class WhatsNew
    {
        public const string Key = "4.12";       // The release the card is about: dismissed once per Key
        public const string Version = "4.12.5"; // Shown in the title

        public static string Title { get { return Strings.T("What's new in version " + Version, "Novidades da versão " + Version, "Novedades de la versión " + Version, "Что нового в версии " + Version); } }

        public static string[][] Items
        {
            get
            {
                return new[]
                {
                    new[] { Strings.T("Cloudflare builds","Builds da Cloudflare","Compilaciones de Cloudflare","Сборки Cloudflare"),
                            Strings.T("The island says when your Workers or Pages build starts, finishes or fails. Turn it on in Settings.","A ilha avisa quando a build do seu Workers ou Pages começa, termina ou falha. Ligue nos Ajustes.","La isla avisa cuando la compilación de Workers o Pages empieza, termina o falla. Actívalo en Ajustes.","Остров сообщает, когда сборка Workers или Pages начинается, завершается или падает. Включите в настройках.") },
                    new[] { Strings.T("Favorites page","Página de favoritos","Página de favoritos","Страница избранного"),
                            Strings.T("Shortcuts to apps, files and folders, one click away. Turn it on in Settings.","Atalhos para apps, arquivos e pastas, a um clique. Ligue nos Ajustes.","Atajos a apps, archivos y carpetas, a un clic. Actívala en Ajustes.","Ярлыки приложений, файлов и папок в один клик. Включите в настройках.") },
                    new[] { Strings.T("Reminders","Lembretes","Recordatorios","Напоминания"),
                            Strings.T("A page where you type 'call John 3pm' and the island tells you then, with other days and a field for when.","Uma página onde você digita 'ligar pro João 15h' e a ilha avisa na hora, com outros dias e um campo para quando.","Una página donde escribes 'llamar a Juan 15h' y la isla te avisa a la hora, con otros días y un campo para cuándo.","Страница, где вы пишете «позвонить Ивану в 15:00», и остров напомнит в нужное время.") },
                    new[] { Strings.T("Click the song to open the player","Clique na música para abrir o player","Clic en la canción para abrir el reproductor","Нажмите на песню, чтобы открыть плеер"),
                            Strings.T("On the music page, a click on the cover or the name brings Spotify, or whatever is playing, to the front.","Na página de música, um clique na capa ou no nome traz o Spotify, ou o que estiver tocando, para a frente.","En la página de música, un clic en la portada o el nombre trae Spotify, o lo que suene, al frente.","На странице музыки щелчок по обложке или названию выводит Spotify или другой плеер на передний план.") },
                    new[] { Strings.T("Limit forecast and today's summary","Previsão do limite e resumo do dia","Previsión del límite y resumen del día","Прогноз лимита и итог дня"),
                            Strings.T("The island says when the limit will run out at this pace, and the Claude page shows the sessions and time worked today.","A ilha avisa quando o limite acaba no ritmo atual, e a página do Claude mostra as sessões e o tempo trabalhado hoje.","La isla avisa cuándo se agota el límite a este ritmo, y la página de Claude muestra las sesiones y el tiempo de hoy.","Остров сообщает, когда лимит закончится при таком темпе, а страница Claude показывает сессии и время за день.") },
                    new[] { Strings.T("Automatic updates and fixes","Atualização automática e correções","Actualización automática y correcciones","Автообновление и исправления"),
                            Strings.T("The app finds new versions by itself, the song text no longer overlaps, and the weekly limit alert no longer repeats.","O app acha as versões novas sozinho, o texto da música não se sobrepõe mais e o aviso do limite semanal não se repete.","La app encuentra versiones nuevas sola, el texto de la canción ya no se superpone y el aviso del límite semanal no se repite.","Приложение само находит новые версии, текст песни больше не накладывается, а оповещение о недельном лимите не повторяется.") },
                };
            }
        }

        public static string ChangelogUrl(string language)
        {
            bool portuguese = string.Equals(language, "pt", StringComparison.OrdinalIgnoreCase) ||
                              (!string.Equals(language, "en", StringComparison.OrdinalIgnoreCase) && !string.Equals(language, "es", StringComparison.OrdinalIgnoreCase) &&
                               !string.Equals(language, "ru", StringComparison.OrdinalIgnoreCase) && CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt");
            return "https://github.com/leotrvs/windows-island/blob/main/" + (portuguese ? "CHANGELOG.pt-BR.md" : "CHANGELOG.md");
        }
    }
}
