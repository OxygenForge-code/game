using UnityEngine;
using UnityEngine.Rendering;

namespace VerdantHollow
{
    public enum WeatherKind
    {
        Clear,
        Cloudy,
        Overcast,
        Rain,
        Storm,
        Mist
    }

    /// <summary>
    /// Sky, sun, weather and temperature. The sun follows a real solar path for latitude
    /// 46.5 degrees north in late June, so shadows, dusk length and star rise all behave.
    /// </summary>
    public class Atmosphere : MonoBehaviour
    {
        public float DayLengthSeconds = 1440f;
        public float Hour = 7.5f;
        public int Day = 1;
        public float TotalHours;
        public float DeltaHours;

        public WeatherKind Weather = WeatherKind.Clear;
        public float Cloud;
        public float RainIntensity;
        public float Wetness;
        public float Wind = 0.25f;
        public float Temperature = 12f;
        public float SunElevation;
        public float WindDirection;      // compass degrees the wind comes FROM
        public float DarkAdaptation;     // 0 = just stepped into the dark, 1 = eyes adjusted

        public Light Sun;
        public Light Moon;
        public RainFx Rain;

        Material sky;
        System.Random rnd;
        float weatherTimer = 60f;
        float cloudTarget, rainTarget, windTarget, mistTarget;
        float flash;
        Vector3 sunDir = Vector3.up;
        float windTargetDir;

        /// <summary>Unit vector the air is travelling toward - this is what carries your scent.</summary>
        public Vector3 WindVector
        {
            get
            {
                float r = WindDirection * Mathf.Deg2Rad;
                return new Vector3(-Mathf.Sin(r), 0f, -Mathf.Cos(r));
            }
        }

        const float Latitude = 46.5f;
        const float DayOfYear = 172f;

        public string ClockText
        {
            get
            {
                int h = Mathf.FloorToInt(Hour);
                int m = Mathf.FloorToInt((Hour - h) * 60f);
                return string.Format("{0:00}:{1:00}", h, m);
            }
        }

        public string WeatherText
        {
            get
            {
                switch (Weather)
                {
                    case WeatherKind.Clear: return "Clear";
                    case WeatherKind.Cloudy: return "Cloudy";
                    case WeatherKind.Overcast: return "Overcast";
                    case WeatherKind.Rain: return "Rain";
                    case WeatherKind.Storm: return "Thunderstorm";
                    default: return "Mist";
                }
            }
        }

        public bool IsNight { get { return SunElevation < -0.02f; } }

        public void Setup(int seed)
        {
            rnd = new System.Random(seed + 5);
            Hour = 7.5f;
            TotalHours = Hour;
            WindDirection = 210f;
            windTargetDir = 210f;
            DarkAdaptation = 0f;

            sky = new Material(Shader.Find("Skybox/Procedural"));
            sky.SetFloat("_SunDisk", 2f);
            sky.EnableKeyword("_SUNDISK_HIGH_QUALITY");
            sky.SetFloat("_SunSize", 0.045f);
            sky.SetFloat("_AtmosphereThickness", 1.05f);
            sky.SetColor("_SkyTint", new Color(0.52f, 0.60f, 0.70f));
            sky.SetColor("_GroundColor", new Color(0.24f, 0.24f, 0.21f));
            sky.SetFloat("_Exposure", 1.15f);
            RenderSettings.skybox = sky;

            Sun = Go.New("Sun", transform).AddComponent<Light>();
            Sun.type = LightType.Directional;
            Sun.shadows = LightShadows.Soft;
            Sun.shadowStrength = 0.85f;
            Sun.shadowBias = 0.02f;
            Sun.shadowNormalBias = 0.35f;

            Moon = Go.New("Moon", transform).AddComponent<Light>();
            Moon.type = LightType.Directional;
            Moon.color = new Color(0.52f, 0.62f, 0.85f);
            Moon.intensity = 0f;
            Moon.shadows = LightShadows.None;

            RenderSettings.sun = Sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;

            if (Rain == null) Rain = gameObject.AddComponent<RainFx>();
            Rain.Setup();

            PickWeather(WeatherKind.Clear);
            ApplyLighting();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            DeltaHours = dt / DayLengthSeconds * 24f;
            TotalHours += DeltaHours;
            Hour += DeltaHours;
            if (Hour >= 24f)
            {
                Hour -= 24f;
                Day++;
            }

            UpdateWeather(dt);
            ApplyLighting();

            if (Rain != null) Rain.SetIntensity(RainIntensity, Wind);

            if (Game.Sound != null)
            {
                Game.Sound.SetWind(Wind);
                Game.Sound.SetRain(RainIntensity);
            }
        }

