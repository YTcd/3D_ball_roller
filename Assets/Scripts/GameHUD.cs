using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    [SerializeField]
    private TMP_Text deathText;
    [SerializeField]
    private TMP_Text timeText;

    int shownDeathCount = -1;
    int shownTimeUnit = -1;

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (shownDeathCount != gm.DeathCount)
        {
            shownDeathCount = gm.DeathCount;
            deathText.text = $"Deaths {gm.DeathCount}";
        }

        int timeUnit = (int)(gm.PlayTime * 10f);
        if (shownTimeUnit != timeUnit)
        {
            shownTimeUnit = timeUnit;
            int minutes = timeUnit / 600;
            float seconds = (timeUnit % 600) / 10f;
            timeText.text = $"{minutes:00}:{seconds:00.0}";
        }
    }
}
