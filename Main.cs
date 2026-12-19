using System;
using UnityEngine;
using UnityModManagerNet;

namespace KingmakerFpsLimiter
{
    public class Settings : UnityModManager.ModSettings
    {
        public bool LimitEnabled = true;
        public int TargetFps = 60;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }

    public static class Main
    {
        private static readonly int[] Presets = { 30, 60, 90, 120, 144, 165, 240 };
        private const float FpsSampleSeconds = 0.5f;

        // Rango estricto permitido para el limite de FPS.
        private const int MinFps = 30;
        private const int MaxFps = 240;

        private static Settings settings;
        private static bool modActive;
        private static string fpsText;

        // Valores originales del juego, para restaurarlos al desactivar el limitador o el mod.
        private static int originalTargetFrameRate;
        private static int originalVSyncCount;

        // Contador de FPS: se promedia sobre una ventana de tiempo para que sea legible.
        private static float sampleTime;
        private static int sampleFrames;
        private static float shownFps;

        private static bool Load(UnityModManager.ModEntry modEntry)
        {
            settings = UnityModManager.ModSettings.Load<Settings>(modEntry);
            // Si el archivo de configuracion guardado tiene un valor fuera de rango, se corrige.
            settings.TargetFps = Mathf.Clamp(settings.TargetFps, MinFps, MaxFps);
            fpsText = settings.TargetFps.ToString();

            originalTargetFrameRate = Application.targetFrameRate;
            originalVSyncCount = QualitySettings.vSyncCount;

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnUpdate = OnUpdate;
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            modActive = value;
            Apply();
            return true;
        }

        private static void OnUpdate(UnityModManager.ModEntry modEntry, float dt)
        {
            if (!modActive)
                return;

            // Medicion de FPS promediada.
            sampleTime += Time.unscaledDeltaTime;
            sampleFrames++;
            if (sampleTime >= FpsSampleSeconds)
            {
                shownFps = sampleFrames / sampleTime;
                sampleTime = 0f;
                sampleFrames = 0;
            }

            // El juego puede volver a tocar VSync al cambiar opciones graficas o de escena,
            // asi que se reaplica solo cuando los valores dejan de coincidir (chequeo muy barato).
            if (settings.LimitEnabled &&
                (Application.targetFrameRate != settings.TargetFps || QualitySettings.vSyncCount != 0))
            {
                Apply();
            }
        }

        private static void Apply()
        {
            if (modActive && settings.LimitEnabled)
            {
                // Unity ignora targetFrameRate si VSync esta activado, asi que se fuerza apagado.
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = Mathf.Clamp(settings.TargetFps, MinFps, MaxFps);
            }
            else
            {
                Application.targetFrameRate = originalTargetFrameRate;
                QualitySettings.vSyncCount = originalVSyncCount;
            }
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            bool limitEnabled = GUILayout.Toggle(settings.LimitEnabled, " Limit FPS (forces VSync off while enabled)");

            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Max FPS (" + MinFps + "-" + MaxFps + "): ", GUILayout.ExpandWidth(false));
            string newText = GUILayout.TextField(fpsText, 3, GUILayout.Width(50));
            GUILayout.Label("  Presets: ", GUILayout.ExpandWidth(false));
            foreach (int preset in Presets)
            {
                if (GUILayout.Button(preset.ToString(), GUILayout.ExpandWidth(false)))
                {
                    newText = preset.ToString();
                }
            }
            GUILayout.EndHorizontal();

            bool changed = limitEnabled != settings.LimitEnabled;
            settings.LimitEnabled = limitEnabled;

            fpsText = newText;
            int parsed;
            // Solo se acepta un valor dentro del rango; mientras se escribe, lo invalido se ignora.
            if (int.TryParse(newText, out parsed) && parsed >= MinFps && parsed <= MaxFps)
            {
                if (parsed != settings.TargetFps)
                {
                    settings.TargetFps = parsed;
                    changed = true;
                }
            }

            if (changed)
                Apply();

            GUILayout.Space(8);
            GUILayout.Label("Current FPS: " + shownFps.ToString("0"));
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            // Al cerrar el menu, el campo vuelve a mostrar el valor realmente aplicado.
            fpsText = settings.TargetFps.ToString();
            settings.Save(modEntry);
        }
    }
}
