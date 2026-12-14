using UnityEngine;

namespace MetroPulse
{
    public class GameHUD : MonoBehaviour
    {
        GUIStyle titleStyle, infoStyle, buttonStyle;

        void OnGUI()
        {
            if (titleStyle == null)
            {
                titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
                infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
                buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
            }

            GameManager gm = GameManager.Instance;
            if (!gm) return;

            GUI.Label(new Rect(20, 18, 520, 38), "METRO PULSE  //  WORLD RUSH", titleStyle);
            GUI.Label(new Rect(20, 60, 400, 30), "DISTANCE  " + Mathf.FloorToInt(gm.Distance) + " m", infoStyle);
            GUI.Label(new Rect(20, 88, 400, 30), "PULSE COINS  " + gm.Coins, infoStyle);
            GUI.Label(new Rect(20, Screen.height - 42, 700, 30), "A/D or ←/→  LANE     SPACE  JUMP     S  SLIDE     SWIPE ON MOBILE", infoStyle);

            if (gm.IsGameOver)
            {
                GUI.Box(new Rect(Screen.width / 2 - 170, Screen.height / 2 - 95, 340, 190), "");
                GUI.Label(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 70, 260, 35), "RUN OVER", titleStyle);
                GUI.Label(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 30, 260, 30), "Distance: " + Mathf.FloorToInt(gm.Distance) + " m", infoStyle);
                if (GUI.Button(new Rect(Screen.width / 2 - 90, Screen.height / 2 + 20, 180, 45), "RUN AGAIN", buttonStyle))
                    gm.Restart();
            }
        }
    }
}
