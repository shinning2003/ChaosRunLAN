using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

namespace ChaosRun.UI
{
    public class AbilitySelectController : MonoBehaviour
    {
        [Header("Ability Grid")]
        [SerializeField] private Transform abilityGridParent;
        [SerializeField] private GameObject abilityItemPrefab;

        [Header("Selected Abilities")]
        [SerializeField] private Transform selectedSlotsParent;
        [SerializeField] private GameObject abilitySlotPrefab;

        [Header("Ability Info")]
        [SerializeField] private TextMeshProUGUI abilityNameText;
        [SerializeField] private TextMeshProUGUI abilityDescText;
        [SerializeField] private TextMeshProUGUI abilityStatsText;

        [Header("Buttons")]
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button backButton;

        [Header("Settings")]
        [SerializeField] private int maxAbilities = 3;

        private List<int> selectedAbilities = new List<int>();
        private int hoveredAbilityIndex = -1;

        private struct AbilityInfo
        {
            public string name;
            public string description;
            public float cooldown;
            public float damage;
            public string type;
        }

        private AbilityInfo[] allAbilities = new AbilityInfo[]
        {
            new AbilityInfo { name = "Fireball", description = "Launch a fireball projectile", cooldown = 4, damage = 25, type = "Projectile" },
            new AbilityInfo { name = "Freeze Trap", description = "Place a freezing trap", cooldown = 6, damage = 15, type = "Trap" },
            new AbilityInfo { name = "Speed Boost", description = "Increase movement speed", cooldown = 8, damage = 0, type = "Self" },
            new AbilityInfo { name = "Clone", description = "Create a temporary clone", cooldown = 12, damage = 10, type = "Summon" },
            new AbilityInfo { name = "Shield", description = "Block incoming damage", cooldown = 10, damage = 0, type = "Self" },
            new AbilityInfo { name = "Teleport", description = "Instantly teleport forward", cooldown = 8, damage = 0, type = "Movement" },
            new AbilityInfo { name = "Tornado", description = "Create a damaging vortex", cooldown = 15, damage = 20, type = "AoE" },
            new AbilityInfo { name = "EMP Blast", description = "Stun nearby enemies", cooldown = 12, damage = 0, type = "AoE" },
            new AbilityInfo { name = "Rocket Punch", description = "Charge forward with force", cooldown = 5, damage = 30, type = "Melee" },
            new AbilityInfo { name = "Laser", description = "Fire a precise beam", cooldown = 3, damage = 20, type = "Ranged" },
            new AbilityInfo { name = "Gravity Flip", description = "Reverse gravity temporarily", cooldown = 10, damage = 0, type = "Self" },
            new AbilityInfo { name = "Time Slow", description = "Slow down time for all", cooldown = 20, damage = 0, type = "Global" },
            new AbilityInfo { name = "Drone Strike", description = "Call an aerial strike", cooldown = 12, damage = 35, type = "Targeted" },
            new AbilityInfo { name = "Shockwave", description = "Push back nearby enemies", cooldown = 8, damage = 15, type = "AoE" },
            new AbilityInfo { name = "Trap Mine", description = "Place an explosive mine", cooldown = 6, damage = 25, type = "Trap" },
            new AbilityInfo { name = "Sticky Glue", description = "Slow an enemy", cooldown = 5, damage = 0, type = "Ranged" },
            new AbilityInfo { name = "Poison Cloud", description = "Create toxic area", cooldown = 10, damage = 5, type = "AoE" },
            new AbilityInfo { name = "Thunder Strike", description = "Lightning from above", cooldown = 8, damage = 30, type = "Targeted" },
            new AbilityInfo { name = "Super Jump", description = "Launch into the air", cooldown = 6, damage = 0, type = "Movement" },
            new AbilityInfo { name = "Dash Slash", description = "Dash through enemies", cooldown = 4, damage = 20, type = "Melee" },
            new AbilityInfo { name = "Smoke Bomb", description = "Become invisible", cooldown = 10, damage = 0, type = "Self" },
            new AbilityInfo { name = "Rage Mode", description = "Double damage temporarily", cooldown = 20, damage = 0, type = "Self" },
            new AbilityInfo { name = "Magnetic Pull", description = "Pull enemies toward you", cooldown = 8, damage = 0, type = "AoE" },
            new AbilityInfo { name = "Ice Wall", description = "Create a barrier", cooldown = 10, damage = 0, type = "Obstacle" },
            new AbilityInfo { name = "Homing Missile", description = "Launch seeking missile", cooldown = 8, damage = 30, type = "Projectile" }
        };

