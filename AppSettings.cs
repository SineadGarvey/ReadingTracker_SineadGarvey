using System;
using System.Collections.Generic;
using System.Text;

namespace ReadingTracker_SineadGarvey
{
    // main file for saving, loading and applying user settings via preferences 
     public static class AppSettings
    {
        private const string ThemeKey = "AppThemePreference";
        private const string DefaultSortKey = "DefaultSortPreference";
        private const string CoverSizeKey = "CoverSizePreference";


        public static string Theme
        {
            get => Preferences.Default.Get(ThemeKey, "System");
            set
            {
                Preferences.Default.Set(ThemeKey, value);
                ApplyTheme();
            }
        }

        public static string DefaultSort
        {
            get => Preferences.Default.Get(ThemeKey, "Title");
            set => Preferences.Default.Set(ThemeKey, value);
        }

        public static string CoverSize
        {
            get => Preferences.Default.Get(ThemeKey, "Medium");
            set => Preferences.Default.Set(ThemeKey, value);
        }

        // cover dimensions calculated from saved CoverSize setting
        public static double CoverWidth
        {
            get
            {
                switch(CoverSize)
                {
                    case "Small":
                        return 45;

                    case "Large":
                        return 82;

                    default:
                        return 60;
                }
            }
        }

        public static double CoverHeight
        {
            get
            {
                switch (CoverSize)
                {
                    case "Small":
                        return 68;

                    case "Large":
                        return 125;

                    default:
                        return 95;
                }
            }
        }

        // applies saved light,dark or system appearence to whole NetMaui app
        public static void ApplyTheme()
        {
            if (Application.Current == null)
                return;

            switch(Theme)
            {
                case "Light":
                    Application.Current.UserAppTheme = AppTheme.Light;
                    break;
                case "Dark":
                    Application.Current.UserAppTheme = AppTheme.Dark;
                    break;
                default:
                    Application.Current.UserAppTheme = AppTheme.Unspecified;
                    break;
            }
        }

        public static void ResetToDefaults()
        {
            Theme = "System";
            DefaultSort = "Title";
            CoverSize = "Medium";
        }
    }
}
