using Cairo;

namespace TextAA;

public class Config
{
    public string Type
    {
        get => Mode.ToString();
        set
        {
            switch (value.ToLower())
            {
                case "none":
                    Mode = Antialias.None;
                    break;
                case "gray":
                    Mode = Antialias.Gray;
                    break;
                case "fast":
                    Mode = Antialias.Fast;
                    break;
                case "good":
                    Mode = Antialias.Good;
                    break;
                case "best":
                    Mode = Antialias.Best;
                    break;
                case "default":
                    Mode = Antialias.Default;
                    break;
                case "subpixel":
                    Mode = Antialias.Subpixel;
                    break;
                default:
                    Core.Logger.Error("[TextAA] Unknown antialiasing mode: {0}, defaulting to 'gray'", value);
                    Mode = Antialias.Subpixel;
                    break;
            }
        }
    }
    
    internal Cairo.Antialias Mode { get; private set; } = Antialias.Gray;
}