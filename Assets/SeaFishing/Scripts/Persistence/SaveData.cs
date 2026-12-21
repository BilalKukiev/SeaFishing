using System;

namespace SeaFishing
{
    [Serializable]
    internal sealed class SaveData
    {
        public NetData net;
        public QuestState[] quests;
        public int version;
        public long savedUtc;
        public int balance;
        public int line;
        public int capacity;
        public int control;
        public SavedCatch[] catches, collection;
    }

    [Serializable]
    internal sealed class NetData
    {
        public int cabin, capacity, depth, selected;
        public float elapsed;
        public string[] fish;
    }

    [Serializable]
    internal sealed class SavedCatch
    {
        public string id;
        public int count;
    }
}
