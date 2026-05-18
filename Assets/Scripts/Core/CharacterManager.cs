using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaosRun.Core
{
    public class CharacterManager : MonoBehaviour
    {
        public static CharacterManager Instance { get; private set; }

        [SerializeField] private List<CharacterData> allCharacters;
        [SerializeField] private List<SkinData> allSkins;

        private CharacterData selectedCharacter;
        private SkinData selectedSkin;

        public event Action<CharacterData> OnCharacterSelected;
        public event Action<SkinData> OnSkinSelected;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeDefaultData();
            LoadSelections();
        }

        private void InitializeDefaultData()
        {
            if (allCharacters == null || allCharacters.Count == 0)
            {
                allCharacters = new List<CharacterData>
                {
                    new CharacterData { Id = 0, Name = "Dash", Description = "Balanced runner", UnlockCost = 0, BaseSpeed = 8f, BaseJump = 15f, BaseHealth = 100f },
                    new CharacterData { Id = 1, Name = "Bounce", Description = "High jumper", UnlockCost = 500, BaseSpeed = 7f, BaseJump = 18f, BaseHealth = 90f },
                    new CharacterData { Id = 2, Name = "Tank", Description = "Heavy hitter", UnlockCost = 500, BaseSpeed = 6f, BaseJump = 12f, BaseHealth = 150f },
                    new CharacterData { Id = 3, Name = "Swift", Description = "Speed demon", UnlockCost = 750, BaseSpeed = 10f, BaseJump = 14f, BaseHealth = 80f },
                    new CharacterData { Id = 4, Name = "Ghost", Description = "Phase master", UnlockCost = 1000, BaseSpeed = 8f, BaseJump = 15f, BaseHealth = 100f },
                    new CharacterData { Id = 5, Name = "Spark", Description = "Electric speed", UnlockCost = 1000, BaseSpeed = 9f, BaseJump = 16f, BaseHealth = 85f },
                    new CharacterData { Id = 6, Name = "Frost", Description = "Ice controller", UnlockCost = 1500, BaseSpeed = 7f, BaseJump = 15f, BaseHealth = 110f },
                    new CharacterData { Id = 7, Name = "Blaze", Description = "Fire power", UnlockCost = 1500, BaseSpeed = 8f, BaseJump = 14f, BaseHealth = 105f },
                    new CharacterData { Id = 8, Name = "Shadow", Description = "Dark ninja", UnlockCost = 2000, BaseSpeed = 9f, BaseJump = 17f, BaseHealth = 95f },
                    new CharacterData { Id = 9, Name = "Nova", Description = "Cosmic force", UnlockCost = 2500, BaseSpeed = 8f, BaseJump = 16f, BaseHealth = 120f }
                };
            }

            if (allSkins == null || allSkins.Count == 0)
            {
                allSkins = new List<SkinData>
                {
                    new SkinData { Id = 0, Name = "Classic Red", CharacterId = 0, UnlockCost = 0, Color = new Color(1f, 0.2f, 0.2f) },
                    new SkinData { Id = 1, Name = "Classic Blue", CharacterId = 0, UnlockCost = 200, Color = new Color(0.2f, 0.4f, 1f) },
                    new SkinData { Id = 2, Name = "Classic Green", CharacterId = 0, UnlockCost = 200, Color = new Color(0.2f, 1f, 0.4f) },
                    new SkinData { Id = 3, Name = "Classic Gold", CharacterId = 0, UnlockCost = 500, Color = new Color(1f, 0.84f, 0f) },
                    new SkinData { Id = 4, Name = "Classic Black", CharacterId = 0, UnlockCost = 300, Color = new Color(0.2f, 0.2f, 0.2f) },
                    new SkinData { Id = 5, Name = "Classic White", CharacterId = 0, UnlockCost = 300, Color = new Color(0.9f, 0.9f, 0.9f) },
                    new SkinData { Id = 6, Name = "Neon Pink", CharacterId = 0, UnlockCost = 400, Color = new Color(1f, 0.4f, 0.7f) },
                    new SkinData { Id = 7, Name = "Neon Cyan", CharacterId = 0, UnlockCost = 400, Color = new Color(0f, 1f, 1f) },
                    new SkinData { Id = 8, Name = "Neon Purple", CharacterId = 0, UnlockCost = 400, Color = new Color(0.6f, 0.2f, 1f) },
                    new SkinData { Id = 9, Name = "Neon Orange", CharacterId = 0, UnlockCost = 400, Color = new Color(1f, 0.5f, 0f) },
                    new SkinData { Id = 10, Name = "Rainbow", CharacterId = 0, UnlockCost = 1000, Color = Color.white, IsRainbow = true },
                    new SkinData { Id = 11, Name = "Galaxy", CharacterId = 0, UnlockCost = 1500, Color = new Color(0.3f, 0f, 0.5f), HasParticles = true }
                };
            }
        }

        private void LoadSelections()
        {
            int charId = SaveSystem.SaveManager.Instance?.GetSelectedCharacter() ?? 0;
            int skinId = SaveSystem.SaveManager.Instance?.GetSelectedSkin() ?? 0;

            selectedCharacter = GetCharacter(charId);
            selectedSkin = GetSkin(skinId);
        }

        public List<CharacterData> GetAllCharacters()
        {
            return allCharacters;
        }

        public List<SkinData> GetAllSkins(int characterId = -1)
        {
            if (characterId < 0) return allSkins;
            return allSkins.FindAll(s => s.CharacterId == characterId);
        }

        public CharacterData GetCharacter(int id)
        {
            foreach (var c in allCharacters)
            {
                if (c.Id == id) return c;
            }
            return allCharacters.Count > 0 ? allCharacters[0] : null;
        }

        public SkinData GetSkin(int id)
        {
            foreach (var s in allSkins)
            {
                if (s.Id == id) return s;
            }
            return allSkins.Count > 0 ? allSkins[0] : null;
        }

        public void SelectCharacter(int id)
        {
            var character = GetCharacter(id);
            if (character == null) return;

            if (!SaveSystem.SaveManager.Instance.IsCharacterUnlocked(id))
            {
                Debug.LogWarning($"Character {id} not unlocked");
                return;
            }

            selectedCharacter = character;
            SaveSystem.SaveManager.Instance.SetSelectedCharacter(id);
            OnCharacterSelected?.Invoke(character);
        }

        public void SelectSkin(int id)
        {
            var skin = GetSkin(id);
            if (skin == null) return;

            if (!SaveSystem.SaveManager.Instance.IsSkinUnlocked(id))
            {
                Debug.LogWarning($"Skin {id} not unlocked");
                return;
            }

            selectedSkin = skin;
            SaveSystem.SaveManager.Instance.SetSelectedSkin(id);
            OnSkinSelected?.Invoke(skin);
        }

        public bool UnlockCharacter(int id)
        {
            var character = GetCharacter(id);
            if (character == null) return false;

            if (SaveSystem.SaveManager.Instance.IsCharacterUnlocked(id)) return true;

            if (SaveSystem.SaveManager.Instance.SpendCoins(character.UnlockCost))
            {
                SaveSystem.SaveManager.Instance.UnlockCharacter(id);
                Debug.Log($"Unlocked character: {character.Name}");
                return true;
            }

            Debug.Log("Not enough coins");
            return false;
        }

        public bool UnlockSkin(int id)
        {
            var skin = GetSkin(id);
            if (skin == null) return false;

            if (SaveSystem.SaveManager.Instance.IsSkinUnlocked(id)) return true;

            if (SaveSystem.SaveManager.Instance.SpendCoins(skin.UnlockCost))
            {
                SaveSystem.SaveManager.Instance.UnlockSkin(id);
                Debug.Log($"Unlocked skin: {skin.Name}");
                return true;
            }

            Debug.Log("Not enough coins");
            return false;
        }

        public bool IsCharacterUnlocked(int id)
        {
            return SaveSystem.SaveManager.Instance.IsCharacterUnlocked(id);
        }

        public bool IsSkinUnlocked(int id)
        {
            return SaveSystem.SaveManager.Instance.IsSkinUnlocked(id);
        }

        public CharacterData GetSelectedCharacter() => selectedCharacter;
        public SkinData GetSelectedSkin() => selectedSkin;

        public void ApplyCharacterStats(PlayerStats stats)
        {
            if (selectedCharacter == null) return;

            stats.SetMaxHealth(selectedCharacter.BaseHealth);
        }

        public void ApplySkinVisuals(GameObject playerObj)
        {
            if (selectedSkin == null) return;

            SpriteRenderer sr = playerObj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = selectedSkin.Color;
            }

            if (selectedSkin.IsRainbow)
            {
                RainbowEffect re = playerObj.GetComponent<RainbowEffect>();
                if (re == null) re = playerObj.AddComponent<RainbowEffect>();
                re.enabled = true;
            }

            if (selectedSkin.HasParticles)
            {
                ParticleSystem ps = playerObj.GetComponentInChildren<ParticleSystem>();
                if (ps != null)
                {
                    var main = ps.main;
                    main.startColor = selectedSkin.Color;
                }
            }
        }
    }

    [Serializable]
    public class CharacterData
    {
        public int Id;
        public string Name;
        public string Description;
        public int UnlockCost;
        public float BaseSpeed;
        public float BaseJump;
        public float BaseHealth;
        public Sprite Portrait;
    }

    [Serializable]
    public class SkinData
    {
        public int Id;
        public string Name;
        public int CharacterId;
        public int UnlockCost;
        public Color Color;
        public bool IsRainbow;
        public bool HasParticles;
        public Sprite Preview;
    }

    public class RainbowEffect : MonoBehaviour
    {
        [SerializeField] private float speed = 2f;

        private SpriteRenderer sr;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (sr == null) return;

            float h = Mathf.PingPong(Time.time * speed, 1f);
            sr.color = Color.HSVToRGB(h, 0.8f, 1f);
        }
    }
}