        void UpdateWeather(float dt)
        {
            weatherTimer -= dt;
            if (weatherTimer <= 0f)
            {
                weatherTimer = 120f + (float)rnd.NextDouble() * 260f;
                WeatherKind next = NextWeather(Weather);
                PickWeather(next);
            }

            if (rnd.NextDouble() < dt * 0.01)
                windTargetDir = (float)rnd.NextDouble() * 360f;
            WindDirection = Mathf.MoveTowardsAngle(WindDirection, windTargetDir, dt * 1.2f);

            float blend = dt * 0.06f;
            Cloud = Mathf.Lerp(Cloud, cloudTarget, blend);
            RainIntensity = Mathf.Lerp(RainIntensity, rainTarget, blend * 1.6f);
            Wind = Mathf.Lerp(Wind, windTarget + Mathf.Sin(Time.time * 0.23f) * 0.08f, blend);
            Wetness = Mathf.Clamp01(Wetness + (RainIntensity * 0.05f - 0.004f) * dt);

            // lightning in a storm
            if (Weather == WeatherKind.Storm)
            {
                if (flash > 0f) flash -= dt * 4f;
                if (rnd.NextDouble() < dt * 0.045)
                {
                    flash = 1f;
                    if (Game.Sound != null) Game.Sound.PlayThunder(0.55f + (float)rnd.NextDouble() * 0.4f);
                }
            }
            else flash = Mathf.Max(0f, flash - dt * 4f);

            UpdateTemperature();
        }

        void UpdateTemperature()
        {
            float altitude = Game.Player != null ? Game.Player.transform.position.y : 8f;
            float diurnal = Mathf.Sin((Hour - 9f) / 24f * Mathf.PI * 2f);
            float baseTemp = 15.5f + diurnal * 7.5f;
            float alt = -0.0062f * Mathf.Max(0f, altitude);
            float rainChill = RainIntensity * 4.2f;
            float windChill = Wind * 2.4f;
            float cloudChill = Cloud * 1.2f;
            Temperature = baseTemp + alt - rainChill - windChill - cloudChill;
        }

        WeatherKind NextWeather(WeatherKind from)
        {
            double r = rnd.NextDouble();
            switch (from)
            {
                case WeatherKind.Clear:
                    return r < 0.45 ? WeatherKind.Cloudy : (r < 0.72 ? WeatherKind.Clear : (r < 0.9 ? WeatherKind.Mist : WeatherKind.Overcast));
                case WeatherKind.Cloudy:
                    return r < 0.35 ? WeatherKind.Overcast : (r < 0.62 ? WeatherKind.Clear : (r < 0.85 ? WeatherKind.Rain : WeatherKind.Mist));
                case WeatherKind.Overcast:
                    return r < 0.45 ? WeatherKind.Rain : (r < 0.7 ? WeatherKind.Cloudy : (r < 0.88 ? WeatherKind.Storm : WeatherKind.Mist));
                case WeatherKind.Rain:
                    return r < 0.35 ? WeatherKind.Overcast : (r < 0.6 ? WeatherKind.Storm : (r < 0.82 ? WeatherKind.Cloudy : WeatherKind.Rain));
                case WeatherKind.Storm:
                    return r < 0.5 ? WeatherKind.Rain : (r < 0.8 ? WeatherKind.Overcast : WeatherKind.Cloudy);
                default:
                    return r < 0.5 ? WeatherKind.Cloudy : (r < 0.8 ? WeatherKind.Clear : WeatherKind.Overcast);
            }
        }

        void PickWeather(WeatherKind kind)
        {
            Weather = kind;
            switch (kind)
            {
                case WeatherKind.Clear:
                    cloudTarget = 0.12f; rainTarget = 0f; windTarget = 0.18f; mistTarget = 0f;
                    break;
                case WeatherKind.Cloudy:
                    cloudTarget = 0.48f; rainTarget = 0f; windTarget = 0.32f; mistTarget = 0f;
                    break;
                case WeatherKind.Overcast:
                    cloudTarget = 0.82f; rainTarget = 0f; windTarget = 0.45f; mistTarget = 0.15f;
                    break;
                case WeatherKind.Rain:
                    cloudTarget = 0.92f; rainTarget = 0.55f; windTarget = 0.55f; mistTarget = 0.3f;
                    break;
                case WeatherKind.Storm:
                    cloudTarget = 1f; rainTarget = 1f; windTarget = 0.95f; mistTarget = 0.35f;
                    break;
                default:
                    cloudTarget = 0.55f; rainTarget = 0f; windTarget = 0.12f; mistTarget = 0.85f;
                    break;
            }
        }

