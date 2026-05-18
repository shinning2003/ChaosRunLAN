using System;
using System.Text;
using UnityEngine;

namespace ChaosRun.Network
{
    public class MessageSerializer
    {
        private static StringBuilder sb = new StringBuilder();

        public static string Serialize(NetworkMessage msg)
        {
            sb.Clear();
            sb.Append(msg.MessageType);
            sb.Append("|");
            sb.Append(msg.SenderId);
            sb.Append("|");
            sb.Append(msg.TargetId);
            sb.Append("|");
            sb.Append(msg.Timestamp);
            sb.Append("|");
            sb.Append(msg.Data);
            return sb.ToString();
        }

        public static NetworkMessage Deserialize(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 5) return default;

            return new NetworkMessage
            {
                MessageType = int.TryParse(parts[0], out int mt) ? mt : 0,
                SenderId = int.TryParse(parts[1], out int sid) ? sid : -1,
                TargetId = int.TryParse(parts[2], out int tid) ? tid : -1,
                Timestamp = float.TryParse(parts[3], out float ts) ? ts : 0f,
                Data = parts[4]
            };
        }

        public static byte[] SerializeBytes(NetworkMessage msg)
        {
            string serialized = Serialize(msg);
            return Encoding.UTF8.GetBytes(serialized);
        }

        public static NetworkMessage DeserializeBytes(byte[] data)
        {
            string serialized = Encoding.UTF8.GetString(data);
            return Deserialize(serialized);
        }

        public static string SerializePlayerState(int playerId, Vector2 position, Vector2 velocity, float health, int score, int abilityIndex)
        {
            return $"PS|{playerId}|{position.x:F2}|{position.y:F2}|{velocity.x:F2}|{velocity.y:F2}|{health:F1}|{score}|{abilityIndex}";
        }

        public static PlayerStateData DeserializePlayerState(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 9) return default;

            return new PlayerStateData
            {
                PlayerId = int.Parse(parts[1]),
                Position = new Vector2(float.Parse(parts[2]), float.Parse(parts[3])),
                Velocity = new Vector2(float.Parse(parts[4]), float.Parse(parts[5])),
                Health = float.Parse(parts[6]),
                Score = int.Parse(parts[7]),
                AbilityIndex = int.Parse(parts[8])
            };
        }

        public static string SerializeInput(float horizontal, bool jump, bool slide, bool dash, int abilityIndex)
        {
            return $"IN|{horizontal:F2}|{(jump ? 1 : 0)}|{(slide ? 1 : 0)}|{(dash ? 1 : 0)}|{abilityIndex}";
        }

        public static InputData DeserializeInput(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 6) return default;

            return new InputData
            {
                Horizontal = float.Parse(parts[1]),
                Jump = parts[2] == "1",
                Slide = parts[3] == "1",
                Dash = parts[4] == "1",
                AbilityIndex = int.Parse(parts[5])
            };
        }

        public static string SerializeAbilityUse(int playerId, int abilityType, float targetX, float targetY)
        {
            return $"AB|{playerId}|{abilityType}|{targetX:F2}|{targetY:F2}";
        }

        public static AbilityUseData DeserializeAbilityUse(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 5) return default;

            return new AbilityUseData
            {
                PlayerId = int.Parse(parts[1]),
                AbilityType = int.Parse(parts[2]),
                TargetPosition = new Vector2(float.Parse(parts[3]), float.Parse(parts[4]))
            };
        }

        public static string SerializeMatchInfo(string mapName, int duration, int playerCount)
        {
            return $"MI|{mapName}|{duration}|{playerCount}";
        }

        public static MatchInfoData DeserializeMatchInfo(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 4) return default;

            return new MatchInfoData
            {
                MapName = parts[1],
                Duration = int.Parse(parts[2]),
                PlayerCount = int.Parse(parts[3])
            };
        }

        public static string SerializeScoreUpdate(int playerId, int score, int kills, int coins)
        {
            return $"SC|{playerId}|{score}|{kills}|{coins}";
        }

        public static ScoreUpdateData DeserializeScoreUpdate(string data)
        {
            string[] parts = data.Split('|');
            if (parts.Length < 5) return default;

            return new ScoreUpdateData
            {
                PlayerId = int.Parse(parts[1]),
                Score = int.Parse(parts[2]),
                Kills = int.Parse(parts[3]),
                Coins = int.Parse(parts[4])
            };
        }
    }

    public struct PlayerStateData
    {
        public int PlayerId;
        public Vector2 Position;
        public Vector2 Velocity;
        public float Health;
        public int Score;
        public int AbilityIndex;
    }

    public struct InputData
    {
        public float Horizontal;
        public bool Jump;
        public bool Slide;
        public bool Dash;
        public int AbilityIndex;
    }

    public struct AbilityUseData
    {
        public int PlayerId;
        public int AbilityType;
        public Vector2 TargetPosition;
    }

    public struct MatchInfoData
    {
        public string MapName;
        public int Duration;
        public int PlayerCount;
    }

    public struct ScoreUpdateData
    {
        public int PlayerId;
        public int Score;
        public int Kills;
        public int Coins;
    }
}
