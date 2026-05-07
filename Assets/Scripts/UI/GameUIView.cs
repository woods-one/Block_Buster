using TMPro;
using UnityEngine;

namespace Breaking_Blocks.UI
{
    public sealed class GameUIView : MonoBehaviour
    {
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private TMP_Text _resultText;

        private void Awake()
        {
            HideResult();
        }

        public void ShowGameClear()
        {
            _resultPanel.SetActive(true);
            _resultText.text = "GAME CLEAR";
        }

        public void ShowGameOver()
        {
            _resultPanel.SetActive(true);
            _resultText.text = "GAME OVER";
        }

        public void HideResult()
        {
            _resultPanel.SetActive(false);
        }
    }
}