        private void Start()
        {
            LoadSavedAbilities();
            PopulateAbilityGrid();
            UpdateSelectedSlots();
            SetupButtons();
        }

        private void LoadSavedAbilities()
        {
            var saved = SaveSystem.SaveManager.Instance?.GetEquippedAbilities();
            if (saved != null && saved.Count > 0)
            {
                selectedAbilities = new List<int>(saved);
            }
            else
            {
                selectedAbilities = new List<int> { 0, 1, 2 };
            }
        }

        private void PopulateAbilityGrid()
        {
            if (abilityGridParent == null) return;

            foreach (Transform child in abilityGridParent)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < allAbilities.Length; i++)
            {
                bool unlocked = SaveSystem.SaveManager.Instance?.IsAbilityUnlocked(i) ?? (i < 3);
                bool isSelected = selectedAbilities.Contains(i);

                if (abilityItemPrefab != null)
                {
                    GameObject item = Instantiate(abilityItemPrefab, abilityGridParent);
                    AbilityItemDisplay display = item.GetComponent<AbilityItemDisplay>();
                    if (display != null)
                    {
                        display.SetAbilityInfo(allAbilities[i], i, unlocked, isSelected, OnAbilityClicked, OnAbilityHovered);
                    }
                }
            }
        }

        private void OnAbilityClicked(int index)
        {
            if (selectedAbilities.Contains(index))
            {
                selectedAbilities.Remove(index);
            }
            else if (selectedAbilities.Count < maxAbilities)
            {
                selectedAbilities.Add(index);
            }

            UpdateSelectedSlots();
            UpdateAbilityGridSelection();
            UpdateConfirmButton();
        }

        private void OnAbilityHovered(int index)
        {
            hoveredAbilityIndex = index;
            UpdateAbilityInfo();
        }

        private void UpdateAbilityInfo()
        {
            if (hoveredAbilityIndex < 0 || hoveredAbilityIndex >= allAbilities.Length) return;

            AbilityInfo info = allAbilities[hoveredAbilityIndex];

            if (abilityNameText != null) abilityNameText.text = info.name;
            if (abilityDescText != null) abilityDescText.text = info.description;
            if (abilityStatsText != null)
            {
                abilityStatsText.text = $"Type: {info.type}\nCooldown: {info.cooldown}s\nDamage: {info.damage}";
            }
        }

