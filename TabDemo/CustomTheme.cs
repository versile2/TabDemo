using MudBlazor;

namespace TabDemo
{
    public static class CustomTheme
    {
        /* 
        Silver Theme (Created by Versile2 using https://themes.mudx.org)
            */
        public static readonly MudTheme SilverTheme = new()
        {
            PaletteLight = new PaletteLight()
            {
                PrimaryContrastText = "#FFFFFF",
                SecondaryContrastText = "#ffffffff",
                TertiaryContrastText = "#FFFFFF",
                TertiaryDarken = "#19a98cff",
                InfoContrastText = "rgba(255,255,255,1)",
                SuccessContrastText = "rgba(255,255,255,1)",
                WarningContrastText = "rgba(255,255,255,1)",
                ErrorContrastText = "rgba(255,255,255,1)",
                DarkContrastText = "rgba(255,255,255,1)",
                RippleOpacitySecondary = 0.2,
                White = "#ffffffff",
                OverlayLight = "#ffffff7f",
                OverlayDark = "#2121217f",
                GrayDarker = "#616161ff",
                GrayDark = "#757575ff",
                GrayLighter = "#e0e0e0ff",
                GrayLight = "#bdbdbdff",
                HoverOpacity = 0.06,
                TableHover = "#0000000a",
                GrayDefault = "#9e9e9eff",
                RippleOpacity = 0.1,
                Surface = "#fdf6f6ff",
                BackgroundGray = "#f5f5f5ff",
                Black = "#594ae2ff",
                LinesInputs = "#bdbdbdff",
                ActionDisabled = "#00000042",
                TableStriped = "#00000033",
                LinesDefault = "#0000001e",
                TableLines = "#e0e0e0ff",
                ActionDisabledBackground = "#0000001e",
                ActionDefault = "#0000008c",
                InfoLighten = "#47a7f5ff",
                SuccessDarken = "#00a344ff",
                WarningLighten = "#ffa724ff",
                ErrorLighten = "#f66055ff",
                ErrorDarken = "#f21c0dff",
                DarkDarken = "#2e2e2eff",
                WarningDarken = "#d68100ff",
                SuccessLighten = "#00eb62ff",
                InfoDarken = "#0c80dfff",
                DrawerIcon = "#000000ff",
                DrawerText = "#000000ff",
                TextPrimary = "#000000ff",
                Warning = "#ff9800",
                DarkLighten = "#ebebebff",
                TextSecondary = "#e0e0e0ff",
                DividerLight = "#dfdedeff",
                Error = "#d92800",
                TextDisabled = "#d0d0d0ff",
                Divider = "#9a9696ff",
                SecondaryLighten = "#7e7e7ee3",
                DrawerBackground = "#798eabff",
                TertiaryLighten = "#59ffdeda",
                PrimaryLighten = "#66c7feff",
                Dark = "#404040",
                Success = "#3ea44e",
                Secondary = "#3b3b3dff",
                AppbarBackground = "#364258ff",
                Tertiary = "#2adfbbff",
                Primary = "#1984c8ff",
                PrimaryDarken = "#014f7bff",
                SecondaryDarken = "#060608ff",
                Info = "#007bc3",
                AppbarText = "#ffffffff",
                Background = "#ddddddff",
            },
            PaletteDark = new PaletteDark()
            {
                Surface = "rgba(55,55,64,1)",
                BackgroundGray = "rgba(39,39,47,1)",
                Black = "rgba(39,39,47,1)",
                LinesInputs = "rgba(255,255,255,0.2980392156862745)",
                ActionDisabled = "rgba(255,255,255,0.25882352941176473)",
                TableStriped = "rgba(255,255,255,0.2)",
                LinesDefault = "rgba(255,255,255,0.11764705882352941)",
                TableLines = "rgba(255,255,255,0.11764705882352941)",
                ActionDisabledBackground = "rgba(255,255,255,0.11764705882352941)",
                ActionDefault = "rgba(173,173,177,1)",
                InfoLighten = "rgb(92,173,255)",
                SuccessDarken = "rgb(9,154,108)",
                WarningLighten = "rgb(255,182,36)",
                ErrorLighten = "rgb(248,119,134)",
                ErrorDarken = "rgb(244,47,70)",
                DarkDarken = "rgb(23,23,28)",
                WarningDarken = "rgb(214,143,0)",
                SuccessLighten = "rgb(13,222,156)",
                InfoDarken = "rgb(10,133,255)",
                DrawerIcon = "#ffffffff",
                DrawerText = "#ffffffff",
                TextPrimary = "#ffffff",
                Warning = "#ff9800",
                DarkLighten = "#ebebeb",
                TextSecondary = "#e0e0e0",
                DividerLight = "#dfdedeff",
                Error = "#d92800",
                TextDisabled = "#d0d0d0",
                Divider = "#9a9696ff",
                SecondaryLighten = "#8e8e8eff",
                DrawerBackground = "#798eab",
                TertiaryLighten = "#65fee0ff",
                PrimaryLighten = "#59bdfaff",
                Dark = "#404040",
                Success = "#3ea44e",
                Secondary = "#3b3b3dff",
                AppbarBackground = "#364258",
                Tertiary = "#2adfbbff",
                Primary = "#1984c8",
                PrimaryDarken = "#015284ff",
                SecondaryDarken = "#010103ff",
                Info = "#007bc3",
                AppbarText = "#000000ff",
                Background = "#000000",
            },
            LayoutProperties = new LayoutProperties()
            {
                AppbarHeight = "64px",
                DefaultBorderRadius = "4px",
                DrawerMiniWidthLeft = "56px",
                DrawerMiniWidthRight = "56px",
                DrawerWidthLeft = "240px",
                DrawerWidthRight = "240px",
            },
            Typography = new Typography()
            {
                Default = new DefaultTypography
                {
                    FontFamily = ["Public Sans", "Roboto", "Arial", "sans-serif"],
                    FontWeight = "400",
                    FontSize = ".875rem",
                    LineHeight = "1.43",
                    LetterSpacing = ".01071em",
                    TextTransform = "none",
                },
                H1 = new H1Typography
                {
                    FontWeight = "300",
                    FontSize = "6rem",
                    LineHeight = "1.167",
                    LetterSpacing = "-.01562em",
                    TextTransform = "none",
                },
                H2 = new H2Typography
                {
                    FontWeight = "300",
                    FontSize = "3.75rem",
                    LineHeight = "1.2",
                    LetterSpacing = "-.00833em",
                    TextTransform = "none",
                },
                H3 = new H3Typography
                {
                    FontWeight = "400",
                    FontSize = "3rem",
                    LineHeight = "1.167",
                    LetterSpacing = "0",
                    TextTransform = "none",
                },
                H4 = new H4Typography
                {
                    FontWeight = "400",
                    FontSize = "2.125rem",
                    LineHeight = "1.235",
                    LetterSpacing = ".00735em",
                    TextTransform = "none",
                },
                H5 = new H5Typography
                {
                    FontWeight = "400",
                    FontSize = "1.5rem",
                    LineHeight = "1.334",
                    LetterSpacing = "0",
                    TextTransform = "none",
                },
                H6 = new H6Typography
                {
                    FontWeight = "500",
                    FontSize = "1.25rem",
                    LineHeight = "1.6",
                    LetterSpacing = ".0075em",
                    TextTransform = "none",
                },
                Subtitle1 = new Subtitle1Typography
                {
                    FontWeight = "400",
                    FontSize = "1rem",
                    LineHeight = "1.75",
                    LetterSpacing = ".00938em",
                    TextTransform = "none",
                },
                Subtitle2 = new Subtitle2Typography
                {
                    FontWeight = "500",
                    FontSize = ".875rem",
                    LineHeight = "1.57",
                    LetterSpacing = ".00714em",
                    TextTransform = "none",
                },
                Body1 = new Body1Typography
                {
                    FontWeight = "400",
                    FontSize = "1rem",
                    LineHeight = "1.5",
                    LetterSpacing = ".00938em",
                    TextTransform = "none",
                },
                Body2 = new Body2Typography
                {
                    FontWeight = "400",
                    FontSize = ".875rem",
                    LineHeight = "1.43",
                    LetterSpacing = ".01071em",
                    TextTransform = "none",
                },
                Button = new ButtonTypography
                {
                    FontWeight = "500",
                    FontSize = ".875rem",
                    LineHeight = "1.75",
                    LetterSpacing = ".02857em",
                    TextTransform = "uppercase",
                },
                Caption = new CaptionTypography
                {
                    FontWeight = "400",
                    FontSize = ".75rem",
                    LineHeight = "1.66",
                    LetterSpacing = ".03333em",
                    TextTransform = "none",
                },
                Overline = new OverlineTypography
                {
                    FontWeight = "400",
                    FontSize = ".75rem",
                    LineHeight = "2.66",
                    LetterSpacing = ".08333em",
                    TextTransform = "none",
                },
            },
            ZIndex = new ZIndex()
            {
                AppBar = 1100,
                Dialog = 1400,
                Drawer = 1111,
                Popover = 1200,
                Snackbar = 1500,
                Tooltip = 1600,
            },
        };
    }
}
