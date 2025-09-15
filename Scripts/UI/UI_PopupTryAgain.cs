using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Blabbers.Game00
{
    public class UI_PopupTryAgain : UI_PopupWindow, ISingleton
    {
        public TextMeshProUGUI field;

        public void OnEnable()
        {
            Singleton.Get<GameplayController>().TogglePause(true);
        }

        public void OnDisable()
        {
            Singleton.Get<GameplayController>().TogglePause(false);
        }

        public void OnDestroy()
        {
            Singleton.Get<GameplayController>().TogglePause(false);
        }

        [HideInInspector]
        public UnityEvent CustomDefeatEvent; // The listener for this event is being added by the PlayerController

        public void TryAgain()
        {
            Debug.Log("<UI_PopupTryAgain> TryAgain()".Colored());
            Singleton.Get<SceneLoader>().ReloadCurrentScene();
        }

        public void CustomRetry()
        {
            Debug.Log("<UI_PopupTryAgain> CustomRetry()".Colored("red"));
            CustomDefeatEvent?.Invoke();
        }

        public void SetDefeatText(string key)
        {
            if (key != "")
            {
                field.LocalizeText(key);
            }
        }
    }
}