        void ApplyLighting()
        {
            float lat = Latitude * Mathf.Deg2Rad;
            float dec = 23.44f * Mathf.Deg2Rad * Mathf.Sin(Mathf.PI * 2f * (284f + DayOfYear) / 365f);
            float ha = (Hour - 12f) * 15f * Mathf.Deg2Rad;

            float sinElev = Mathf.Sin(dec) * Mathf.Sin(lat) + Mathf.Cos(dec) * Mathf.Cos(lat) * Mathf.Cos(ha);
            float elev = Mathf.Asin(Mathf.Clamp(sinElev, -1f, 1f));
            SunElevation = elev / Mathf.Deg2Rad;

            float azFromSouth = Mathf.Atan2(Mathf.Sin(ha), Mathf.Cos(ha) * Mathf.Sin(lat) - Mathf.Tan(dec) * Mathf.Cos(lat));
            float az = Mathf.PI + azFromSouth;

            float ce = Mathf.Cos(elev);
            sunDir = new Vector3(ce * Mathf.Sin(az), Mathf.Sin(elev), ce * Mathf.Cos(az)).normalized;

            Sun.transform.rotation = Quaternion.LookRotation(-sunDir);
            Moon.transform.rotation = Quaternion.LookRotation(sunDir);

            float day = Mathf.Clamp01(Mathf.Sin(elev) * 1.7f);
            float dim = 1f - Cloud * 0.55f - RainIntensity * 0.25f;
            Sun.intensity = Mathf.Clamp01(day) * 1.45f * Mathf.Clamp01(dim);
            Sun.color = Color.Lerp(new Color(1f, 0.52f, 0.28f), new Color(1f, 0.96f, 0.90f),
                Mathf.Clamp01((SunElevation - 2f) / 26f));

            Moon.intensity = (1f - day) * 0.16f * (1f - Cloud * 0.8f);
            Moon.color = new Color(0.48f, 0.58f, 0.82f);

            // eyes adapt: minutes in the dark, seconds in the light
            DarkAdaptation = Mathf.MoveTowards(DarkAdaptation, day > 0.2f ? 0f : 1f,
                Time.deltaTime * (day > 0.2f ? 0.5f : 0.02f));

            Color dayAmbient = Color.Lerp(new Color(0.34f, 0.38f, 0.42f), new Color(0.56f, 0.60f, 0.64f), day);
            Color nightAmbient = new Color(0.045f, 0.058f, 0.085f);
            Color ambient = Color.Lerp(nightAmbient, dayAmbient, day);
            ambient *= Mathf.Lerp(Mathf.Lerp(0.45f, 1f, DarkAdaptation), 1f, day);
            ambient = Color.Lerp(ambient, ambient * 0.72f + new Color(0.05f, 0.055f, 0.06f), Cloud * 0.7f);
            if (flash > 0f) ambient += Color.white * (flash * 0.55f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ambient;
            RenderSettings.ambientEquatorColor = ambient * 0.82f;
            RenderSettings.ambientGroundColor = ambient * 0.55f;

            Color fogDay = new Color(0.62f, 0.68f, 0.74f);
            Color fogNight = new Color(0.055f, 0.07f, 0.10f);
            Color fog = Color.Lerp(fogNight, fogDay, day);
            fog = Color.Lerp(fog, new Color(0.55f, 0.57f, 0.58f), Cloud * 0.45f);
            if (flash > 0f) fog += Color.white * (flash * 0.4f);

            RenderSettings.fogColor = fog;
            RenderSettings.fogDensity = 0.0018f + mistTarget * 0.010f + RainIntensity * 0.0022f
                                       + (1f - day) * 0.0016f + Cloud * 0.0012f;

            if (sky != null)
            {
                sky.SetFloat("_AtmosphereThickness", 0.85f + Cloud * 1.1f + RainIntensity * 0.5f);
                sky.SetColor("_SkyTint", Color.Lerp(new Color(0.44f, 0.54f, 0.68f), new Color(0.56f, 0.58f, 0.60f), Cloud));
                sky.SetFloat("_Exposure", 1.05f + day * 0.18f);
            }
        }

        public void SetHours(float total)
        {
            TotalHours = total;
            Hour = total % 24f;
            Day = 1 + Mathf.FloorToInt(total / 24f);
        }

        public void SleepHours(float hours)
        {
            float target = TotalHours + hours;
            while (TotalHours < target) TotalHours += 0.5f;
            Hour = TotalHours % 24f;
            Day = 1 + Mathf.FloorToInt(TotalHours / 24f);
            Wetness *= 0.4f;
        }
    }
}
