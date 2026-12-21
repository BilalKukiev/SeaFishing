using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SeaFishing
{
    [Serializable]
    internal sealed class QuestView
    {
        [Serializable]
        private sealed class Row
        {
            public GameObject root;
            public Text objective, progress, label;
            public Button claim;
            [NonSerialized] public QuestRule quest;
        }

        [SerializeField] private Text tab, heading, pageLabel;
        [SerializeField] private Button cabinButton, sideButton, previous, next;
        [SerializeField] private Row[] rows;
        private readonly List<QuestRule> visible = new List<QuestRule>();
        private QuestBook book;
        private FishSpecies[] species;
        private bool side;
        private int page;
        private int knownCabin;

        internal void Bind(QuestBook quests, FishSpecies[] catalog, Action<QuestRule> claim)
        {
            book = quests;
            species = catalog;
            cabinButton.onClick.AddListener(() => Show(false, book.Cabin - 1));
            sideButton.onClick.AddListener(() => Show(true, 0));
            previous.onClick.AddListener(() => Show(side, page - 1));
            next.onClick.AddListener(() => Show(side, page + 1));
            foreach (var row in rows)
                row.claim.onClick.AddListener(() =>
                {
                    if (row.quest != null && book.Ready(row.quest))
                        claim(row.quest);
                });
            Refresh();
        }

        private void Show(bool isSide, int index)
        {
            side = isSide;
            page = index;
            Refresh();
        }

        private string Title(QuestRule q)
        {
            switch (q.kind)
            {
                case "rod": return "Рыб на удочку за все забросы";
                case "cast": return "Рекорд за один заброс";
                case "sale": return "Выручка от продажи улова";
                default: return Array.Find(species, fish => fish.id == q.speciesId).displayName + "   поймай " + q.target + " шт.";
            }
        }

        internal void Refresh()
        {
            if (knownCabin != book.Cabin && !side)
                page = book.Cabin - 1;
            knownCabin = book.Cabin;
            visible.Clear();
            int ready = 0;
            foreach (var q in book.Rules)
            {
                if (book.Ready(q))
                    ready++;
                if (q.cabin == (side ? 0 : page + 1))
                    visible.Add(q);
            }

            int pages = side ? (visible.Count + rows.Length - 1) / rows.Length : book.Cabin;
            tab.text = ready == 0 ? "Квесты" : $"Квесты ({ready})";
            heading.text = side ? "Побочные задания (удочка и сеть)" : $"Задания хижины, уровень {page + 1}";
            cabinButton.interactable = side;
            sideButton.interactable = !side;
            previous.interactable = page > 0;
            next.interactable = page + 1 < pages;
            pageLabel.text = side ? $"Страница {page + 1} из {pages}" :
                $"Уровень хижины  {page + 1} / {pages}";
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                int index = (side ? page * rows.Length : 0) + i;
                row.quest = index < visible.Count ? visible[index] : null;
                row.root.SetActive(row.quest != null);
                if (row.quest == null)
                    continue;
                var q = row.quest;
                var state = book.State(q);
                row.objective.text = Title(q);
                CoinBalance.Set(row.progress, $"{state.progress} / {q.target}", q.kind == "sale");
                row.claim.interactable = book.Ready(q);
                CoinBalance.Set(row.label, state.claimed ? "Получено" :
                    book.Ready(q) ? $"Забрать +{q.reward}" : q.reward.ToString(), !state.claimed);
            }
        }
    }
}
