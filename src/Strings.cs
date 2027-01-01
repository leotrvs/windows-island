using System;
using System.Globalization;

namespace WindowsIsland
{
    // Every text the app shows, in English, Portuguese, Spanish and Russian. The language follows Windows
    // unless the user picks one in Settings.
    static class Strings
    {
        static string lang = Detect();

        static string Detect()
        {
            return Normalize(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
        }

        static string Normalize(string code)
        {
            code = (code ?? "").ToLowerInvariant();
            return code == "pt" || code == "es" || code == "ru" ? code : "en";
        }

        // "Auto" (or empty) follows Windows; otherwise a language code: en, pt, es or ru.
        public static void Use(string setting)
        {
            lang = string.IsNullOrWhiteSpace(setting) || setting.Equals("Auto", StringComparison.OrdinalIgnoreCase) ? Detect() : Normalize(setting);
        }

        public static string Current { get { return lang; } }

        static CultureInfo Culture
        {
            get
            {
                try { return CultureInfo.GetCultureInfo(lang); }
                catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
            }
        }

        internal static string T(string en, string pt, string es, string ru)
        {
            switch (lang)
            {
                case "pt": return pt;
                case "es": return es;
                case "ru": return ru;
                default: return en;
            }
        }

        public static string ClaudeDone => T("Claude finished", "Claude terminou", "Claude terminó", "Claude закончил");
        public static string ClaudeNeedsYou => T("Claude needs you", "Claude precisa de você", "Claude te necesita", "Claude ждёт вас");
        public static string CodexDone => T("Codex finished", "Codex terminou", "Codex terminó", "Codex закончил");
        public static string CodexIdle => T("No task running", "Nenhuma tarefa em andamento", "Ninguna tarea en curso", "Нет активной задачи");
        public static string CodexNoData => T("No data yet. Use Codex once to see its limits",
                                              "Sem dados ainda. Use o Codex uma vez para ver os limites",
                                              "Aún sin datos. Usa Codex una vez para ver sus límites",
                                              "Данных пока нет. Запустите Codex один раз, чтобы увидеть лимиты");
        public static string MenuCodex => T("Show Codex", "Mostrar Codex", "Mostrar Codex", "Показывать Codex");
        public static string MenuCodexBanners => T("Codex alerts", "Avisos do Codex", "Avisos de Codex", "Оповещения Codex");
        public static string Working => T("Working", "Trabalhando", "Trabajando", "Работает");
        public static string Waiting => T("Waiting", "Aguardando", "Esperando", "Ожидает");
        public static string WaitingForYou => T("Waiting for you", "Aguardando você", "Esperándote", "Ждёт вас");
        public static string NoSession => T("No open session", "Nenhuma sessão aberta", "Ninguna sesión abierta", "Нет открытых сессий");
        public static string Session5h => T("Session (5h)", "Sessão (5h)", "Sesión (5 h)", "Сессия (5 ч)");
        public static string Weekly => T("Week", "Semana", "Semana", "Неделя");
        public static string ReadingUsage => T("Reading your limits…", "Lendo seus limites…", "Leyendo tus límites…", "Чтение лимитов…");
        public static string ClaudeNotFound => T("Claude Code not found. Install it and sign in by running claude once.",
                                                 "Claude Code não encontrado. Instale e entre rodando claude uma vez.",
                                                 "No se encontró Claude Code. Instálalo e inicia sesión ejecutando claude una vez.",
                                                 "Claude Code не найден. Установите его и войдите, запустив claude один раз.");
        public static string UnknownTrack => T("Unknown", "Desconhecido", "Desconocido", "Неизвестно");
        public static string SampleNotificationTitle => T("Lunch tomorrow?", "Almoço amanhã?", "¿Almorzamos mañana?", "Обед завтра?");
        public static string SampleNotificationBody => T("Are you free at noon? There is a new place nearby.",
                                                         "Você está livre ao meio-dia? Abriu um lugar novo aqui perto.",
                                                         "¿Estás libre al mediodía? Abrieron un sitio nuevo cerca.",
                                                         "Вы свободны в полдень? Рядом открылось новое место.");
        public static string SampleQuestion => T("Publish version 1.2 now?", "Publico a versão 1.2 agora?", "¿Publico la versión 1.2 ahora?", "Опубликовать версию 1.2 сейчас?");
        public static string SampleSessionTwo => T("Fix the login page", "Corrigir a página de login", "Arreglar la página de inicio de sesión", "Исправить страницу входа");
        public static string SampleSession => T("Refactor the settings panel", "Refatorar o painel de ajustes", "Refactorizar el panel de ajustes", "Переработать панель настроек");

        public static string IdleSessions(int count)
        {
            switch (lang)
            {
                case "pt": return count == 1 ? "1 sessão ociosa" : count + " sessões ociosas";
                case "es": return count == 1 ? "1 sesión inactiva" : count + " sesiones inactivas";
                case "ru":
                    int last = count % 10, tens = count % 100;
                    string word = last == 1 && tens != 11 ? "неактивная сессия" : last >= 2 && last <= 4 && (tens < 12 || tens > 14) ? "неактивные сессии" : "неактивных сессий";
                    return count + " " + word;
                default: return count == 1 ? "1 idle session" : count + " idle sessions";
            }
        }

        public static string Resets(DateTime? when)
        {
            if (!when.HasValue) return "";
            string time = when.Value - DateTime.Now < TimeSpan.FromHours(20)
                ? when.Value.ToString("HH:mm", Culture)
                : when.Value.ToString("ddd HH:mm", Culture);
            return T("resets ", "renova ", "se renueva ", "сброс ") + time;
        }

        // Install
        public static string InstallTitle => T("Install Windows Island", "Instalar o Windows Island", "Instalar Windows Island", "Установить Windows Island");
        public static string InstallPrompt => T(
            "Install Windows Island for your Windows user?\n\nIt adds Start menu and Desktop shortcuts and starts with Windows. You can uninstall it from Settings > Apps.",
            "Instalar o Windows Island para o seu usuário do Windows?\n\nCria atalhos no menu Iniciar e na Área de Trabalho e inicia com o Windows. Dá para desinstalar em Configurações > Aplicativos.",
            "¿Instalar Windows Island para tu usuario de Windows?\n\nCrea accesos directos en el menú Inicio y el Escritorio y se inicia con Windows. Puedes desinstalarlo en Configuración > Aplicaciones.",
            "Установить Windows Island для вашей учётной записи Windows?\n\nБудут созданы ярлыки в меню «Пуск» и на рабочем столе, приложение будет запускаться вместе с Windows. Удалить его можно в Параметры > Приложения.");
        public static string InstallNewerPrompt(string newer, string current) => T(
            "Version " + newer + " is available and newer than this file (" + current + "). Download and install the newest one instead?",
            "A versão " + newer + " está disponível e é mais nova que este arquivo (" + current + "). Baixar e instalar a mais nova?",
            "La versión " + newer + " está disponible y es más nueva que este archivo (" + current + "). ¿Descargar e instalar la más nueva?",
            "Доступна версия " + newer + ", она новее этого файла (" + current + "). Скачать и установить новую?");
        public static string InstallNewerFailed => T("The newest version could not be downloaded. This file will be offered instead.", "Não foi possível baixar a versão mais nova. Este arquivo será oferecido no lugar.", "No se pudo descargar la versión más nueva. Se ofrecerá este archivo.", "Не удалось скачать новую версию. Будет предложен этот файл.");
        public static string InstallOlderPrompt(string installed, string current) => T(
            "Version " + installed + " is already installed and is newer than this file (" + current + "). Install this older one anyway?",
            "A versão " + installed + " já está instalada e é mais nova que este arquivo (" + current + "). Instalar este mais antigo mesmo assim?",
            "La versión " + installed + " ya está instalada y es más nueva que este archivo (" + current + "). ¿Instalar este más antiguo de todos modos?",
            "Версия " + installed + " уже установлена и новее этого файла (" + current + "). Всё равно установить старую?");
        public static string InstallFailed => T("The installation failed. Try again, or run with --portable.",
                                                "A instalação falhou. Tente de novo ou rode com --portable.",
                                                "La instalación falló. Inténtalo de nuevo o ejecútalo con --portable.",
                                                "Не удалось установить. Повторите попытку или запустите с --portable.");
        public static string UninstallTitle => T("Uninstall Windows Island", "Desinstalar o Windows Island", "Desinstalar Windows Island", "Удалить Windows Island");
        public static string UninstallPrompt => T("Remove Windows Island, its shortcuts and its settings?",
                                                  "Remover o Windows Island, os atalhos e as configurações?",
                                                  "¿Quitar Windows Island, sus accesos directos y su configuración?",
                                                  "Удалить Windows Island, его ярлыки и настройки?");

        // Tray menu and Settings
        public static string MenuSongName => T("Song name always shown", "Nome da música sempre visível", "Nombre de la canción siempre visible", "Название песни всегда на виду");
        public static string HintSongName => T("Off: the name shows for a moment when the song changes", "Desligado: o nome aparece por um momento quando a música muda", "Desactivado: el nombre aparece un momento cuando cambia la canción", "Выключено: название показывается ненадолго при смене песни");
        public static string MenuMusic => T("Show music", "Mostrar música", "Mostrar música", "Показывать музыку");
        public static string MenuClaude => T("Show Claude", "Mostrar Claude", "Mostrar Claude", "Показывать Claude");
        public static string MenuBanners => T("Claude alerts", "Avisos do Claude", "Avisos de Claude", "Оповещения Claude");
        public static string MenuNotifications => T("Show Windows notifications", "Mostrar notificações do Windows", "Mostrar notificaciones de Windows", "Показывать уведомления Windows");
        public static string MenuSettings => T("Settings…", "Ajustes…", "Ajustes…", "Настройки…");
        public static string SettingsTitle => T("Settings", "Ajustes", "Ajustes", "Настройки");
        public static string SectionActivities => T("Activities", "Atividades", "Actividades", "Активности");
        public static string SectionBehavior => T("Behavior", "Comportamento", "Comportamiento", "Поведение");
        public static string SectionAppearance => T("Appearance", "Aparência", "Apariencia", "Внешний вид");
        public static string SectionSystem => T("System", "Sistema", "Sistema", "Система");
        public static string HintNotifications => T("Reads the text of new notifications to show them here",
                                                    "Lê o texto das notificações novas para mostrá-las aqui",
                                                    "Lee el texto de las notificaciones nuevas para mostrarlas aquí",
                                                    "Читает текст новых уведомлений, чтобы показать их здесь");
        public static string HintEmptyIsland => T("Stays a plain pill; hover to see activities",
                                                  "Fica só a pílula; passe o mouse para ver as atividades",
                                                  "Queda solo la píldora; pasa el ratón para ver las actividades",
                                                  "Остаётся простая капсула; наведите мышь, чтобы увидеть активности");
        public static string HintAutoHide => T("Comes back with new activity or when the mouse reaches its spot",
                                               "Volta com uma atividade nova ou quando o mouse chega ao lugar dela",
                                               "Vuelve con una actividad nueva o cuando el ratón llega a su lugar",
                                               "Возвращается при новой активности или когда мышь подходит к её месту");
        public static string MonitorLabel => T("Monitor", "Monitor", "Monitor", "Монитор");
        public static string HintMonitor => T("With the mouse: the island moves to the screen the cursor is on",
                                              "Com o mouse: a ilha vai para a tela onde está o cursor",
                                              "Con el ratón: la isla va a la pantalla donde está el cursor",
                                              "С мышью: остров переходит на экран, где находится курсор");
        public static string MonitorPrimary => T("Primary", "Principal", "Principal", "Основной");
        public static string MonitorActive => T("With the mouse", "Com o mouse", "Con el ratón", "С мышью");
        public static string MonitorAll => T("All", "Todos", "Todos", "Все");
        public static string MonitorNumber(int number) => T("Screen ", "Tela ", "Pantalla ", "Экран ") + number;
        public static string CollapsedSize => T("Collapsed size", "Tamanho recolhida", "Tamaño contraída", "Размер в свёрнутом виде");
        public static string ExpandedSize => T("Expanded size", "Tamanho expandida", "Tamaño expandida", "Размер в развёрнутом виде");
        public static string DistanceFromEdge => T("Distance from the edge", "Distância da borda", "Distancia del borde", "Отступ от края");
        public static string HorizontalPosition => T("Horizontal position", "Posição horizontal", "Posición horizontal", "Положение по горизонтали");
        public static string Centered => T("Centered", "Centralizada", "Centrada", "По центру");
        public static string ResetAppearance => T("Reset appearance", "Restaurar aparência", "Restablecer apariencia", "Сбросить внешний вид");

        public static string MenuAutoHide => T("Auto-hide when idle", "Esconder sozinha quando ociosa", "Ocultar sola cuando está inactiva", "Скрывать в простое");
        public static string MenuAlertDuration => T("Alert duration", "Duração dos avisos", "Duración de los avisos", "Длительность оповещений");
        public static string MenuPausedMusic => T("Hide paused music after", "Esconder música pausada após", "Ocultar música en pausa tras", "Скрывать музыку на паузе через");

        // 0 means "never" for auto-hide and "at once" for the others.
        public static string Duration(int seconds, bool zeroIsNever)
        {
            if (seconds == 0) return zeroIsNever ? T("Never", "Nunca", "Nunca", "Никогда") : T("At once", "Na hora", "Al instante", "Сразу");
            string minute = T("min", "min", "min", "мин"), second = T("s", "s", "s", "с");
            if (seconds >= 60 && seconds % 60 == 0) return (seconds / 60) + " " + minute;
            return seconds + " " + second;
        }

        public static string MenuEmptyIsland => T("Empty island (no live activities)", "Ilha vazia (sem atividades)", "Isla vacía (sin actividades)", "Пустой остров (без активностей)");
        public static string MenuIdlePill => T("Show pill when idle", "Mostrar pílula ociosa", "Mostrar píldora en reposo", "Показывать капсулу в простое");
        public static string MenuHover => T("Expand on hover", "Expandir ao passar o mouse", "Expandir al pasar el ratón", "Раскрывать при наведении");
        public static string MenuFullscreen => T("Hide in fullscreen", "Esconder em tela cheia", "Ocultar en pantalla completa", "Скрывать в полноэкранном режиме");
        public static string MenuPosition => T("Position", "Posição", "Posición", "Положение");
        public static string MenuTop => T("Top", "Topo", "Arriba", "Сверху");
        public static string MenuBottom => T("Bottom", "Embaixo", "Abajo", "Снизу");
        public static string MenuStartup => T("Start with Windows", "Iniciar com o Windows", "Iniciar con Windows", "Запускать с Windows");
        public static string MenuAutoUpdate => T("Automatic updates", "Atualizações automáticas", "Actualizaciones automáticas", "Автоматические обновления");
        public static string MenuCheckUpdates => T("Check for updates", "Procurar atualizações", "Buscar actualizaciones", "Проверить обновления");
        public static string UpdateChecking => T("Checking for updates…", "Procurando atualizações…", "Buscando actualizaciones…", "Поиск обновлений…");
        public static string UpdateDownload(string version) => T("Download update ", "Baixar a atualização ", "Descargar la actualización ", "Скачать обновление ") + version;
        public static string UpdateDownloading => T("Downloading the update…", "Baixando a atualização…", "Descargando la actualización…", "Загрузка обновления…");
        public static string UpToDate => T("You have the latest version", "Você está na versão mais recente", "Tienes la versión más reciente", "У вас последняя версия");
        public static string UpdateFailed => T("Could not check for updates", "Não foi possível procurar atualizações", "No se pudo buscar actualizaciones", "Не удалось проверить обновления");
        public static string UpdatesNeedInstall => T("Updates work in the installed copy", "As atualizações funcionam na cópia instalada", "Las actualizaciones funcionan en la copia instalada", "Обновления работают в установленной копии");
        public static string WhatsNewAll => T("See all changes", "Ver todas as mudanças", "Ver todos los cambios", "Все изменения");
        public static string WhatsNewGotIt => T("Got it", "Entendi", "Entendido", "Понятно");
        public static string WhatsNewHint => T("news in Settings", "novidades em Ajustes", "novedades en Ajustes", "новое в настройках");
        public static string MenuChangelog => T("Change history", "Histórico de mudanças", "Historial de cambios", "История изменений");
        public static string UpdateFoundAuto(string version) => T("Update " + version + " available · downloading", "Atualização " + version + " disponível · baixando", "Actualización " + version + " disponible · descargando", "Доступно обновление " + version + " · загрузка");
        public static string UpdatedTo(string version) => T("Updated to version ", "Atualizado para a versão ", "Actualizado a la versión ", "Обновлено до версии ") + version;
        public static string PermissionAsks => T("Claude asks for permission", "Claude pede permissão", "Claude pide permiso", "Claude просит разрешение");
        public static string Allow => T("Allow", "Permitir", "Permitir", "Разрешить");
        public static string Deny => T("Deny", "Negar", "Denegar", "Отклонить");
        public static string PermissionPartial => T("Answer this one in Claude.", "Responda esta no Claude.", "Responde esta en Claude.", "Ответьте на это в Claude.");
        public static string PermissionScroll => T("Long: scroll to read it all.", "Longo: role para ler tudo.", "Largo: desplázate para leerlo todo.", "Длинно: прокрутите, чтобы прочитать.");
        public static string PermissionCheck => T("Not sure? Check it in Claude.", "Em dúvida? Confira no Claude.", "¿Dudas? Compruébalo en Claude.", "Не уверены? Проверьте в Claude.");
        public static string SettingsNoResults => T("Nothing found", "Nada encontrado", "No se encontró nada", "Ничего не найдено");
        public static string MenuPermissionPrompts => T("Answer permissions on the island", "Responder permissões pela ilha", "Responder permisos en la isla", "Отвечать на разрешения на острове");
        public static string HintPermissionPrompts => T("Experimental. Shows Allow and Deny for Claude Code permission requests. Turns on the local API",
                                    "Experimental. Mostra Permitir e Negar nos pedidos de permissão do Claude Code. Liga a API local",
                                    "Experimental. Muestra Permitir y Denegar en las peticiones de permiso de Claude Code. Activa la API local",
                                    "Экспериментально. Показывает «Разрешить» и «Отклонить» для запросов Claude Code. Включает локальный API");
        public static string PermissionHookFailed => T("Could not change Claude's settings file; nothing was changed.", "Não consegui alterar o arquivo de configurações do Claude; nada foi alterado.", "No pude cambiar el archivo de configuración de Claude; no se cambió nada.", "Не удалось изменить файл настроек Claude; ничего не изменено.");
        public static string GroupLimits => T("Claude limit alerts", "Avisos de limite do Claude", "Avisos de límite de Claude", "Оповещения о лимитах Claude");
        public static string MenuLimitAt(int percent) => T("Alert at " + percent + "%", "Avisar em " + percent + "%", "Avisar al " + percent + "%", "Оповещать на " + percent + "%");
        public static string MenuLimitRenewed => T("Alert when it renews", "Avisar quando renova", "Avisar cuando se renueva", "Оповещать при обновлении");
        public static string MenuLimitDuration => T("Limit alert duration", "Duração dos avisos de limite", "Duración de los avisos de límite", "Длительность оповещений о лимитах");
        public static string MenuNotificationDuration => T("Windows notification duration", "Duração das notificações do Windows", "Duración de las notificaciones de Windows", "Длительность уведомлений Windows");
        public static string MenuTheme => T("Settings theme", "Tema dos Ajustes", "Tema de los Ajustes", "Тема настроек");
        public static string ThemeAuto => T("Auto", "Auto", "Auto", "Авто");
        public static string ThemeDark => T("Dark", "Escuro", "Oscuro", "Тёмная");
        public static string ThemeLight => T("Light", "Claro", "Claro", "Светлая");
        public static string MenuHiddenApps => T("Hidden apps", "Apps escondidos", "Apps ocultas", "Скрытые приложения");
        public static string HintHiddenApps => T("These apps show no microphone, camera or screen dot. Tap + to hide one, ✕ to bring it back",
                                    "Esses apps não mostram ponto de microfone, câmera ou tela. Toque em + para esconder, ✕ para voltar",
                                    "Estas apps no muestran punto de micrófono, cámara o pantalla. Toca + para ocultar, ✕ para volver",
                                    "Для этих приложений нет точки микрофона, камеры или экрана. + скрыть, ✕ вернуть");
        public static string SettingsSearch => T("Search settings", "Buscar ajuste", "Buscar ajuste", "Поиск настроек");
        public static string MenuIgnoreApp(string app) => T("No dot for " + app, "Sem ponto para " + app, "Sin punto para " + app, "Без точки для " + app);
        public static string HintIgnoreApps => T("Apps that used the microphone, camera or screen. Turn one on to hide its dot",
                                    "Apps que usaram microfone, câmera ou tela. Ligue um para esconder o ponto dele",
                                    "Apps que usaron micrófono, cámara o pantalla. Activa una para ocultar su punto",
                                    "Приложения, использовавшие микрофон, камеру или экран. Включите, чтобы скрыть точку");
        public static string GroupDiscord => T("Discord (muted and deafened)", "Discord (mudo e ensurdecido)", "Discord (silenciado y ensordecido)", "Discord (микрофон и звук выключены)");
        public static string MenuDiscord => T("Show when I am muted in Discord", "Mostrar quando eu estou mudo no Discord", "Mostrar cuando estoy silenciado en Discord", "Показывать, когда я отключён в Discord");
        public static string HintDiscord => T("Experimental. Crossed microphone or headphones beside the island. Needs your own Discord app: see the guide below",
                                    "Experimental. Microfone ou fone cortado ao lado da ilha. Precisa de um app seu no Discord: veja o guia abaixo",
                                    "Experimental. Micrófono o auriculares tachados junto a la isla. Necesita una app tuya en Discord: mira la guía",
                                    "Экспериментально. Перечёркнутый микрофон или наушники рядом с островом. Нужно своё приложение Discord: см. руководство");
        public static string DiscordClientIdLabel => T("Application ID (Client ID)", "ID do aplicativo (Client ID)", "ID de la aplicación (Client ID)", "ID приложения (Client ID)");
        public static string DiscordClientSecretLabel => T("Client Secret (kept encrypted)", "Client Secret (guardado criptografado)", "Client Secret (guardado cifrado)", "Client Secret (хранится в зашифрованном виде)");
        public static string DiscordGuide => T("How to set it up, step by step", "Como configurar, passo a passo", "Cómo configurarlo, paso a paso", "Как настроить, шаг за шагом");
        public static string DiscordStatus(DiscordService.State state, string detail)
        {
            switch (state)
            {
                case DiscordService.State.NeedsSetup: return T("Fill in the Client ID and the Client Secret.", "Preencha o Client ID e o Client Secret.", "Rellena el Client ID y el Client Secret.", "Заполните Client ID и Client Secret.");
                case DiscordService.State.WaitingForDiscord: return T("Waiting for Discord to open.", "Esperando o Discord abrir.", "Esperando a que Discord se abra.", "Ожидание запуска Discord.");
                case DiscordService.State.Approve: return T("Approve the request in the Discord window.", "Aprove o pedido na janela do Discord.", "Aprueba la petición en la ventana de Discord.", "Одобрите запрос в окне Discord.");
                case DiscordService.State.Connected: return T("Connected to Discord.", "Conectado ao Discord.", "Conectado a Discord.", "Подключено к Discord.");
                case DiscordService.State.Refused:
                    return T("Discord did not accept it", "O Discord não aceitou", "Discord no lo aceptó", "Discord не принял") + (string.IsNullOrEmpty(detail) ? "" : ": " + detail) +
                           T(". Check the ID, the secret and that you are a tester of the app.", ". Confira o ID, o secret e se você é tester do app.", ". Comprueba el ID, el secret y que eres tester de la app.", ". Проверьте ID, secret и что вы тестер приложения.");
                case DiscordService.State.Failed: return T("Could not connect. Trying again.", "Não consegui conectar. Tentando de novo.", "No pude conectar. Reintentando.", "Не удалось подключиться. Повтор.");
                default: return "";
            }
        }
        public static string MenuIdleStyle => T("When nothing is happening", "Quando nada está acontecendo", "Cuando no pasa nada", "Когда ничего не происходит");
        public static string IdlePill => T("Small pill", "Pílula pequena", "Píldora pequeña", "Маленькая капсула");
        public static string IdleLine => T("Thin line", "Linha fina", "Línea fina", "Тонкая линия");
        public static string MenuMonitorKeeps => T("Keep the monitor in sight", "Manter o monitor à vista", "Mantener el monitor a la vista", "Не закрывать монитор");
        public static string HintMonitorKeeps => T("Music, Claude and others become a small bubble beside the monitor",
                                    "Música, Claude e outros viram uma bolinha ao lado do monitor",
                                    "La música, Claude y otros pasan a ser una burbuja junto al monitor",
                                    "Музыка, Claude и другое становятся пузырём рядом с монитором");
        public static string GroupMore => T("Games, OBS and more", "Jogos, OBS e mais", "Juegos, OBS y más", "Игры, OBS и другое");
        public static string MenuFootball => T("Football score", "Placar de futebol", "Marcador de fútbol", "Счёт матча");
        public static string HintFootball => T("Live score of your team, from ESPN's public scoreboard. Asks the internet; your team's name is not sent",
                                    "Placar ao vivo do seu time, do placar público da ESPN. Consulta a internet; o nome do time não é enviado",
                                    "Marcador en vivo de tu equipo, del marcador público de ESPN. Consulta internet; el nombre del equipo no se envía",
                                    "Счёт вашей команды из публичного табло ESPN. Обращается к интернету; название команды не отправляется");
        public static string FootballTeamLabel => T("Team (name or abbreviation)", "Time (nome ou sigla)", "Equipo (nombre o sigla)", "Команда (название или код)");
        public static string FootballLeaguesLabel => T("Leagues (ESPN codes, e.g. bra.1, eng.1)", "Campeonatos (códigos da ESPN, ex.: bra.1, eng.1)", "Ligas (códigos de ESPN, p. ej. bra.1, eng.1)", "Лиги (коды ESPN, напр. bra.1, eng.1)");
        public static string FootballGoal => T("GOAL!", "GOL!", "¡GOL!", "ГОЛ!");
        public static string FootballFinal => T("Full time", "Fim de jogo", "Final", "Матч окончен");
        public static string MenuCloudflare => T("Cloudflare builds", "Builds da Cloudflare", "Builds de Cloudflare", "Сборки Cloudflare");
        public static string HintCloudflare => T("Tells you when the build of your Cloudflare site starts, finishes or fails. It only reads, with a read-only token that stays encrypted on this PC",
                                    "Avisa quando a build do seu site na Cloudflare começa, termina ou falha. Só lê, com um token somente de leitura que fica criptografado neste PC",
                                    "Avisa cuando la build de tu sitio en Cloudflare empieza, termina o falla. Solo lee, con un token de solo lectura que queda cifrado en este PC",
                                    "Сообщает, когда сборка вашего сайта на Cloudflare начинается, заканчивается или падает. Только чтение, токен только для чтения хранится на этом ПК в зашифрованном виде");
        public static string CloudflareNotifyStart => T("Warn when a Cloudflare build starts",
                                    "Avisar quando uma build da Cloudflare começar",
                                    "Avisar cuando empiece una build de Cloudflare",
                                    "Сообщать о начале сборки Cloudflare");
        public static string CloudflareNotifyDone => T("Warn when a Cloudflare build finishes",
                                    "Avisar quando uma build da Cloudflare terminar",
                                    "Avisar cuando termine una build de Cloudflare",
                                    "Сообщать об окончании сборки Cloudflare");
        public static string CloudflareNotifyFail => T("Warn when a Cloudflare build fails",
                                    "Avisar quando uma build da Cloudflare falhar",
                                    "Avisar cuando falle una build de Cloudflare",
                                    "Сообщать об ошибке сборки Cloudflare");
        public static string CloudflareDotLabel => T("Pulsing activity while a Cloudflare build runs",
                                    "Atividade pulsando enquanto uma build da Cloudflare roda",
                                    "Actividad pulsante mientras corre una build de Cloudflare",
                                    "Пульсирующая активность во время сборки Cloudflare");
        public static string CloudflareTest => T("Test the Cloudflare connection", "Testar a conexão com a Cloudflare", "Probar la conexión con Cloudflare", "Проверить подключение к Cloudflare");
        public static string CloudflareTesting => T("Testing\u2026", "Testando\u2026", "Probando\u2026", "Проверка\u2026");
        public static string CloudflareTestResult(int code)
        {
            switch (code)
            {
                case 0: return T("Works: Cloudflare answered with your site's builds.", "Funcionou: a Cloudflare respondeu com as builds do seu site.", "Funciona: Cloudflare respondió con las builds de tu sitio.", "Работает: Cloudflare ответила сборками вашего сайта.");
                case -2: return T("Fill in the Account ID (32 characters), the name and the token first.", "Preencha antes o ID da conta (32 caracteres), o nome e o token.", "Rellena antes el ID de la cuenta (32 caracteres), el nombre y el token.", "Сначала заполните ID аккаунта (32 символа), имя и токен.");
                case 401: return T("The token is not valid. Create it again and paste it here.", "O token não é válido. Crie de novo e cole aqui.", "El token no es válido. Créalo de nuevo y pégalo aquí.", "Токен недействителен. Создайте заново и вставьте сюда.");
                case 403: return T("The token lacks a permission. Check step 4. If you used Read on Workers Builds Configuration and it still fails, try Edit: Cloudflare's documentation lists Edit for that API (the island only reads).", "O token não tem uma permissão. Confira o passo 4. Se usou Read em Workers Builds Configuration e ainda falha, tente Edit: a documentação da Cloudflare lista Edit para essa API (a ilha só lê).", "El token no tiene un permiso. Revisa el paso 4. Si usaste Read en Workers Builds Configuration y aún falla, prueba Edit: la documentación de Cloudflare indica Edit para esa API (la isla solo lee).", "У токена не хватает права. Проверьте шаг 4. Если Read для Workers Builds Configuration не помогает, попробуйте Edit: в документации Cloudflare для этого API указан Edit (остров только читает).");
                case 404: return T("Not found: check the Account ID, the name, and whether it is Workers or Pages.", "Não encontrado: confira o ID da conta, o nome e se é Workers ou Pages.", "No encontrado: revisa el ID de la cuenta, el nombre y si es Workers o Pages.", "Не найдено: проверьте ID аккаунта, имя и выбор Workers или Pages.");
                default: return T("Could not reach Cloudflare. Check your internet and try again.", "Não consegui falar com a Cloudflare. Confira a internet e tente de novo.", "No pude conectar con Cloudflare. Revisa internet y vuelve a intentar.", "Не удалось связаться с Cloudflare. Проверьте интернет и повторите.");
            }
        }
        public static string CloudflareKindLabel => T("1 · Where your site runs",
                                    "1 · Onde seu site roda",
                                    "1 · Dónde corre tu sitio",
                                    "1 · Где работает сайт");
        public static string CloudflareKindHint => T("Workers or Pages, as in the Cloudflare dashboard",
                                    "Workers ou Pages, como aparece no painel da Cloudflare",
                                    "Workers o Pages, como aparece en el panel de Cloudflare",
                                    "Workers или Pages, как в панели Cloudflare");
        public static string CloudflareAccountLabel => T("2 · Account ID",
                                    "2 · ID da conta",
                                    "2 · ID de la cuenta",
                                    "2 · ID аккаунта");
        public static string CloudflareAccountHint => T("Dashboard, Workers & Pages: on the right side of the page. 32 letters and numbers",
                                    "Painel, Workers & Pages: no lado direito da página. 32 letras e números",
                                    "Panel, Workers & Pages: a la derecha de la página. 32 letras y números",
                                    "Панель, Workers & Pages: справа на странице. 32 буквы и цифры");
        public static string CloudflareProjectLabel => T("3 · Worker or Pages project name",
                                    "3 · Nome do Worker ou do projeto Pages",
                                    "3 · Nombre del Worker o del proyecto Pages",
                                    "3 · Имя Worker или проекта Pages");
        public static string CloudflareProjectHint => T("The name in the Workers & Pages list, exactly as written there",
                                    "O nome na lista de Workers & Pages, igual ao que está escrito lá",
                                    "El nombre en la lista de Workers & Pages, tal como está escrito",
                                    "Имя в списке Workers & Pages, точно как там написано");
        public static string CloudflareTokenLabel => T("4 · Create a read-only token",
                                    "4 · Crie um token somente de leitura",
                                    "4 · Crea un token de solo lectura",
                                    "4 · Создайте токен только для чтения");
        public static string CloudflareTokenHint(bool pages)
        {
            return pages
                ? T("Open the page below, Create Token, Create Custom Token. Read only: it cannot change your site. Permission:\nAccount > Cloudflare Pages > Read",
                    "Abra a página abaixo, Create Token, Create Custom Token. Só leitura: não altera seu site. Permissão:\nAccount > Cloudflare Pages > Read",
                    "Abre la página de abajo, Create Token, Create Custom Token. Solo lectura: no cambia tu sitio. Permiso:\nAccount > Cloudflare Pages > Read",
                    "Откройте страницу ниже, Create Token, Create Custom Token. Только чтение: сайт не изменить. Право:\nAccount > Cloudflare Pages > Read")
                : T("Open the page below, Create Token, Create Custom Token. Read only: it cannot change your site. Permissions:\nAccount > Workers Builds Configuration > Read\nAccount > Workers Scripts > Read",
                    "Abra a página abaixo, Create Token, Create Custom Token. Só leitura: não altera seu site. Permissões:\nAccount > Workers Builds Configuration > Read\nAccount > Workers Scripts > Read",
                    "Abre la página de abajo, Create Token, Create Custom Token. Solo lectura: no cambia tu sitio. Permisos:\nAccount > Workers Builds Configuration > Read\nAccount > Workers Scripts > Read",
                    "Откройте страницу ниже, Create Token, Create Custom Token. Только чтение: сайт не изменить. Права:\nAccount > Workers Builds Configuration > Read\nAccount > Workers Scripts > Read");
        }
        public static string CloudflareTokenPage => T("Open the tokens page",
                                    "Abrir a página de tokens",
                                    "Abrir la página de tokens",
                                    "Открыть страницу токенов");
        public static string CloudflareTokenField => T("Paste the token here",
                                    "Cole o token aqui",
                                    "Pega el token aquí",
                                    "Вставьте токен сюда");
        public static string CloudflareTokenFieldHint => T("Shown only once by Cloudflare. It is kept encrypted on this PC",
                                    "A Cloudflare mostra só uma vez. Fica criptografado neste PC",
                                    "Cloudflare lo muestra una sola vez. Queda cifrado en este PC",
                                    "Cloudflare показывает его один раз. Хранится на этом ПК в зашифрованном виде");
        public static string CloudflareGuide => T("Full guide",
                                    "Guia completo",
                                    "Guía completa",
                                    "Полное руководство");
        public static string CloudflareForget => T("Forget the Cloudflare data", "Esquecer os dados da Cloudflare", "Olvidar los datos de Cloudflare", "Забыть данные Cloudflare");
        public static string CloudflareBuilding => T("Building\u2026", "Construindo\u2026", "Construyendo\u2026", "Сборка\u2026");
        public static string CloudflareBuildingFor(string time) => T("Building for " + time, "Construindo há " + time, "Construyendo hace " + time, "Сборка идёт " + time);
        public static string CloudflareBuildDoneIn(string time) => T("Build finished in " + time, "Build pronta em " + time, "Build lista en " + time, "Сборка готова за " + time);
        public static string CloudflareBuildStarted => T("Build started", "Build iniciada", "Build iniciada", "Сборка началась");
        public static string CloudflareBuildDone => T("Build finished", "Build pronta", "Build lista", "Сборка готова");
        public static string CloudflareBuildFailed => T("Build failed", "Build falhou", "La build falló", "Сборка не удалась");
        public static string CloudflareRejected => T("Cloudflare refused the request", "A Cloudflare recusou o pedido", "Cloudflare rechazó la solicitud", "Cloudflare отклонила запрос");
        public static string CloudflareRejectedHint(int code)
        {
            return code == 404
                ? T("Account ID or project name not found. Check them in Settings", "ID da conta ou nome do projeto não encontrado. Confira nas configurações", "ID de cuenta o nombre del proyecto no encontrado. Revísalos en Ajustes", "ID аккаунта или имя проекта не найдены. Проверьте в настройках")
                : T("The token is invalid or lacks permission. Check it in Settings", "O token é inválido ou sem permissão. Confira nas configurações", "El token no es válido o no tiene permiso. Revísalo en Ajustes", "Токен недействителен или без прав. Проверьте в настройках");
        }
        public static string MenuObs => T("Screen recording", "Gravação de tela", "Grabación de pantalla", "Запись экрана");
        public static string HintObs => T("Shows OBS or the Windows Game Bar (Win+Alt+R) recording, and for how long", "Mostra o OBS ou o Game Bar do Windows (Win+Alt+R) gravando, e há quanto tempo", "Muestra OBS o la Game Bar de Windows (Win+Alt+R) grabando, y desde cuándo", "Показывает запись OBS или игровой панели Windows (Win+Alt+R) и её длительность");
        public static string ObsRecording => T("Recording", "Gravando", "Grabando", "Запись");
        public static string ObsStreaming => T("Live", "Ao vivo", "En directo", "Эфир");
        public static string MenuWindowsUpdate => T("Windows Update", "Windows Update", "Windows Update", "Windows Update");
        public static string HintWindowsUpdate => T("Shows when Windows installs updates and when a restart is needed", "Mostra quando o Windows instala atualizações e quando precisa reiniciar", "Muestra cuándo Windows instala actualizaciones y cuándo hay que reiniciar", "Показывает установку обновлений Windows и необходимость перезагрузки");
        public static string WuInstalling => T("Installing updates", "Instalando atualizações", "Instalando actualizaciones", "Установка обновлений");
        public static string WuReboot => T("Restart to finish", "Reiniciar para concluir", "Reiniciar para terminar", "Перезагрузите для завершения");
        public static string MenuAlwaysThin => T("Thin line always", "Linha fina sempre", "Línea fina siempre", "Всегда тонкая линия");
        public static string HintAlwaysThin => T("A thin line when collapsed; hover to open", "Recolhida, vira uma linha fina; passe o mouse para abrir", "Recogida, es una línea fina; pasa el ratón para abrir", "В свёрнутом виде — тонкая линия; наведите мышь");
        public static string ModeEssentials => T("Essentials", "Essenciais", "Esenciales", "Основное");
        public static string ModeAdvanced => T("Advanced", "Avançado", "Avanzado", "Расширенные");
        public static string SectionEssentials => T("Essentials", "Essenciais", "Esenciales", "Основное");
        public static string MoreSettings => T("More settings", "Mais ajustes", "Más ajustes", "Больше настроек");
        public static string WelcomeTitle => T("Welcome", "Boas-vindas", "Bienvenido", "Добро пожаловать");
        public static string WelcomeLookTitle => T("How should the island look?", "Como a ilha deve ficar?", "¿Cómo debe verse la isla?", "Как должен выглядеть остров?");
        public static string WelcomeChangeLater => T("You can change everything later in Settings.", "Você pode mudar tudo depois em Ajustes.", "Puedes cambiarlo todo después en Ajustes.", "Всё можно изменить позже в настройках.");
        public static string LookIdleLine => T("Thin line when idle", "Linha fina quando parada", "Línea fina en reposo", "Тонкая линия в покое");
        public static string LookIdleLineHint => T("A pill with the activity when something happens", "Uma pílula com a atividade quando algo acontece", "Una píldora con la actividad cuando algo pasa", "Капсула с активностью, когда что-то происходит");
        public static string LookAlwaysLine => T("Always a thin line", "Sempre uma linha fina", "Siempre una línea fina", "Всегда тонкая линия");
        public static string LookAlwaysLineHint => T("Even with activities; hover to open", "Mesmo com atividades; passe o mouse para abrir", "Incluso con actividades; pasa el ratón para abrir", "Даже с активностями; наведите мышь, чтобы открыть");
        public static string LookPill => T("Pill", "Pílula", "Píldora", "Капсула");
        public static string LookPillHint => T("A small pill when idle", "Uma pílula pequena quando parada", "Una píldora pequeña en reposo", "Маленькая капсула в покое");
        public static string WelcomeShowTitle => T("What should it show?", "O que ela deve mostrar?", "¿Qué debe mostrar?", "Что показывать?");
        public static string WelcomeDoneTitle => T("All set", "Tudo pronto", "Todo listo", "Всё готово");
        public static string WelcomeDoneText => T("Everything you chose can be changed in Settings: click the island's icon in the tray, or its right-click menu.",
                                    "Tudo o que você escolheu pode ser mudado em Ajustes: clique no ícone da ilha na bandeja, ou no menu do botão direito.",
                                    "Todo lo que elegiste se puede cambiar en Ajustes: haz clic en el icono de la isla en la bandeja, o en su menú contextual.",
                                    "Всё выбранное можно изменить в настройках: нажмите значок острова в трее или его контекстное меню.");
        public static string WelcomeContinue => T("Continue", "Continuar", "Continuar", "Продолжить");
        public static string WelcomeBack => T("Back", "Voltar", "Atrás", "Назад");
        public static string WelcomeSkip => T("Skip", "Pular", "Omitir", "Пропустить");
        public static string WelcomeFinish => T("Finish", "Concluir", "Terminar", "Готово");
        public static string GroupThinLine => T("Collapsed island (thin line)", "Ilha recolhida (linha fina)", "Isla recogida (línea fina)", "Свёрнутый остров (тонкая линия)");
        public static string GroupMonitor => T("System monitor", "Monitor do sistema", "Monitor del sistema", "Монитор системы");
        public static string MenuMinimalPosition => T("Song position on the line", "Posição da música na linha", "Posición de la canción en la línea", "Позиция трека на линии");
        public static string MenuMaxActivities => T("Activities become the line too", "Atividades também viram a linha", "Las actividades también son la línea", "Активности тоже становятся линией");
        public static string HintMaxActivities => T("With a maximized window, music and others stay a thin line; hover to see them",
                                    "Com janela maximizada, música e outras ficam numa linha fina; passe o mouse para ver",
                                    "Con ventana maximizada, la música y otras quedan en una línea fina; pasa el ratón para verlas",
                                    "С развёрнутым окном музыка и другое остаются тонкой линией; наведите мышь, чтобы увидеть");
        public static string MenuMaximized => T("With a maximized window in front", "Com uma janela maximizada na frente", "Con una ventana maximizada delante", "Если впереди развёрнутое окно");
        public static string HintMaximized => T("A thin line stays out of the way of tab strips. Hidden suits games that fill the screen",
                                    "A linha fina sai do caminho das abas. Escondida serve para jogos que ocupam a tela",
                                    "La línea fina no estorba las pestañas. Oculta sirve para juegos que llenan la pantalla",
                                    "Тонкая линия не мешает вкладкам. «Скрыт» подходит для игр на весь экран");
        public static string MaxThin => T("Thin line", "Linha fina", "Línea fina", "Тонкая линия");
        public static string MaxNormal => T("Normal", "Normal", "Normal", "Обычный");
        public static string MaxHidden => T("Hidden", "Escondida", "Oculta", "Скрыт");
        public static string DiscordForget => T("Forget the Discord data", "Esquecer os dados do Discord", "Olvidar los datos de Discord", "Забыть данные Discord");
        public static string MenuSteam => T("Steam downloads", "Downloads da Steam", "Descargas de Steam", "Загрузки Steam");
        public static string HintSteam => T("Progress of Steam downloads and updates. Nothing is sent anywhere",
                                    "Progresso dos downloads e atualizações da Steam. Nada é enviado para fora",
                                    "Progreso de las descargas y actualizaciones de Steam. No se envía nada fuera",
                                    "Ход загрузок и обновлений Steam. Ничего не отправляется");
        public static string SteamDone => T("Done", "Concluído", "Terminado", "Готово");
        public static string SteamPreparing => T("Installing", "Instalando", "Instalando", "Установка");
        public static string MenuScreenShare => T("Screen sharing (blue dot)", "Compartilhamento de tela (ponto azul)", "Compartir pantalla (punto azul)", "Показ экрана (синяя точка)");
        public static string HintScreenShare => T("A blue dot while an app shares the screen. Only apps that tell Windows are seen (Discord does, most browsers do not)",
                                    "Um ponto azul enquanto um app compartilha a tela. Só vale para apps que avisam o Windows (o Discord sim, a maioria dos navegadores não)",
                                    "Un punto azul mientras una app comparte la pantalla. Solo apps que avisan a Windows (Discord sí, la mayoría de navegadores no)",
                                    "Синяя точка, пока приложение показывает экран. Только для приложений, сообщающих об этом Windows (Discord да, браузеры чаще нет)");
        public static string OpenClaude => T("Open Claude", "Abrir o Claude", "Abrir Claude", "Открыть Claude");
        public static string MenuUninstall => T("Uninstall Windows Island", "Desinstalar o Windows Island", "Desinstalar Windows Island", "Удалить Windows Island");
        public static string ReopenedAfterFailure => T("It stopped and reopened. Settings, System, has a report to copy.", "Parou e reabriu. Em Ajustes, Sistema, há um relatório para copiar.", "Se detuvo y se reabrió. En Ajustes, Sistema, hay un informe para copiar.", "Остановилось и открылось снова. В настройках, Система, есть отчёт для копирования.");
        public static string DiagCopy => T("Copy report for a problem", "Copiar relatório de um problema", "Copiar informe de un problema", "Скопировать отчёт о проблеме");
        public static string DiagCopied => T("Report copied: paste it in the page", "Relatório copiado: cole na página", "Informe copiado: pégalo en la página", "Отчёт скопирован: вставьте на странице");
        public static string DiagReport => T("Report a problem", "Relatar problema", "Informar un problema", "Сообщить о проблеме");
        public static string DiagHint => T("Nothing is sent: the report only stays on this PC until you paste it. No names or keys", "Nada é enviado: o relatório só fica neste PC até você colar. Sem nomes nem chaves", "No se envía nada: el informe solo queda en este PC hasta que lo pegues. Sin nombres ni claves", "Ничего не отправляется: отчёт остаётся на этом ПК, пока вы его не вставите. Без имён и ключей");
        public static string MenuOpenSettings => T("Open settings file", "Abrir arquivo de configurações", "Abrir archivo de configuración", "Открыть файл настроек");
        public static string MenuClose => T("Close", "Fechar", "Cerrar", "Закрыть");
        public static string MenuQuietIsland => T("Do not disturb (island)", "Não perturbe (ilha)", "No molestar (isla)", "Не беспокоить (остров)");
        public static string UpdateAskTitle(string version) => T("Update " + version, "Atualização " + version, "Actualización " + version, "Обновление " + version);
        public static string UpdateAskBody => T("Available · restarts after", "Disponível · reinicia depois", "Disponible · se reinicia después", "Доступно · потом перезапуск");
        // Short forms for the narrow update button in Essentials
        public static string UpdateIdleShort => T("Updates", "Atualizações", "Actualizaciones", "Обновления");
        public static string UpdateCheckingShort => T("Searching…", "Procurando…", "Buscando…", "Поиск…");
        public static string UpdateDownloadingShort => T("Downloading…", "Baixando…", "Descargando…", "Загрузка…");
        public static string UpToDateShort => T("Up to date", "Atualizado", "Al día", "Актуально");
        public static string UpdateFailedShort => T("Could not check", "Falha ao procurar", "Error al buscar", "Не удалось");
        public static string UpdateAskButton => T("Download", "Baixar", "Descargar", "Скачать");
        public static string MenuQuit => T("Quit", "Sair", "Salir", "Выход");
        public static string MenuTimer => T("Timer", "Timer", "Temporizador", "Таймер");
        public static string MenuTimerMinutes(int minutes) => minutes < 60 ? minutes + " " + T("min", "min", "min", "мин") : (minutes / 60) + " " + T("h", "h", "h", "ч");
        public static string MenuStopwatch => T("Stopwatch", "Cronômetro", "Cronómetro", "Секундомер");
        public static string MenuStopTimer => T("Stop", "Parar", "Detener", "Стоп");
        public static string RingColorLabel => T("Usage ring color", "Cor dos anéis de uso", "Color de los anillos de uso", "Цвет колец лимитов");
        public static string ColorBlue => T("Blue", "Azul", "Azul", "Синий");
        public static string ColorGreen => T("Green", "Verde", "Verde", "Зелёный");
        public static string ColorPurple => T("Purple", "Roxo", "Morado", "Фиолетовый");
        public static string TimerStart => T("Start", "Iniciar", "Iniciar", "Старт");
        public static string TimerPause => T("Pause", "Pausar", "Pausar", "Пауза");
        public static string TimerResume => T("Resume", "Continuar", "Continuar", "Продолжить");
        public static string TimerPaused => T("Paused", "Pausado", "En pausa", "На паузе");
        public static string TimerPickLength => T("Set a length", "Escolha a duração", "Elige la duración", "Выберите время");
        public static string TimerFinished => T("Timer finished", "Timer terminou", "El temporizador terminó", "Таймер завершён");
        public static string MenuPomodoro => T("Pomodoro", "Pomodoro", "Pomodoro", "Помодоро");
        public static string PhaseName(TimerService.Phase phase) => phase == TimerService.Phase.Focus ? T("Focus", "Foco", "Enfoque", "Фокус")
            : phase == TimerService.Phase.Break ? T("Break", "Pausa", "Pausa", "Перерыв") : T("Long break", "Pausa longa", "Pausa larga", "Долгий перерыв");
        public static string PomodoroCycle(int cycle, int of) => T("cycle " + cycle + " of " + of, "ciclo " + cycle + " de " + of, "ciclo " + cycle + " de " + of, "цикл " + cycle + " из " + of);
        public static string PomodoroBreakBanner => T("Time for a break", "Hora da pausa", "Hora de descansar", "Пора отдохнуть");
        public static string PomodoroFocusBanner => T("Back to focus", "De volta ao foco", "De vuelta al enfoque", "Снова за работу");
        public static string GroupPomodoro => T("Pomodoro", "Pomodoro", "Pomodoro", "Помодоро");
        public static string PomodoroFocusLabel => T("Focus", "Foco", "Enfoque", "Фокус");
        public static string PomodoroBreakLabel => T("Short break", "Pausa curta", "Pausa corta", "Короткий перерыв");
        public static string PomodoroLongLabel => T("Long break", "Pausa longa", "Pausa larga", "Долгий перерыв");
        public static string TimerLabel => T("Timer", "Timer", "Temporizador", "Таймер");
        public static string StopwatchLabel => T("Stopwatch", "Cronômetro", "Cronómetro", "Секундомер");
        public static string MenuPrivacyDots => T("Microphone and camera dots", "Pontos de microfone e câmera", "Puntos de micrófono y cámara", "Точки микрофона и камеры");
        public static string HintPrivacyDots => T("Orange when the microphone is in use, green for the camera",
                                                  "Laranja com o microfone em uso, verde com a câmera",
                                                  "Naranja con el micrófono en uso, verde con la cámara",
                                                  "Оранжевая, пока используется микрофон, зелёная для камеры");
        public static string MenuPrivacyNames => T("App name when recording starts", "Nome do app ao começar a gravar", "Nombre de la app al empezar a grabar", "Название приложения при начале записи");
        public static string HintPrivacyNames => T("Hover the dots to see the app. Choose how long its name also shows by itself",
                                    "Passe o mouse nos pontos para ver o app. Escolha por quanto tempo o nome também aparece sozinho",
                                    "Pasa el ratón por los puntos para ver la app. Elige cuánto tiempo su nombre aparece solo",
                                    "Наведите мышь на точки, чтобы увидеть приложение. Выберите, как долго имя показывается само");
        public static string Off => T("Off", "Desligado", "Desactivado", "Выкл");
        public static string GroupPrivacy => T("Privacy (microphone and camera)", "Privacidade (microfone e câmera)", "Privacidad (micrófono y cámara)", "Конфиденциальность (микрофон и камера)");
        public static string GroupBattery => T("Battery", "Bateria", "Batería", "Батарея");
        public static string GroupAlerts => T("System alerts", "Avisos do sistema", "Avisos del sistema", "Системные уведомления");
        public static string GroupLevels => T("Volume and brightness", "Volume e brilho", "Volumen y brillo", "Громкость и яркость");
        public static string GroupTimes => T("Times", "Tempos", "Tiempos", "Время");
        public static string GroupSizePos => T("Size and position", "Tamanho e posição", "Tamaño y posición", "Размер и положение");
        public static string GroupApiMore => T("Token, guide and browser extension", "Token, guia e extensão do navegador", "Token, guía y extensión del navegador", "Токен, руководство и расширение браузера");
        public static string LimitFiveHour => T("5-hour limit", "Limite de 5 horas", "Límite de 5 horas", "Лимит 5 часов");
        public static string LimitWeekly => T("Weekly limit", "Limite semanal", "Límite semanal", "Недельный лимит");
        public static string LimitReachedTitle => T("Limit reached", "Limite atingido", "Límite alcanzado", "Лимит исчерпан");
        public static string WindowFiveHour => T("5 hours", "5 horas", "5 horas", "5 часов");
        public static string WindowWeekly => T("Weekly", "Semanal", "Semanal", "Недельный");
        public static string MenuLimitAlerts => T("Limit alerts", "Avisos de limite", "Avisos de límite", "Оповещения о лимитах");
        public static string HintLimitAlerts => T("Warns when the 5-hour or weekly limit reaches 75%, 90% and 100%, and when it renews",
                                                  "Avisa quando o limite de 5 horas ou o semanal chega a 75%, 90% e 100%, e quando renova",
                                                  "Avisa cuando el límite de 5 horas o el semanal llega al 75%, 90% y 100%, y cuando se renueva",
                                                  "Сообщает, когда лимит за 5 часов или недельный достигает 75%, 90% и 100%, и когда он обновляется");
        public static string MenuLimitForecast => T("Limit forecast", "Previsão do limite", "Previsión del límite", "Прогноз лимита");
        public static string HintLimitForecast => T("Warns once when, at the current pace, the 5-hour or weekly limit would run out before it renews",
                                                    "Avisa uma vez quando, no ritmo atual, o limite de 5 horas ou o semanal acabaria antes de renovar",
                                                    "Avisa una vez cuando, al ritmo actual, el límite de 5 horas o el semanal se agotaría antes de renovarse",
                                                    "Предупреждает один раз, если при текущем темпе лимит за 5 часов или недельный закончится до обновления");
        public static string MenuDaySummary => T("Summary of the day", "Resumo do dia", "Resumen del día", "Итоги дня");
        public static string HintDaySummary => T("On the Claude page: today's sessions and how long Claude worked",
                                                 "Na página do Claude: as sessões de hoje e quanto tempo o Claude trabalhou",
                                                 "En la página de Claude: las sesiones de hoy y cuánto tiempo trabajó Claude",
                                                 "На странице Claude: сессии за сегодня и сколько времени Claude работал");

        // "At this pace, the 5-hour limit runs out at 22:13", in two parts for the banner (title, then the rest)
        public static string ForecastPace => T("At this pace", "No ritmo atual", "Al ritmo actual", "В таком темпе");

        public static string ForecastFiveHourEnds(DateTime when)
        {
            string time = when.ToString("HH:mm", Culture);
            return T("the 5-hour limit runs out at " + time,
                     "o limite de 5h acaba às " + time,
                     "el límite de 5 h se agota a las " + time,
                     "лимит 5 ч закончится в " + time);
        }

        public static string ForecastWeeklyEnds(DateTime when)
        {
            string time = when.ToString("ddd HH:mm", Culture);
            return T("the weekly limit runs out " + time,
                     "o limite semanal acaba " + time,
                     "el límite semanal se agota el " + time,
                     "недельный лимит закончится: " + time);
        }

        public static string ForecastFiveHour(DateTime when) => ForecastPace + ", " + ForecastFiveHourEnds(when);
        public static string ForecastWeekly(DateTime when) => ForecastPace + ", " + ForecastWeeklyEnds(when);

        // "Today: 4 sessions · 2h 15min working"
        public static string DaySummary(int sessions, TimeSpan worked)
        {
            int hours = (int)worked.TotalHours, minutes = worked.Minutes;
            string time;
            if (lang == "ru") time = hours > 0 ? (minutes > 0 ? hours + " ч " + minutes + " мин" : hours + " ч") : minutes + " мин";
            else time = hours > 0 ? (minutes > 0 ? hours + "h " + minutes + "min" : hours + "h") : minutes + "min";
            switch (lang)
            {
                case "pt": return "Hoje: " + (sessions == 1 ? "1 sessão" : sessions + " sessões") + " · " + time + " trabalhando";
                case "es": return "Hoy: " + (sessions == 1 ? "1 sesión" : sessions + " sesiones") + " · " + time + " trabajando";
                case "ru":
                    int last = sessions % 10, tens = sessions % 100;
                    string word = last == 1 && tens != 11 ? "сессия" : last >= 2 && last <= 4 && (tens < 12 || tens > 14) ? "сессии" : "сессий";
                    return "Сегодня: " + sessions + " " + word + " · " + time + " в работе";
                default: return "Today: " + (sessions == 1 ? "1 session" : sessions + " sessions") + " · " + time + " working";
            }
        }

        public static string LimitReached(string window) => T(window + " reached", window + " atingido", window + " alcanzado", window + ": достигнут");
        public static string LimitRenewed(string window) => T(window + " renewed", window + " renovado", window + " renovado", window + ": обновлён");
        public static string LimitFull => T("Your full limit is available again", "Seu limite está cheio de novo", "Tu límite está completo otra vez", "Лимит снова полный");
        public static string SectionPages => T("Pages", "Páginas", "Páginas", "Страницы");
        public static string HintPages => T("The pages you can switch between when the island is open",
                                            "As páginas entre as quais você alterna com a ilha aberta",
                                            "Las páginas entre las que cambias con la isla abierta",
                                            "Страницы, между которыми можно переключаться, когда остров открыт");
        public static string PageMusicLabel => T("Music page", "Página de música", "Página de música", "Страница музыки");
        public static string PageClaudeLabel => T("Claude and Codex page", "Página do Claude e Codex", "Página de Claude y Codex", "Страница Claude и Codex");
        public static string PageQuickLabel => T("Shortcuts page", "Página de atalhos", "Página de atajos", "Страница быстрых действий");
        public static string QuickTitle => T("Shortcuts", "Atalhos", "Atajos", "Быстрые действия");
        public static string QuickMic => T("Microphone", "Microfone", "Micrófono", "Микрофон");
        public static string QuickMicMuted => T("Mic muted", "Mic mudo", "Mic en silencio", "Микрофон выкл.");
        public static string QuickSpeaker => T("Sound", "Som", "Sonido", "Звук");
        public static string QuickSpeakerMuted => T("Muted", "Mudo", "Silencio", "Без звука");
        public static string QuickShot => T("Capture", "Captura", "Captura", "Снимок");
        public static string QuickSoundSettings => T("Settings", "Ajustes", "Ajustes", "Настройки");
        public static string QuickVolume => T("Volume", "Volume", "Volumen", "Громкость");
        public static string PageTimerLabel => T("Timer page", "Página do timer", "Página del temporizador", "Страница таймера");
        public static string MenuDevices => T("Bluetooth and USB devices", "Dispositivos Bluetooth e USB", "Dispositivos Bluetooth y USB", "Устройства Bluetooth и USB");
        public static string HintDevices => T("A short note when headphones, drives and other devices connect or disconnect",
                                              "Um aviso curto quando fones, pendrives e outros dispositivos conectam ou desconectam",
                                              "Un aviso corto cuando se conectan o desconectan auriculares, unidades y otros dispositivos",
                                              "Короткое уведомление, когда наушники, диски и другие устройства подключаются или отключаются");
        public static string MenuNetworkAlerts => T("Network connection", "Conexão de rede", "Conexión de red", "Подключение к сети");
        public static string HintNetworkAlerts => T("A short note when the internet goes away or comes back",
                                                    "Um aviso curto quando a internet cai ou volta",
                                                    "Un aviso corto cuando se cae o vuelve internet",
                                                    "Короткое уведомление, когда интернет пропадает или возвращается");
        public static string DeviceConnected(string name) => string.Format(T("{0} connected", "{0} conectado", "{0} conectado", "{0}: подключено"), name);
        public static string DeviceDisconnected(string name) => string.Format(T("{0} disconnected", "{0} desconectado", "{0} desconectado", "{0}: отключено"), name);
        public static string NetworkOnline => T("Back online", "Internet de volta", "Conexión restablecida", "Интернет снова есть");
        public static string NetworkOffline => T("No internet", "Sem internet", "Sin internet", "Нет интернета");
        public static string MenuHotkey => T("Keyboard shortcut", "Atalho de teclado", "Atajo de teclado", "Сочетание клавиш");
        public static string HintHotkey => T("Opens and closes the island from anywhere. Off by default",
                                             "Abre e fecha a ilha de qualquer lugar. Desligado por padrão",
                                             "Abre y cierra la isla desde cualquier lugar. Desactivado por defecto",
                                             "Открывает и закрывает остров из любого места. По умолчанию выключено");
        public static string HotkeyChange => T("Change shortcut", "Mudar atalho", "Cambiar atajo", "Изменить сочетание");
        public static string HotkeyPress => T("Press the new keys… (Esc cancels)", "Aperte as novas teclas… (Esc cancela)", "Pulsa las nuevas teclas… (Esc cancela)", "Нажмите новые клавиши… (Esc — отмена)");
        public static string HotkeyTaken => T("Another program already uses this shortcut", "Outro programa já usa este atalho", "Otro programa ya usa este atajo", "Это сочетание уже занято другой программой");
        public static string MenuFocus => T("Do not disturb", "Não perturbe", "No molestar", "Не беспокоить");
        public static string HintFocus => T("A small moon on the island while Do not disturb or a focus session is on",
                                            "Uma luazinha na ilha enquanto o Não perturbe ou uma sessão de foco está ligada",
                                            "Una lunita en la isla mientras No molestar o una sesión de enfoque está activa",
                                            "Маленькая луна на острове, пока включён режим «Не беспокоить» или сеанс фокусировки");
        public static string FocusOn => T("Do not disturb on", "Não perturbe ligado", "No molestar activado", "«Не беспокоить» включён");
        public static string FocusOff => T("Do not disturb off", "Não perturbe desligado", "No molestar desactivado", "«Не беспокоить» выключен");
        public static string SectionApi => T("Scripts and apps", "Scripts e apps", "Scripts y apps", "Скрипты и приложения");
        public static string MenuApi => T("Local API", "API local", "API local", "Локальный API");
        public static string HintApi => T("Lets scripts and apps on this PC show activities and alerts in the island",
                                    "Deixa scripts e apps deste PC mostrarem atividades e avisos na ilha",
                                    "Permite que scripts y apps de este PC muestren actividades y avisos en la isla",
                                    "Позволяет скриптам и приложениям на этом ПК показывать активности и уведомления на острове");
        public static string ApiTokenLabel => T("Token for your own scripts", "Token para seus próprios scripts", "Token para tus propios scripts", "Токен для ваших скриптов");
        public static string ApiTokenHint => T("Only if you write your own script or app: send it in the header Authorization: Bearer <token>",
                                               "Só se você criar seu próprio script ou app: envie no cabeçalho Authorization: Bearer <token>",
                                               "Solo si creas tu propio script o app: envíalo en el encabezado Authorization: Bearer <token>",
                                               "Только если вы пишете свой скрипт или приложение: передавайте в заголовке Authorization: Bearer <token>");
        public static string ApiGuide => T("How to use the API (examples)", "Como usar a API (exemplos)", "Cómo usar la API (ejemplos)", "Как пользоваться API (примеры)");
        public static string ApiCopyToken => T("Copy token", "Copiar token", "Copiar token", "Скопировать токен");
        public static string ApiTokenCopied => T("Token copied", "Token copiado", "Token copiado", "Токен скопирован");
        public static string ApiNewToken => T("Make a new token", "Gerar um novo token", "Generar un token nuevo", "Создать новый токен");
        public static string ApiNewTokenDone => T("New token made. Apps using the old one must be updated", "Novo token gerado. Apps que usavam o antigo precisam ser atualizados", "Token nuevo generado. Las apps con el anterior deben actualizarse", "Токен создан. Приложения со старым токеном нужно обновить");
        public static string ExtInstall => T("Browser extension", "Extensão do navegador", "Extensión del navegador", "Расширение для браузера");
        public static string ExtHint => T("An extension to install in Chrome or Edge: site icons for web audio and the progress of downloads. Pick your browser", "Uma extensão para instalar no Chrome ou no Edge: ícones dos sites no áudio da web e o progresso dos downloads. Escolha seu navegador", "Una extensión para instalar en Chrome o Edge: iconos de sitios para el audio web y el progreso de las descargas. Elige tu navegador", "Расширение для Chrome или Edge: значки сайтов для веб-аудио и ход загрузок. Выберите браузер");
        public static string ExtSteps(string folder) => T("The folder path is copied. In the browser: 1) turn on Developer mode, 2) click Load unpacked, 3) paste the path (Ctrl+V) and confirm.",
                                                          "O caminho da pasta foi copiado. No navegador: 1) ligue o Modo do desenvolvedor (ou Modo de programador), 2) clique em Carregar sem compactação (ou Carregar descompactada), 3) cole o caminho (Ctrl+V) e confirme.",
                                                          "La ruta de la carpeta está copiada. En el navegador: 1) active el Modo desarrollador, 2) pulse Cargar descomprimida, 3) pegue la ruta (Ctrl+V) y confirma.",
                                                          "Путь к папке скопирован. В браузере: 1) включите режим разработчика, 2) нажмите «Загрузить распакованное», 3) вставьте путь (Ctrl+V) и подтвердите.");
        public static string ExtStepsNoCopy(string folder) => T("Could not copy the path, so its folder is open. In the browser: 1) turn on Developer mode, 2) click Load unpacked, 3) pick this folder: " + folder,
                                                               "Não consegui copiar o caminho, então a pasta foi aberta. No navegador: 1) ligue o Modo do desenvolvedor (ou Modo de programador), 2) clique em Carregar sem compactação (ou Carregar descompactada), 3) escolha esta pasta: " + folder,
                                                               "No pude copiar la ruta, así que la carpeta está abierta. En el navegador: 1) active el Modo desarrollador, 2) pulse Cargar descomprimida, 3) elige esta carpeta: " + folder,
                                                               "Не удалось скопировать путь, поэтому папка открыта. В браузере: 1) включите режим разработчика, 2) нажмите «Загрузить распакованное», 3) выберите папку: " + folder);
        public static string ExtNoBrowser => T("That browser was not found. The folder is ready:", "Esse navegador não foi encontrado. A pasta está pronta:", "No se encontró ese navegador. La carpeta está lista:", "Браузер не найден. Папка готова:");
        public static string ExtFailed => T("Could not prepare the extension", "Não foi possível preparar a extensão", "No se pudo preparar la extensión", "Не удалось подготовить расширение");
        public static string ApiPortBusy => T("The port is in use by another program", "A porta está em uso por outro programa", "El puerto está en uso por otro programa", "Порт занят другой программой");
        public static string MenuSystemMonitor => T("CPU and memory on the island", "CPU e memória na ilha", "CPU y memoria en la isla", "ЦП и память на острове");
        public static string HintSystemMonitor => T("Keeps a small monitor on the island when nothing else is happening", "Mantém um pequeno monitor na ilha quando nada mais está acontecendo", "Mantiene un pequeño monitor en la isla cuando no pasa nada más", "Показывает маленький монитор на острове, когда больше ничего не происходит");
        public static string MonitorStyleLabel => T("Monitor style", "Estilo do monitor", "Estilo del monitor", "Стиль монитора");
        public static string StyleRings => T("Rings", "Anéis", "Anillos", "Кольца");
        public static string StyleBars => T("Bars", "Barras", "Barras", "Полосы");
        public static string StyleNumbers => T("Numbers", "Números", "Números", "Числа");
        public static string MenuHideOsd => T("Hide Windows' volume popup (experimental)", "Esconder a barra de volume do Windows (experimental)", "Ocultar la barra de volumen de Windows (experimental)", "Скрывать окно громкости Windows (экспериментально)");
        public static string HintHideOsd => T("Shows only the island's bar. Needs the volume bar above. Turn it off to get the Windows popup back",
                                    "Mostra só a barra da ilha. Precisa da barra de volume acima. Desligue para a barra do Windows voltar",
                                    "Muestra solo la barra de la isla. Requiere la barra de volumen de arriba. Desactívalo para recuperar la del Windows",
                                    "Показывает только полосу острова. Нужна полоса громкости выше. Выключите, чтобы вернуть окно Windows");
        public static string SoundNone => T("None", "Nenhum", "Ninguno", "Нет");
        public static string SoundChime => T("Soft", "Suave", "Suave", "Мягкий");
        public static string SoundBell => T("Bell", "Sino", "Campana", "Колокол");
        public static string SoundBeep => T("Beep", "Bipe", "Pitido", "Сигнал");
        public static string MenuActiveMonitorOnly => T("Only on the monitor you are using", "Só no monitor que você está usando", "Solo en el monitor que estás usando", "Только на активном мониторе");
        public static string HintActiveMonitorOnly => T("With All monitors: alerts, music and Claude show only on the island of the monitor with the mouse",
                                                        "Com Todos os monitores: avisos, música e Claude aparecem só na ilha do monitor onde está o mouse",
                                                        "Con Todos los monitores: avisos, música y Claude aparecen solo en la isla del monitor donde está el ratón",
                                                        "При режиме «Все»: уведомления, музыка и Claude видны только на острове монитора с мышью");
        public static string MenuPresentationMode => T("Presentation mode", "Modo apresentação", "Modo presentación", "Режим презентации");
        public static string HintPresentationMode => T("While the screen is shared or recorded, the island shows only the timer. Everything else comes back afterwards",
                                                       "Enquanto a tela é compartilhada ou gravada, a ilha mostra só o timer. O resto volta depois",
                                                       "Mientras se comparte o graba la pantalla, la isla muestra solo el temporizador. Lo demás vuelve después",
                                                       "Пока экран транслируется или записывается, остров показывает только таймер. Потом всё возвращается");
        public static string MenuTimerSound =>T("Sound when the timer ends", "Som quando o timer acaba", "Sonido cuando termina el temporizador", "Звук, когда таймер закончился");
        public static string HintTimerSound => T("A short sound. The alert shows over a fullscreen game or video too",
                                                 "Um som curto. O aviso aparece também sobre um jogo ou vídeo em tela cheia",
                                                 "Un sonido corto. El aviso también aparece sobre un juego o vídeo a pantalla completa",
                                                 "Короткий звук. Оповещение показывается и поверх полноэкранной игры или видео");
        public static string MenuLevels => T("Volume and brightness", "Volume e brilho", "Volumen y brillo", "Громкость и яркость");
        public static string HintLevels => T("A small bar while you change the volume or the screen brightness (laptop screens only)",
                                             "Uma barrinha enquanto você muda o volume ou o brilho da tela (só telas de notebook)",
                                             "Una barrita mientras cambias el volumen o el brillo de la pantalla (solo pantallas de portátil)",
                                             "Небольшая полоска при изменении громкости или яркости экрана (только экраны ноутбуков)");
        public static string PageSystemLabel => T("Clock and system page", "Página de relógio e sistema", "Página de reloj y sistema", "Страница часов и системы");
        public static string CpuLabel => T("Processor", "Processador", "Procesador", "Процессор");
        public static string MemoryLabel => T("Memory", "Memória", "Memoria", "Память");
        public static string MenuBatteryActivity => T("Battery while charging", "Bateria ao carregar", "Batería al cargar", "Батарея при зарядке");
        public static string HintBatteryActivity => T("Shows the charge level in the island while the charger is plugged in",
                                                      "Mostra o nível de carga na ilha enquanto o carregador está ligado",
                                                      "Muestra el nivel de carga en la isla mientras el cargador está conectado",
                                                      "Показывает уровень заряда на острове, пока подключена зарядка");
        public static string MenuBatteryAlerts => T("Battery alerts", "Avisos de bateria", "Avisos de batería", "Оповещения о батарее");
        public static string HintBatteryAlerts => T("Charger and low battery, on laptops",
                                                    "Carregador e bateria baixa, em notebooks",
                                                    "Cargador y batería baja, en portátiles",
                                                    "Зарядное устройство и низкий заряд, на ноутбуках");
        public static string BatteryCharging => T("Charging", "Carregando", "Cargando", "Зарядка");
        public static string BatteryUnplugged => T("Charger disconnected", "Carregador desconectado", "Cargador desconectado", "Зарядное отключено");
        public static string BatteryFull => T("Battery full", "Bateria carregada", "Batería cargada", "Батарея заряжена");
        public static string BatteryLow => T("Battery low", "Bateria baixa", "Batería baja", "Низкий заряд батареи");

        public static string MenuScreenshot => T("Screenshot alert", "Aviso de captura de tela", "Aviso de captura de pantalla", "Оповещение о скриншоте");
        public static string HintScreenshot => T("A small note when a screenshot is taken with Print Screen or Win+Shift+S",
                                                 "Um aviso pequeno quando você tira um print com Print Screen ou Win+Shift+S",
                                                 "Un aviso pequeño cuando haces una captura con Impr Pant o Win+Mayús+S",
                                                 "Небольшое сообщение, когда делается скриншот клавишей Print Screen или Win+Shift+S");
        public static string ScreenshotTaken => T("Screenshot taken", "Tela capturada", "Captura hecha", "Скриншот сделан");
        public static string LanguageLabel => T("Language", "Idioma", "Idioma", "Язык");
        public static string LanguageAuto => T("Auto", "Auto", "Auto", "Авто");
        public static string BannerSizeLabel => T("Alert size", "Tamanho dos avisos", "Tamaño de los avisos", "Размер оповещений");
        public static string BannerSmall => T("Small", "Pequeno", "Pequeño", "Малый");
        public static string BannerNormal => T("Normal", "Normal", "Normal", "Обычный");

        // The quick clipboard
        public static string GroupClipboard => T("Quick clipboard", "Área de transferência rápida", "Portapapeles rápido", "Быстрый буфер обмена");
        public static string MenuClipboardHistory => T("Remember the last 5 copied texts", "Lembrar os últimos 5 textos copiados", "Recordar los últimos 5 textos copiados", "Запоминать последние 5 скопированных текстов");
        public static string HintClipboardHistory => T("Off by default. What you copy can be a password: the texts stay only in memory, are never saved or sent, and are forgotten after the time below and when the app closes. Copies from password managers and copies marked private are skipped",
                                                       "Desligado por padrão. O que você copia pode ser uma senha: os textos ficam só na memória, nunca são salvos nem enviados, e são esquecidos após o tempo abaixo e ao fechar o app. Cópias de gerenciadores de senha e cópias marcadas como privadas são ignoradas",
                                                       "Desactivado por defecto. Lo que copias puede ser una contraseña: los textos quedan solo en memoria, nunca se guardan ni se envían, y se olvidan tras el tiempo de abajo y al cerrar la app. Se ignoran las copias de gestores de contraseñas y las marcadas como privadas",
                                                       "По умолчанию выключено. Скопированное может быть паролем: тексты хранятся только в памяти, никогда не сохраняются и не отправляются и забываются через время ниже и при закрытии приложения. Копии из менеджеров паролей и помеченные как личные пропускаются");
        public static string MenuClipboardForget => T("Forget each text after", "Esquecer cada texto após", "Olvidar cada texto tras", "Забывать каждый текст через");
        public static string PageClipboardLabel => T("Clipboard page", "Página da área de transferência", "Página del portapapeles", "Страница буфера обмена");
        public static string ClipboardTitle => T("Clipboard", "Área de transferência", "Portapapeles", "Буфер обмена");
        public static string ClipboardEmpty => T("Nothing copied yet", "Nada copiado ainda", "Nada copiado todavía", "Пока ничего не скопировано");
        public static string ClipboardClear => T("Clear", "Limpar", "Borrar", "Очистить");
        public static string ClipboardCopied => T("Copied", "Copiado", "Copiado", "Скопировано");
        public static string ClipboardHidden => T("hidden while the screen is shared", "oculto com a tela compartilhada", "oculto con la pantalla compartida", "скрыто при показе экрана");
        public static string ClipboardAgo(TimeSpan age)
        {
            if (age.TotalSeconds < 5) return T("now", "agora", "ahora", "сейчас");
            if (age.TotalMinutes < 1) { int s = (int)age.TotalSeconds; return T(s + " s ago", "há " + s + " s", "hace " + s + " s", s + " с назад"); }
            int m = (int)age.TotalMinutes;
            return T(m + " min ago", "há " + m + " min", "hace " + m + " min", m + " мин назад");
        }
        public static string SampleClip1 => T("Meeting moved to 3 pm, room 2", "Reunião passou para as 15h, sala 2", "La reunión pasó a las 15 h, sala 2", "Встреча перенесена на 15:00, зал 2");
        public static string SampleClip2 => T("https://example.com/docs/getting-started", "https://example.com/docs/primeiros-passos", "https://example.com/docs/primeros-pasos", "https://example.com/docs/getting-started");
        public static string SampleClip3 => T("Order 4821 shipped", "Pedido 4821 enviado", "Pedido 4821 enviado", "Заказ 4821 отправлен");

        // Download complete
        public static string MenuDownloads => T("Download complete alert", "Aviso de download concluído", "Aviso de descarga completa", "Оповещение о завершении загрузки");
        public static string HintDownloads => T("A small note when a big file finishes downloading into your Downloads folder. The island reads only file names and sizes there, never what is inside the files",
            "Um aviso pequeno quando um arquivo grande termina de baixar na pasta Downloads. A ilha lê só nomes e tamanhos de arquivos ali, nunca o conteúdo",
            "Un aviso pequeño cuando un archivo grande termina de descargarse en la carpeta Descargas. La isla lee solo nombres y tamaños de archivos allí, nunca el contenido",
            "Небольшое уведомление, когда большой файл загрузился в папку «Загрузки». Остров читает там только имена и размеры файлов, но не их содержимое");
        public static string MenuDownloadMin => T("Only files of at least", "Só arquivos de pelo menos", "Solo archivos de al menos", "Только файлы от");
        public static string DownloadDone => T("Download complete", "Download concluído", "Descarga completa", "Загрузка завершена");
        public static string DownloadDoneHidden => T("File downloaded", "Arquivo baixado", "Archivo descargado", "Файл загружен");
        public static string SampleDownloadName => T("holiday-photos-2026.zip", "fotos-das-ferias-2026.zip", "fotos-de-vacaciones-2026.zip", "holiday-photos-2026.zip");

        // Reminders
        public static string PageFavoritesLabel => T("Favorites page", "Página de favoritos", "Página de favoritos", "Страница избранного");
        public static string FavoritesEmpty => T("Add apps and folders in Settings", "Adicione apps e pastas nos Ajustes", "Añade apps y carpetas en los Ajustes", "Добавьте приложения и папки в настройках");
        public static string FavoritesAdd => T("Add a favorite…", "Adicionar um favorito…", "Añadir un favorito…", "Добавить в избранное…");
        public static string FavoritesAddFolder => T("Add a folder…", "Adicionar uma pasta…", "Añadir una carpeta…", "Добавить папку…");
        public static string FavoritesRemove => T("Remove", "Remover", "Quitar", "Убрать");
        public static string HintFavorites => T("Shortcuts to apps, files and folders, one click away (up to 8)", "Atalhos para apps, arquivos e pastas, a um clique (até 8)", "Atajos a apps, archivos y carpetas, a un clic (hasta 8)", "Ярлыки приложений, файлов и папок в один клик (до 8)");
        public static string PageRemindersLabel => T("Reminders page", "Página de lembretes", "Página de recordatorios", "Страница напоминаний");
        public static string HintReminders => T("Type something like \"call John 3pm\" or \"in 20 min stretch\" on the Reminders page and the island tells you then. Reminders stay only on this PC, in a small file (reminders.json), and are never sent anywhere",
            "Digite algo como \"ligar pro João 15h\" ou \"em 20 min alongar\" na página de lembretes e a ilha avisa na hora. Os lembretes ficam só neste PC, em um arquivo pequeno (reminders.json), e nunca são enviados",
            "Escribe algo como \"llamar a Juan 15h\" o \"en 20 min estirar\" en la página de recordatorios y la isla te avisa a esa hora. Los recordatorios quedan solo en este PC, en un archivo pequeño (reminders.json), y nunca se envían",
            "Введите на странице напоминаний, например, «позвонить Ивану 15:00» или «через 20 минут размяться», и остров напомнит вовремя. Напоминания хранятся только на этом ПК в небольшом файле (reminders.json) и никуда не отправляются");
        public static string ReminderTitle => T("Reminders", "Lembretes", "Recordatorios", "Напоминания");
        public static string ReminderBanner => T("Reminder", "Lembrete", "Recordatorio", "Напоминание");
        public static string ReminderLate => T("(late)", "(atrasado)", "(atrasado)", "(с опозданием)");
        public static string ReminderEmpty => T("No reminders yet", "Nenhum lembrete ainda", "Aún no hay recordatorios", "Напоминаний пока нет");
        public static string ReminderPlaceholder => T("What to remember…", "O que lembrar…", "Qué recordar…", "О чём напомнить…");
        public static string ReminderWhenPlaceholder => T("When", "Quando", "Cuándo", "Когда");
        public static string ReminderGuide => T("When: 3pm · tomorrow 9am · friday 10am · 28/11 2pm · in 20 min", "Quando: 15h · amanhã 9h · sexta 10h · 28/11 14h · em 20 min", "Cuándo: 15h · mañana 9h · viernes 10h · 28/11 14h · en 20 min", "Когда: 15:00 · завтра 9:00 · в пятницу 10:00 · 28/11 14:00");
        public static string ReminderGuideTogether => T("Or all in the first one: call John tomorrow 3pm", "Ou tudo junto no primeiro: ligar pro João amanhã 15h", "O todo junto en el primero: llamar a Juan mañana 15h", "Или всё в первом: позвонить Ивану завтра 15:00");
        public static string ReminderNoTime => T("Add a time, like 3pm", "Falta a hora, ex.: 15h", "Falta la hora, ej.: 15h", "Укажите время, напр. 15:00");
        public static string ReminderToday => T("today", "hoje", "hoy", "сегодня");
        public static string WeekdayShort(DayOfWeek day)
        {
            int i = (int)day;
            return T(new[] { "sun", "mon", "tue", "wed", "thu", "fri", "sat" }[i], new[] { "dom", "seg", "ter", "qua", "qui", "sex", "sáb" }[i],
                new[] { "dom", "lun", "mar", "mié", "jue", "vie", "sáb" }[i], new[] { "вс", "пн", "вт", "ср", "чт", "пт", "сб" }[i]);
        }
        public static string ReminderTomorrow => T("tomorrow", "amanhã", "mañana", "завтра");
        public static string SampleReminder1 => T("Call John", "Ligar pro João", "Llamar a Juan", "Позвонить Ивану");
        public static string SampleReminder2 => T("Take the medicine", "Tomar o remédio", "Tomar la medicina", "Принять лекарство");
        public static string SampleReminder3 => T("Team meeting", "Reunião do time", "Reunión del equipo", "Встреча команды");
    }
}
