using System;

namespace SeaFishing
{
    [Serializable]
    internal sealed class SaveData
    {
        public int version;
        public long savedUtc;
        public int balance;
        public int line;
        public int capacity;
        public int control;
        public SavedCatch[] catches;
    }

    [Serializable]
    internal sealed class SavedCatch
    {
        public string id;
        public int count;
    }
}
