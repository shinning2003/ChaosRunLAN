using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace ChaosRun.UI
{
    public class CharacterSelectController : MonoBehaviour
    {
        [Header("Character Display")]
        [SerializeField] private Transform characterGridParent;
        [SerializeField] private GameObject characterItemPrefab;

        [Header("Character Info")]
        [SerializeField] private TextMeshProUGUI characterNameText;
        [SerializeField] private TextMeshProUGUI characterDescText;
        [SerializeField] private Image characterPreviewImage;
        [SerializeField] private TextMeshProUGUI characterStatsText;

        [Header("Skin Selection")]
        [SerializeField] private Transform skinGridParent;
        [SerializeField] private GameObject skinItemPrefab;

        [Header("Buttons")]
        [SerializeField] private Button selectButton;
        [SerializeField] private Button backButton;

        [Header("Character Data")]
        [SerializeField] private List<CharacterInfo> characters = new List<CharacterInfo>();

        private int selectedCharacterIndex = -1;
        private int selectedSkinIndex = -1;

        [System.Serializable]
        public struct CharacterInfo
        {
            public string name;
            public string description;
            public Sprite previewSprite;
            public int unlockCost;
            public float speed;
            public float jump;
            public float health;
        }

        private void Start()
        {
            InitializeCharacters();
            SetupButtons();
            LoadSelection();
        }

        private void InitializeCharacters()
        {
            if (characters.Count == 0)
            {
                characters = new List<CharacterInfo>
                {
                    new CharacterInfo { name = "Dash", description = "Balanced fighter with quick reflexes", speed = 8, jump = 7, health = 8, unlockCost = 0 },
                    new CharacterInfo { name = "Bounce", description = "High jumper with springy moves", speed = 7, jump = 10, health = 6, unlockCost = 100 },
                    new CharacterInfo { name = "Tank", description = "Heavy hitter with high health", speed = 5, jump = 5, health = 10, unlockCost = 150 },
                    new CharacterInfo { name = "Swift", description = "Fast and agile speedster", speed = 10, jump = 8, health = 5, unlockCost = 200 },
                    new CharacterInfo { name = "Ghost", description = "Sneaky and elusive phantom", speed = 8, jump = 7, health = 7, unlockCost = 250 },
                    new CharacterInfo { name = "Spark", description = "Electric shock specialist", speed = 7, jump = 7, health = 8, unlockCost = 300 },
                    new CharacterInfo { name = "Frost", description = "Ice-cold freeze master", speed = 6, jump = 7, health = 8, unlockCost = 350 },
                    new CharacterInfo { name = "Blaze", description = "Fire-powered damage dealer", speed = 8, jump = 6, health = 7, unlockCost = 400 },
                    new CharacterInfo { name = "Shadow", description = "Dark stealth operative", speed = 9, jump = 8, health = 6, unlockCost = 500 },
                    new CharacterInfo { name = "Nova", description = "Cosmic energy wielder", speed = 7, jump = 8, health = 9, unlockCost = 600 }
                };
            }

            PopulateCharacterGrid();
        }

        private void PopulateCharacterGrid()
        {
            if (characterGridParent == null) return;

            foreach (Transform child in characterGridParent)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < characters.Count; i++)
            {
                bool unlocked = SaveSystem.SaveManager.Instance?.IsCharacterUnlocked(i) ?? (i == 0);

                if (characterItemPrefab != null)
                {
                    GameObject item = Instantiate(characterItemPrefab, characterGridParent);
                    CharacterItemDisplay display = item.GetComponent<CharacterItemDisplay>();
                    if (display != null)
                    {
                        display.SetCharacterInfo(characters[i], i, unlocked, OnCharacterSelected);
                    }
                }
            }
        }

        private void OnCharacterSelected(int index)
        {
            selectedCharacterIndex = index;
            selectedSkinIndex = 0;

            UpdateCharacterDisplay();
            PopulateSkinGrid();
        }

        private void UpdateCharacterDisplay()
        {
            if (selectedCharacterIndex < 0 || selectedCharacterIndex >= characters.Count) return;

            CharacterInfo info = characters[selectedCharacterIndex];

            if (characterNameText != null) characterNameText.text = info.name;
            if (characterDescText != null) characterDescText.text = info.description;
            if (characterPreviewImage != null && info.previewSprite != null)
            {
                characterPreviewImage.sprite = info.previewSprite;
            }

            if (characterStatsText != null)
            {
                characterStatsText.text = $"SPD: {CreateBar(info.speed, 10)}\n" +
                                         $"JMP: {CreateBar(info.jump, 10)}\n" +
                                         $"HP:  {CreateBar(info.health, 10)}";
            }

            bool unlocked = SaveSystem.SaveManager.Instance?.IsCharacterUnlocked(selectedCharacterIndex) ?? (selectedCharacterIndex == 0);
            if (selectButton != null)
            {
                selectButton.interactable = unlocked;
                TextMeshProUGUI btnText = selectButton.GetComponentInChildren<TextMeshProUGUI>();
                if (btnText != null)
                {
                    btnText.text = unlocked ? "SELECT" : $"UNLOCK ({info.unlockCost} Coins)";
                }
            }
        }

        private string CreateBar(float value, float max)
        {
            int filled = Mathf.RoundToInt(value / max * 5);
            string bar = "";
            for (int i = 0; i < 5; i++)
            {
                bar += i < filled ? "█" : "░";
            }
            return bar;
        }

        private void PopulateSkinGrid()
        {
            if (skinGridParent == null) return;

            foreach (Transform child in skinGridParent)
            {
                Destroy(child.gameObject);
            }

            string[] skinNames = new string[] { "Classic", "Neon", "Dark", "Gold", "Rainbow", "Galaxy" };

            for (int i = 0; i < skinNames.Length; i++)
            {
                bool unlocked = SaveSystem.SaveManager.Instance?.IsSkinUnlocked(i) ?? (i == 0);

                if (skinItemPrefab != null)
                {
                    GameObject item = Instantiate(skinItemPrefab, skinGridParent);
                    SkinItemDisplay display = item.GetComponent<SkinItemDisplay>();
                    if (display != null)
                    {
                        display.SetSkinInfo(skinNames[i], i, unlocked, OnSkinSelected);
                    }
                }
            }
        }

        private void OnSkinSelected(int index)
        {
            selectedSkinIndex = index;
        }

        private void SetupButtons()
        {
            if (selectButton != null) selectButton.onClick.AddListener(OnSelectClicked);
            if (backButton != null) backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnSelectClicked()
        {
            if (selectedCharacterIndex < 0) return;

            bool unlocked = SaveSystem.SaveManager.Instance?.IsCharacterUnlocked(selectedCharacterIndex) ?? (selectedCharacterIndex == 0);

            if (!unlocked)
            {
                CharacterInfo info = characters[selectedCharacterIndex];
                if (SaveSystem.SaveManager.Instance?.SpendCoins(info.unlockCost) == true)
                {
                    SaveSystem.SaveManager.Instance?.UnlockCharacter(selectedCharacterIndex);
                    SaveSystem.SaveManager.Instance?.SaveGame();
                    unlocked = true;
                    PopulateCharacterGrid();
                    UpdateCharacterDisplay();
                }
                return;
            }

            SaveSystem.SaveManager.Instance?.SetSelectedCharacter(selectedCharacterIndex);
            if (selectedSkinIndex >= 0)
            {
                SaveSystem.SaveManager.Instance?.SetSelectedSkin(selectedSkinIndex);
            }
            SaveSystem.SaveManager.Instance?.SaveGame();

            UIManager.Instance?.ShowAbilitySelect();
        }

        private void OnBackClicked()
        {
            UIManager.Instance?.ShowMainMenu();
        }

        private void LoadSelection()
        {
            selectedCharacterIndex = SaveSystem.SaveManager.Instance?.GetSelectedCharacter() ?? 0;
            selectedSkinIndex = SaveSystem.SaveManager.Instance?.GetSelectedSkin() ?? 0;
            OnCharacterSelected(selectedCharacterIndex);
        }
    }

    public class CharacterItemDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color lockedColor = new Color(0.2f, 0.2f, 0.2f);
        [SerializeField] private Color unlockedColor = new Color(0.3f, 0.3f, 0.5f);
        [SerializeField] private Color selectedColor = new Color(0.5f, 0.3f, 0.7f);

        private int characterIndex;
        private bool isUnlocked;
        private System.Action<int> onSelect;

        public void SetCharacterInfo(CharacterSelectController.CharacterInfo info, int index, bool unlocked, System.Action<int> onSelect)
        {
            characterIndex = index;
            isUnlocked = unlocked;
            this.onSelect = onSelect;

            if (nameText != null) nameText.text = info.name;
            if (backgroundImage != null) backgroundImage.color = unlocked ? unlockedColor : lockedColor;

            Button btn = GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => this.onSelect?.Invoke(characterIndex));
            }
        }

        public void SetSelected(bool selected)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = selected ? selectedColor : (isUnlocked ? unlockedColor : lockedColor);
            }
        }
    }

    public class SkinItemDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color lockedColor = new Color(0.2f, 0.2f, 0.2f);
        [SerializeField] private Color unlockedColor = new Color(0.3f, 0.3f, 0.5f);
        [SerializeField] private Color selectedColor = new Color(0.5f, 0.3f, 0.7f);

        private int skinIndex;
        private bool isUnlocked;
        private System.Action<int> onSelect;

        public void SetSkinInfo(string name, int index, bool unlocked, System.Action<int> onSelect)
        {
            skinIndex = index;
            isUnlocked = unlocked;
            this.onSelect = onSelect;

            if (nameText != null) nameText.text = name;
            if (backgroundImage != null) backgroundImage.color = unlocked ? unlockedColor : lockedColor;

            Button btn = GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => this.onSelect?.Invoke(skinIndex));
            }
        }

        public void SetSelected(bool selected)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = selected ? selectedColor : (isUnlocked ? unlockedColor : lockedColor);
            }
        }
    }
}
