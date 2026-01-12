// SaveSlotUI.cs
using System;
using System.Linq;                            //  ← FirstOrDefault
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MultiplayerSample.Persistence
{
    public sealed class SaveSlotUI : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] GameObject occupiedPanel;
        [SerializeField] GameObject emptyPanel;

        [Header("Shared UI")]
        [SerializeField] Button      mainButton;     // одна кнопка «Create / Load»
        [SerializeField] Button      deleteButton;   // крест на занятом слоте

        // поля на панели occupied
        [SerializeField] Image   classIcon;
        [SerializeField] TMP_Text nameText;
        [SerializeField] TMP_Text levelText;

        /* ---------- Events ---------- */
        public event Action<int> OnCreateClicked;
        public event Action<int> OnLoadClicked;
        public event Action<int> OnSlotDeleted;

        /* ---------- state ----------- */
        int               _index;
        bool              _isOccupied;
        CharacterDatabase _db;

        /* ---------- API ------------- */
        public void Initialize(int index, CharacterDatabase db)
        {
            _index = index;
            _db    = db;

            mainButton.onClick.RemoveAllListeners();
            mainButton.onClick.AddListener(MainClicked);

            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(() => OnSlotDeleted?.Invoke(_index));
        }

        public void Setup(SaveSlotData d)
        {
            _isOccupied = d.IsOccupied;

            occupiedPanel.SetActive(_isOccupied);
            emptyPanel  .SetActive(!_isOccupied);
            deleteButton.gameObject.SetActive(_isOccupied);

            if (!_isOccupied) return;

            var def = _db.allDefinitions.FirstOrDefault(x => x.id == d.CharacterId);
            if (def != null)
            {
                classIcon.sprite = def.icon;
                nameText.text    = def.charName;
            }

            levelText.text = $"Lvl.{d.Level}";
        }

        /* ---------- click ------------ */
        void MainClicked()
        {
            if (_isOccupied)
                 OnLoadClicked?.Invoke(_index);
            else OnCreateClicked?.Invoke(_index);
        }
    }
}
