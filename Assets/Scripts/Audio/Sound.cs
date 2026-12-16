using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// Every sound is synthesised at load time: filtered noise for wind and rain, short
    /// transients for footsteps and tools, slow sine sweeps for birds.
    /// </summary>
    public class Sound : MonoBehaviour
    {
        const int Rate = 44100;

        AudioSource windSrc;
        AudioSource rainSrc;
        AudioSource cricketsSrc;
        AudioSource fxSrc;
        AudioClip[] steps;
        AudioClip[] stepsWet;
        AudioClip pickup;
        AudioClip ignite;
        AudioClip craft;
        AudioClip place;
        AudioClip splash;
        AudioClip thunder;
        AudioClip bird;
        AudioClip owl;
        float owlTimer = 18f;

        float windTarget;
        float rainTarget;
        float birdTimer = 6f;

        public void Setup()
        {
            windSrc = MakeSource(true);
            rainSrc = MakeSource(true);
            fxSrc = MakeSource(false);

            windSrc.clip = BuildWind();
            windSrc.volume = 0f;
            windSrc.Play();

            rainSrc.clip = BuildRain();
            rainSrc.volume = 0f;
            rainSrc.Play();

            cricketsSrc = MakeSource(true);
            cricketsSrc.clip = BuildCrickets();
            cricketsSrc.volume = 0f;
            cricketsSrc.Play();

            steps = new AudioClip[]
            {
                BuildStep("step0", 0.55f, 0.12f, 900f),
                BuildStep("step1", 0.62f, 0.13f, 1100f),
                BuildStep("step2", 0.48f, 0.11f, 800f),
                BuildStep("step3", 0.58f, 0.12f, 1000f)
            };

            stepsWet = new AudioClip[]
            {
                BuildStep("stepw0", 1.6f, 0.20f, 2400f),
                BuildStep("stepw1", 1.4f, 0.18f, 2000f)
            };

            pickup = Build("pickup", 0.18f, Tones(720f, 1080f, 0.18f));
            ignite = BuildIgnite();
            craft = BuildStep("craft", 0.9f, 0.18f, 1500f);
            place = BuildStep("place", 0.5f, 0.25f, 600f);
            splash = BuildSplash();
            thunder = BuildThunder();
            bird = BuildBird();
            owl = BuildOwl();
        }

        AudioSource MakeSource(bool loop)
        {
            AudioSource s = gameObject.AddComponent<AudioSource>();
            s.loop = loop;
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.volume = 0f;
            return s;
        }

        void Update()
        {
            if (Time.deltaTime <= 0f) return;

            if (windSrc != null)
                windSrc.volume = Mathf.Lerp(windSrc.volume, Mathf.Clamp01(windTarget) * 0.32f, Time.deltaTime * 0.8f);
            if (rainSrc != null)
                rainSrc.volume = Mathf.Lerp(rainSrc.volume, Mathf.Clamp01(rainTarget) * 0.30f, Time.deltaTime * 1.2f);

            bool night = Game.Sky != null && Game.Sky.IsNight;
            float rain = Game.Sky != null ? Game.Sky.RainIntensity : 0f;

            if (cricketsSrc != null)
                cricketsSrc.volume = Mathf.Lerp(cricketsSrc.volume, (night ? 1f : 0f) * (1f - rain) * 0.13f, Time.deltaTime);

            birdTimer -= Time.deltaTime;
            if (birdTimer <= 0f)
            {
                // dawn chorus is dense, midday is sparse, night belongs to the owl
                float hour = Game.Sky != null ? Game.Sky.Hour : 12f;
                bool dawn = hour > 4.5f && hour < 9f;
                birdTimer = dawn ? (2.5f + Random.value * 4f) : (8f + Random.value * 16f);

                if (!night && rain < 0.35f && bird != null)
                {
                    fxSrc.pitch = 0.85f + Random.value * 0.35f;
                    fxSrc.PlayOneShot(bird, dawn ? 0.22f : 0.14f);
                }
            }

            owlTimer -= Time.deltaTime;
            if (owlTimer <= 0f)
            {
                owlTimer = 25f + Random.value * 45f;
                if (night && rain < 0.4f && owl != null) Play(owl, 0.20f, 0.9f + Random.value * 0.2f);
            }
        }

        public void SetWind(float amount) { windTarget = amount; }
        public void SetRain(float amount) { rainTarget = amount; }

        void Play(AudioClip clip, float volume, float pitch)
        {
            if (clip == null || fxSrc == null) return;
            fxSrc.pitch = pitch;
            fxSrc.PlayOneShot(clip, volume);
        }

        public void PlayFootstep(bool water, bool crouch)
        {
            AudioClip[] set = water ? stepsWet : steps;
            if (set == null || set.Length == 0) return;
            Play(set[Random.Range(0, set.Length)], crouch ? 0.12f : 0.22f, 0.9f + Random.value * 0.2f);
        }

        public void PlayPickup() { Play(pickup, 0.25f, 1f); }
        public void PlayIgnite() { Play(ignite, 0.35f, 1f); }
        public void PlayCraft() { Play(craft, 0.3f, 1f); }
        public void PlayPlace() { Play(place, 0.35f, 1f); }
        public void PlaySplash() { Play(splash, 0.3f, 1f); }
        public void PlayThunder(float volume) { Play(thunder, volume * 0.5f, 0.9f + Random.value * 0.2f); }

        // ---- synthesis ---------------------------------------------------

        static AudioClip Build(string name, float seconds, System.Func<float, float> fn)
        {
            int n = Mathf.Max(1, (int)(Rate * seconds));
            float[] data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(fn(i / (float)Rate), -1f, 1f);
            AudioClip clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static System.Func<float, float> Tones(float f0, float f1, float seconds)
        {
            return t =>
            {
                float k = Mathf.Clamp01(t / seconds);
                float f = Mathf.Lerp(f0, f1, k);
                float env = Mathf.Exp(-k * 7f);
                return Mathf.Sin(t * f * Mathf.PI * 2f) * env * 0.6f;
            };
        }

        AudioClip BuildWind()
        {
            System.Random r = new System.Random(11);
            float lp = 0f;
            float lp2 = 0f;
            return Build("wind", 9f, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.035f);
                lp2 = Mathf.Lerp(lp2, lp, 0.12f);
                float gust = 0.55f + 0.45f * Mathf.Sin(t * 0.62f) * Mathf.Sin(t * 0.19f + 1.1f);
                return lp2 * gust * 3.4f;
            });
        }

        AudioClip BuildRain()
        {
            System.Random r = new System.Random(23);
            float lp = 0f;
            return Build("rain", 7f, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.45f);
                float drop = (float)(r.NextDouble() < 0.004 ? 1.0 : 0.0) * 0.6f;
                return (lp * 0.35f + drop) * 0.7f;
            });
        }

        AudioClip BuildStep(string name, float brightness, float seconds, float cutoff)
        {
            System.Random r = new System.Random(name.GetHashCode());
            float lp = 0f;
            float k = Mathf.Clamp01(cutoff / 6000f);
            return Build(name, seconds, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.15f + k * 0.5f);
                float env = Mathf.Exp(-t / (seconds * 0.35f));
                return lp * env * brightness * 1.6f;
            });
        }

        AudioClip BuildIgnite()
        {
            System.Random r = new System.Random(31);
            float lp = 0f;
            return Build("ignite", 1.1f, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.08f + t * 0.5f);
                float env = Mathf.Sin(Mathf.Clamp01(t / 0.9f) * Mathf.PI);
                return lp * env * 0.8f;
            });
        }

        AudioClip BuildSplash()
        {
            System.Random r = new System.Random(37);
            float lp = 0f;
            return Build("splash", 0.5f, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.55f);
                return lp * Mathf.Exp(-t * 9f) * 0.9f;
            });
        }

        AudioClip BuildThunder()
        {
            System.Random r = new System.Random(41);
            float lp = 0f;
            return Build("thunder", 3.2f, t =>
            {
                float w = (float)(r.NextDouble() * 2.0 - 1.0);
                lp = Mathf.Lerp(lp, w, 0.02f);
                float env = Mathf.Exp(-t * 0.9f) * Mathf.Clamp01(t * 12f);
                return lp * env * 5.5f;
            });
        }

        AudioClip BuildCrickets()
        {
            System.Random r = new System.Random(47);
            return Build("crickets", 6f, t =>
            {
                float chirp = Mathf.Sin(t * 4200f * Mathf.PI * 2f) * 0.5f + Mathf.Sin(t * 5600f * Mathf.PI * 2f) * 0.3f;
                float gate = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(t * 17f * Mathf.PI * 2f), 6f);
                float swell = 0.6f + 0.4f * Mathf.Sin(t * 0.37f);
                return chirp * gate * swell * 0.5f;
            });
        }

        AudioClip BuildOwl()
        {
            return Build("owl", 1.5f, t =>
            {
                float a = Mathf.Exp(-Mathf.Pow((t - 0.22f) / 0.10f, 2f));
                float b = Mathf.Exp(-Mathf.Pow((t - 0.78f) / 0.13f, 2f));
                float f = 380f - t * 40f;
                return Mathf.Sin(t * f * Mathf.PI * 2f) * (a * 0.7f + b * 0.55f);
            });
        }

        AudioClip BuildBird()
        {
            System.Random r = new System.Random(43);
            float[] notes = { 2400f, 2900f, 2650f, 3100f };
            return Build("bird", 0.55f, t =>
            {
                int i = Mathf.Clamp((int)(t / 0.11f), 0, notes.Length - 1);
                float local = t - i * 0.11f;
                float env = Mathf.Exp(-local * 26f);
                float sweep = notes[i] * (1f + local * 1.4f);
                return Mathf.Sin(t * sweep * Mathf.PI * 2f) * env * 0.35f;
            });
        }
    }
}
