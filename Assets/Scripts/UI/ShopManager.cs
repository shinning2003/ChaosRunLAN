using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ChaosRun.UI
{
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject shopPanel;
        [SerializeField] private Transform charactersGrid;
        [SerializeField] private Transform skinsGrid;
        [SerializeField] private Transform abilitiesGrid;
        [SerializeField] private Transform emotesGrid;
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private GameObject characterItemPrefab;
        [SerializeField] private GameObject skinItemPrefab;
        [SerializeField] private GameObject abilityItemPrefab;
        [SerializeField] private GameObject emoteItemPrefab;

        [Header("Tabs")]
        [SerializeField] private Button charactersTab;
        [SerializeField] private Button skinsTab;
        [SerializeField] private Button abilitiesTab;
        [SerializeField] private Button emotesTab;

        private ShopTab currentTab = ShopTab.Characters;

        public enum ShopTab
        {
            Characters,
            Skins,
            Abilities,
            Emotes
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            SetupTabs();
            RefreshShop();
        }

        private void SetupTabs()
        {
            if (charactersTab != null)
            {
                charactersTab.onClick.AddListener(() => SwitchTab(ShopTab.Characters));
            }
            if (skinsTab != null)
            {
                skinsTab.onClick.AddListener(() => SwitchTab(ShopTab.Skins));
            }
            if (abilitiesTab != null)
            {
                abilitiesTab.onClick.AddListener(() => SwitchTab(ShopTab.Abilities));
            }
            if (emotesTab != null)
            {
                emotesTab.onClick.AddListener(() => SwitchTab(ShopTab.Emotes));
            }
        }

        public void ShowShop()
        {
            if (shopPanel != null) shopPanel.SetActive(true);
            RefreshShop();
        }

        public void HideShop()
        {
            if (shopPanel != null) shopPanel.SetActive(false);
        }

        public void SwitchTab(ShopTab tab)
        {
            currentTab = tab;
            RefreshShop();
        }

        public void RefreshShop()
        {
            UpdateCoinsDisplay();

            switch (currentTab)
            {
                case ShopTab.Characters:
                    RefreshCharacters();
                    break;
                case ShopTab.Skins:
                    RefreshSkins();
                    break;
                case ShopTab.Abilities:
                    RefreshAbilities();
                    break;
                case ShopTab.Emotes:
                    RefreshEmotes();
                    break;
            }
        }

        private void UpdateCoinsDisplay()
        {
            if (coinsText != null)
            {
                coinsText.text = $"💰 {SaveSystem.SaveManager.Instance.GetCoins()}";
            }
        }

        private void RefreshCharacters()
        {
            ClearGrid(charactersGrid);

            var characters = Core.CharacterManager.Instance.GetAllCharacters();
            foreach (var character in characters)
            {
                if (characterItemPrefab != null)
                {
                    GameObject item = Instantiate(characterItemPrefab, charactersGrid);
                    ShopItemDisplay display = item.GetComponent<ShopItemDisplay>();
                    if (display != null)
                    {
                        bool unlocked = Core.CharacterManager.Instance.IsCharacterUnlocked(character.Id);
                        display.Setup(character.Name, character.UnlockCost, unlocked, () => OnCharacterPurchase(character.Id));
                    }
                }
            }
        }

        private void RefreshSkins()
        {
            ClearGrid(skinsGrid);

            int selectedCharId = Core.CharacterManager.Instance.GetSelectedCharacter()?.Id ?? 0;
            var skins = Core.CharacterManager.Instance.GetAllSkins(selectedCharId);

            foreach (var skin in skins)
            {
                if (skinItemPrefab != null)
                {
                    GameObject item = Instantiate(skinItemPrefab, skinsGrid);
                    ShopItemDisplay display = item.GetComponent<ShopItemDisplay>();
                    if (display != null)
                    {
                        bool unlocked = Core.CharacterManager.Instance.IsSkinUnlocked(skin.Id);
                        display.Setup(skin.Name, skin.UnlockCost, unlocked, () => OnSkinPurchase(skin.Id));
                    }
                }
            }
        }

        private void RefreshAbilities()
        {
            ClearGrid(abilitiesGrid);

            var abilityTypes = (Abilities.AbilityType[])Enum.GetValues(typeof(Abilities.AbilityType));
            foreach (var abilityType in abilityTypes)
            {
                if (abilityItemPrefab != null)
                {
                    GameObject item = Instantiate(abilityItemPrefab, abilitiesGrid);
                    ShopItemDisplay display = item.GetComponent<ShopItemDisplay>();
                    if (display != null)
                    {
                        int abilityId = (int)abilityType;
                        bool unlocked = SaveSystem.SaveManager.Instance.IsAbilityUnlocked(abilityId);
                        int cost = abilityId < 3 ? 0 : 200 + (abilityId * 50);
                        display.Setup(abilityType.ToString(), cost, unlocked, () => OnAbilityPurchase(abilityId));
                    }
                }
            }
        }

        private void RefreshEmotes()
        {
            ClearGrid(emotesGrid);

            var emotes = EmoteSystem.Instance?.GetAllEmotes();
            if (emotes != null)
            {
                foreach (var emote in emotes)
                {
                    if (emoteItemPrefab != null)
                    {
                        GameObject item = Instantiate(emoteItemPrefab, emotesGrid);
                        ShopItemDisplay display = item.GetComponent<ShopItemDisplay>();
                        if (display != null)
                        {
                            bool unlocked = EmoteSystem.Instance.IsEmoteUnlocked(emote.Id);
                            display.Setup(emote.Name, emote.UnlockCost, unlocked, () => OnEmotePurchase(emote.Id));
                        }
                    }
                }
            }
        }

        private void ClearGrid(Transform grid)
        {
            if (grid == null) return;

            foreach (Transform child in grid)
            {
                Destroy(child.gameObject);
            }
        }

        private void OnCharacterPurchase(int characterId)
        {
            if (Core.CharacterManager.Instance.UnlockCharacter(characterId))
            {
                RefreshShop();
            }
        }

        private void OnSkinPurchase(int skinId)
        {
            if (Core.CharacterManager.Instance.UnlockSkin(skinId))
            {
                RefreshShop();
            }
        }

        private void OnAbilityPurchase(int abilityId)
        {
            if (SaveSystem.SaveManager.Instance.SpendCoins(200 + (abilityId * 50)))
            {
                SaveSystem.SaveManager.Instance.UnlockAbility(abilityId);
                RefreshShop();
            }
        }

        private void OnEmotePurchase(int emoteId)
        {
            if (EmoteSystem.Instance.UnlockEmote(emoteId))
            {
                RefreshShop();
            }
        }

        public void OnCloseClicked()
        {
            HideShop();
        }
    }

    public class ShopItemDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI statusText;
        [SerializeField] private Button actionButton;
        [SerializeField] private Image iconImage;

        private System.Action onPurchase;
        private bool isUnlocked;

        public void Setup(string name, int cost, bool unlocked, System.Action onPurchaseCallback)
        {
            isUnlocked = unlocked;
            onPurchase = onPurchaseCallback;

            if (nameText != null) nameText.text = name;
            if (costText != null) costText.text = cost > 0 ? $"{cost} 💰" : "Free";

            if (actionButton != null)
            {
                actionButton.onClick.RemoveAllListeners();

                if (unlocked)
                {
                    if (statusText != null) statusText.text = "Owned";
                    actionButton.interactable = true;
                    actionButton.onClick.AddListener(OnSelect);
                }
                else
                {
                    if (statusText != null) statusText.text = "Locked";
                    int coins = SaveSystem.SaveManager.Instance.GetCoins();
                    actionButton.interactable = coins >= cost;
                    actionButton.onClick.AddListener(OnBuy);
                }
            }
        }

        private void OnBuy()
        {
            onPurchase?.Invoke();
        }

        private void OnSelect()
        {
            Debug.Log("Selected item");
        }
    }
}