        private void UpdateSelectedSlots()
        {
            if (selectedSlotsParent == null) return;

            foreach (Transform child in selectedSlotsParent)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < maxAbilities; i++)
            {
                if (abilitySlotPrefab != null)
                {
                    GameObject slot = Instantiate(abilitySlotPrefab, selectedSlotsParent);
                    AbilitySlotDisplay slotDisplay = slot.GetComponent<AbilitySlotDisplay>();
                    if (slotDisplay != null)
                    {
                        if (i < selectedAbilities.Count)
                        {
                            slotDisplay.SetAbility(allAbilities[selectedAbilities[i]], selectedAbilities[i], OnRemoveAbility);
                        }
                        else
                        {
                            slotDisplay.SetEmpty(i + 1);
                        }
                    }
                }
            }
        }

        private void OnRemoveAbility(int index)
        {
            selectedAbilities.Remove(index);
            UpdateSelectedSlots();
            UpdateAbilityGridSelection();
            UpdateConfirmButton();
        }

        private void UpdateAbilityGridSelection()
        {
            foreach (Transform child in abilityGridParent)
            {
                AbilityItemDisplay display = child.GetComponent<AbilityItemDisplay>();
                if (display != null)
                {
                    display.SetSelected(selectedAbilities.Contains(display.AbilityIndex));
                }
            }
        }

        private void UpdateConfirmButton()
        {
            if (confirmButton != null)
            {
                confirmButton.interactable = selectedAbilities.Count == maxAbilities;
            }
        }

        private void SetupButtons()
        {
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirmClicked);
            if (backButton != null) backButton.onClick.AddListener(OnBackClicked);
        }

        private void OnConfirmClicked()
        {
            if (selectedAbilities.Count != maxAbilities) return;

            selectedAbilities.Sort();
            SaveSystem.SaveManager.Instance?.SetEquippedAbilities(new List<int>(selectedAbilities));
            SaveSystem.SaveManager.Instance?.SaveGame();

            string mapName = PlayerPrefs.GetString("SelectedMap", "Jungle");
            Core.SceneLoader.Instance?.LoadGameScene(mapName);
        }

        private void OnBackClicked()
        {
            UIManager.Instance?.ShowCharacterSelect();
        }
    }

    public class AbilityItemDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color lockedColor = new Color(0.15f, 0.15f, 0.15f);
        [SerializeField] private Color unlockedColor = new Color(0.25f, 0.25f, 0.4f);
        [SerializeField] private Color selectedColor = new Color(0.5f, 0.3f, 0.7f);

        private int abilityIndex;
        private bool isUnlocked;
        private System.Action<int> onClick;
        private System.Action<int> onHover;

        public int AbilityIndex => abilityIndex;

        public void SetAbilityInfo(AbilitySelectController.AbilityInfo info, int index, bool unlocked, bool selected, System.Action<int> onClick, System.Action<int> onHover)
        {
            abilityIndex = index;
            isUnlocked = unlocked;
            this.onClick = onClick;
            this.onHover = onHover;

            if (nameText != null) nameText.text = info.name;
            if (cooldownText != null) cooldownText.text = $"{info.cooldown}s";
            if (backgroundImage != null)
            {
                backgroundImage.color = selected ? selectedColor : (unlocked ? unlockedColor : lockedColor);
            }

            Button btn = GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => this.onClick?.Invoke(abilityIndex));

                var events = btn.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
                var enterTrigger = new UnityEngine.EventSystems.EventTrigger.Entry();
                enterTrigger.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
                enterTrigger.callback.AddListener((data) => this.onHover?.Invoke(abilityIndex));
                events.triggers.Add(enterTrigger);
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

    public class AbilitySlotDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI slotNumberText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button removeButton;

        private int abilityIndex;
        private System.Action<int> onRemove;

        public void SetAbility(AbilitySelectController.AbilityInfo info, int index, System.Action<int> onRemove)
        {
            abilityIndex = index;
            this.onRemove = onRemove;

            if (nameText != null) nameText.text = info.name;
            if (slotNumberText != null) slotNumberText.gameObject.SetActive(false);
            if (backgroundImage != null) backgroundImage.color = new Color(0.4f, 0.3f, 0.6f);

            if (removeButton != null)
            {
                removeButton.gameObject.SetActive(true);
                removeButton.onClick.RemoveAllListeners();
                removeButton.onClick.AddListener(() => this.onRemove?.Invoke(abilityIndex));
            }
        }

        public void SetEmpty(int slotNumber)
        {
            if (nameText != null) nameText.text = "";
            if (slotNumberText != null)
            {
                slotNumberText.gameObject.SetActive(true);
                slotNumberText.text = slotNumber.ToString();
            }
            if (backgroundImage != null) backgroundImage.color = new Color(0.15f, 0.15f, 0.15f);
            if (removeButton != null) removeButton.gameObject.SetActive(false);
        }
    }
}
