using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WindowsIsland
{
    // The Favorites page: buttons for the apps, folders and files the person added in Settings. A click opens it.
    public partial class IslandWindow
    {
        string favoritesDrawn;

        // "Name|Path" entries, without the broken ones
        public static List<KeyValuePair<string, string>> ParseFavorites(IEnumerable<string> entries)
        {
            List<KeyValuePair<string, string>> items = new List<KeyValuePair<string, string>>();
            if (entries == null) return items;
            foreach (string entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry)) continue;
                int cut = entry.IndexOf('|');
                if (cut <= 0 || cut == entry.Length - 1) continue;
                items.Add(new KeyValuePair<string, string>(entry.Substring(0, cut).Trim(), entry.Substring(cut + 1).Trim()));
            }
            return items;
        }

        void UpdateFavorites(bool force)
        {
            FavoritesTitleText.Text = Strings.PageFavoritesLabel.ToUpperInvariant();
            List<KeyValuePair<string, string>> items = ParseFavorites(settings.Favorites);
            string key = string.Join("\n", settings.Favorites ?? new List<string>());
            if (!force && key == favoritesDrawn) return;
            favoritesDrawn = key;
            FavoritesList.Children.Clear();
            FavoritesEmptyText.Text = Strings.FavoritesEmpty;
            FavoritesEmptyText.Visibility = items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            int shown = 0;
            foreach (KeyValuePair<string, string> item in items)
            {
                if (shown >= 8) break;
                shown++;
                string path = item.Value;
                Border button = new Border
                {
                    Height = 32, MinWidth = 80, MaxWidth = 160, CornerRadius = new CornerRadius(16), Background = QuickGray,
                    Margin = new Thickness(0, 0, 6, 6), Padding = new Thickness(14, 0, 14, 0), Cursor = Cursors.Hand,
                    Child = new TextBlock { Text = item.Key, Foreground = Brushes.White, FontSize = 13, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = path }
                };
                button.MouseLeftButtonUp += (s, e) => { e.Handled = true; OpenFavorite(path); };
                FavoritesList.Children.Add(button);
            }
        }

        static void OpenFavorite(string path)
        {
            try { Process.Start(new ProcessStartInfo(path) { UseShellExecute = true })?.Dispose(); }
            catch (Exception ex) { Diagnostics.LogThrottled("Opening a favorite", ex); }
        }
    }
}
