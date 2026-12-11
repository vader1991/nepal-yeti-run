using UnityEngine;
using UnityEngine.UI;
using NepalYetiRun.Core;
using NepalYetiRun.Player;
using NepalYetiRun.Services;

namespace NepalYetiRun.UI
{
    public class MenuUI : MonoBehaviour
    {
        [SerializeField] private Text bestText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text selectedText;

        private void Start()
        {
            Refresh();
        }

        public void Play()
        {
            if (GameManager.Instance != null) GameManager.Instance.StartRun();
        }

        public void SelectBoy() { Select(CharacterType.Boy); }
        public void SelectGirl() { Select(CharacterType.Girl); }
        public void SelectLakhe() { Select(CharacterType.Lakhe); }

        private void Select(CharacterType type)
        {
            CharacterSelector.SaveSelection(type);
            Refresh();
        }

        public void Refresh()
        {
            var data = SaveService.Load();
            if (bestText != null) bestText.text = "Best: " + data.bestDistance + " m";
            if (coinsText != null) coinsText.text = "Coins: " + data.totalCoins;
            if (selectedText != null) selectedText.text = "Selected: " + ((CharacterType)data.selectedCharacter).ToString();
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
