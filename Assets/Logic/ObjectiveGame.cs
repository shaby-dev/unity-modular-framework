using UnityEngine;
namespace ModularFramework
{
    public sealed class ObjectiveGame : MonoBehaviour
    {
        private SequenceRound model;
        private bool paused, saved;
        private GUIStyle label;
        private void Awake()
        {
            MobileSettings.Apply();
            var camera = gameObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.04f, .08f, .13f);
        }
        private void StartGame() { model = new SequenceRound(); paused = false; saved = false; }
        private void OnApplicationFocus(bool focused)
        {
            if (!focused) OnApplicationPause(true);
        }

        private void OnApplicationPause(bool value) { if (value && model != null) paused = true; }
        private bool Button(float x, float y, string title) => GUI.Button(new Rect(x, y, 180, 65), title);
        private void OnGUI()
        {
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 22, wordWrap = true };
            GUI.skin.button.fontSize = 20;
            GUI.skin.box.fontSize = 18;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Min(safe.width / 1000f, safe.height / 600f);
            GUI.matrix = Matrix4x4.TRS(new Vector3(safe.center.x - 500 * scale, Screen.height - safe.center.y - 300 * scale, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.Label(new Rect(30, 20, 950, 60), "Signal Sequence", label);
            if (MobileSettings.Draw()) return;
            if (model == null)
            {
                GUI.Label(new Rect(30, 120, 920, 200), "Repeat the signal sequence shown above the controls. Clear three rounds. A wrong signal restarts the current round.", label);
                GUI.Label(new Rect(30, 340, 900, 60), "Best score " + PlayerPrefs.GetInt("ModularFramework.best"), label);
                if (Button(30, 430, "Play")) StartGame();
                return;
            }
            bool won = model.Won;
            bool lost = false;
            if (won || lost)
            {
                int score = won ? Mathf.Max(100, 1000 - model.Errors * 50) : 0;
                if (!saved) { PlayerPrefs.SetInt("ModularFramework.best", Mathf.Max(score, PlayerPrefs.GetInt("ModularFramework.best"))); PlayerPrefs.Save(); saved = true; }
                GUI.Label(new Rect(30, 150, 900, 80), won ? "Complete! Score " + score : "Try again", label);
                if (Button(30, 300, "Retry")) StartGame();
                if (Button(300, 300, "Main menu")) model = null;
                return;
            }
            if (paused)
            {
                if (Button(30, 200, "Resume")) paused = false;
                if (Button(300, 200, "Main menu")) model = null;
                return;
            }
            GUI.Label(new Rect(30, 130, 920, 80), "Round " + (model.Round + 1) + " / 3   Sequence " + model.Hint, label);
            GUI.Label(new Rect(30, 220, 920, 60), "Accepted " + model.Progress + "   Mistakes " + model.Errors, label);
            for (int i = 0; i < 3; i++) if (Button(30 + i * 300, 340, SequenceRound.Signals[i])) model.Submit(SequenceRound.Signals[i]);
            if (Button(750, 510, "Pause")) paused = true;
        }
    }
}
