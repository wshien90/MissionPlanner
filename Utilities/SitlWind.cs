using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MissionPlanner.Utilities
{
    /// <summary>
    /// The wind of ArduPilot's simulator (SITL): its SIM_WIND_ parameters, which take effect at once, also in flight.
    /// </summary>
    public class SitlWind
    {
        public const string SpeedParam = "SIM_WIND_SPD";
        public const string DirectionParam = "SIM_WIND_DIR";
        public const string GustParam = "SIM_WIND_TURB";

        /// <summary>Wind speed, m/s.</summary>
        public int Speed { get; }

        /// <summary>The direction the wind comes from, degrees true (0 north, 90 east), as ArduPilot reads it.</summary>
        public int Direction { get; }

        /// <summary>Random variation of the wind (gusts), m/s.</summary>
        public int Gust { get; }

        public SitlWind(int speed, int direction, int gust)
        {
            Speed = Clamp(speed, 0, MaxSpeed);
            Direction = ((direction % 360) + 360) % 360;
            Gust = Clamp(gust, 0, MaxGust);
        }

        public const int MaxSpeed = 30;
        public const int MaxGust = 20;

        /// <summary>The parameters to write, in this order.</summary>
        public IReadOnlyList<KeyValuePair<string, double>> Parameters => new[]
        {
            new KeyValuePair<string, double>(SpeedParam, Speed),
            new KeyValuePair<string, double>(DirectionParam, Direction),
            new KeyValuePair<string, double>(GustParam, Gust),
        };

        /// <summary>A parameter file for SITL's --defaults list.</summary>
        public string ToParamFile()
        {
            var text = new StringBuilder("# FSEMI Mission Planner: the wind set in the SIMULATION tab\n");
            foreach (var p in Parameters)
                text.Append(p.Key).Append(' ').Append(p.Value.ToString(CultureInfo.InvariantCulture)).Append('\n');
            return text.ToString();
        }

        static int Clamp(int value, int min, int max)
        {
            return value < min ? min : value > max ? max : value;
        }

        // Settings are kept as whole numbers: GetDouble reads them in the current culture.
        const string SpeedSetting = "sitl_wind_speed";
        const string DirectionSetting = "sitl_wind_direction";
        const string GustSetting = "sitl_wind_gust";

        public static SitlWind Load()
        {
            return new SitlWind(Settings.Instance.GetInt32(SpeedSetting, 0),
                Settings.Instance.GetInt32(DirectionSetting, 180), Settings.Instance.GetInt32(GustSetting, 0));
        }

        public void Save()
        {
            Settings.Instance[SpeedSetting] = Speed.ToString(CultureInfo.InvariantCulture);
            Settings.Instance[DirectionSetting] = Direction.ToString(CultureInfo.InvariantCulture);
            Settings.Instance[GustSetting] = Gust.ToString(CultureInfo.InvariantCulture);
        }
    }
}
