using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sahara
{
    /// Who has done what: shown while TAB is held. The numbers belong to the world and are saved with it.
    public class Scoreboard : MonoBehaviour
    {
        const int Most = 8;             // lines on the board
        const float W = 1500, Line = 78, Top = 190, Foot = 86;
        static readonly Color Gold = new(1f, 0.80f, 0.20f), Dark = new(0.10f, 0.07f, 0.19f, 0.98f), Soft = new(0.17f, 0.13f, 0.28f), Mine = new(0.25f, 0.20f, 0.44f), Grey = new(0.60f, 0.57f, 0.70f);

        class Row { public RectTransform Box; public Image Face, Stripe; public Text Place, Name, State; public readonly Cell[] Cells = new Cell[3]; }
        class Cell { public RectTransform Box; public Image Face; public Text Value, Badge; }

        SaharaGame game;
        Canvas canvas;
        RectTransform panel, foot;
        Image rim;
        Text team;
        readonly Text[] heads = new Text[3];
        readonly Row[] rows = new Row[Most];
        float next;

        /// The automated test has no fingers.
        public bool TestShow;
        public bool Open => canvas.enabled;

        public void Build(SaharaGame g, Hud hud)
        {
            game = g;
            var own = new GameObject("Board"); own.transform.SetParent(transform, false);
            canvas = Hud.Screen(own, 6); canvas.enabled = false;
            var edge = hud.Box((RectTransform)canvas.transform, Vector2.zero, new(W, 900), Gold); rim = edge.GetComponent<Image>();
            edge.anchorMin = edge.anchorMax = edge.pivot = Vector2.one * 0.5f; panel = edge;
            var inner = hud.Box(edge, new(5, 5), new(W - 10, 890), Dark); inner.anchorMin = Vector2.zero; inner.anchorMax = Vector2.one; inner.offsetMin = new(5, 5); inner.offsetMax = new(-5, -5);
            Text Up(string s, int size, Color c, TextAnchor a, float x, float y, float w, float h) { var t = UpgradeMenu.Title(edge, s, size, c, a, Vector2.zero, new(w, h)); Hang(t.rectTransform, x, y); return t; }
            Up("WHO DID ALL THE WORK?", 52, Palette.Cream, TextAnchor.MiddleCenter, 0, 22, W, 74);
            string[] names = { "SAND DUG", "MONEY EARNED", "ROULETTE" };
            for (int i = 0; i < 3; i++) heads[i] = Up(names[i], 25, Gold, TextAnchor.MiddleCenter, 0, 128, 300, 40);
            for (int i = 0; i < Most; i++)
            {
                var r = rows[i] = new Row();
                r.Box = hud.Box(edge, Vector2.zero, new(W - 56, Line - 10), Soft); Hang(r.Box, 28, Top + i * Line); r.Face = r.Box.GetComponent<Image>();
                var s = hud.Box(r.Box, new(10, 10), new(14, Line - 30), Color.white); r.Stripe = s.GetComponent<Image>();
                r.Place = UpgradeMenu.Title(r.Box, "", 32, Gold, TextAnchor.MiddleCenter, new(32, 8), new(56, 52));
                r.Name = UpgradeMenu.Title(r.Box, "", 32, Palette.Cream, TextAnchor.MiddleLeft, new(96, 8), new(330, 52));
                r.State = Hud.Text(r.Box, "", 18, Grey, TextAnchor.LowerLeft, new(98, 4), new(300, 24));
                for (int c = 0; c < 3; c++)
                {
                    var k = r.Cells[c] = new Cell { Box = hud.Box(r.Box, Vector2.zero, new(310, Line - 20), Gold) };
                    k.Face = k.Box.GetComponent<Image>();
                    k.Value = UpgradeMenu.Title(k.Box, "", 29, Palette.Cream, TextAnchor.MiddleCenter, new(8, 2), new(294, 52));
                    k.Badge = Hud.Text(k.Box, "", 15, Palette.Navy, TextAnchor.MiddleCenter, new(8, 1), new(294, 20));
                }
            }
            team = Hud.Text(edge, "", 24, Palette.Cream, TextAnchor.MiddleCenter, new(30, 22), new(W - 60, 40));
        }

        /// Places something by its distance from the top left corner.
        static void Hang(RectTransform r, float x, float y) { r.anchorMin = r.anchorMax = r.pivot = new(0, 1); r.anchoredPosition = new(x, -y); }

        void LateUpdate()
        {
            bool show = game.Playing && !game.Main.Open && !game.Menu.Open && !game.Finale.Running && !game.Bird.Running
                && (TestShow || (!game.Player.TestMode && Keys.Held(Act.Score)));
            if (show && !canvas.enabled) next = 0;
            canvas.enabled = show;
            if (!show || Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.25f;
            Fill();
        }

        void Fill()
        {
            var all = new List<Net.Score>(game.Net.Scores());
            // Whoever is here comes first, then the busiest
            all.Sort((a, b) => a.Id >= 0 != b.Id >= 0 ? (b.Id >= 0).CompareTo(a.Id >= 0) : b.Tally.Dug.CompareTo(a.Tally.Dug));
            if (all.Count > Most) all.RemoveRange(Most, all.Count - Most);
            int n = all.Count;
            bool wheel = all.Exists(s => s.Tally.Staked > 0);       // nobody should learn here that there is something to find
            double dug = 1; long earned = 1, lost = -1;
            foreach (var s in all) { dug = Math.Max(dug, s.Tally.Dug); earned = Math.Max(earned, s.Tally.Earned); lost = Math.Min(lost, s.Tally.Luck); }
            bool race = n > 1;

            panel.sizeDelta = new(W, Top + n * Line + Foot);
            float from = wheel ? 436 : 560, step = wheel ? 334 : 440;
            for (int c = 0; c < 3; c++) { heads[c].enabled = c < 2 || wheel; heads[c].rectTransform.anchoredPosition = new(28 + from + c * step + 5, -128); }
            for (int i = 0; i < Most; i++)
            {
                var r = rows[i]; r.Box.gameObject.SetActive(i < n);
                if (i >= n) continue;
                var s = all[i]; bool here = s.Id >= 0, me = s.Id == game.Net.Me;
                Friend mate = null; foreach (var f in game.Net.Friends) if (f.Id == s.Id) mate = f;
                r.Face.color = me ? Mine : Soft;
                r.Stripe.color = me ? game.Player.Body.Info.Skin : mate ? Mascots.All[mate.Mascot].Skin : Grey;
                r.Place.text = $"{i + 1}."; r.Place.enabled = race;
                r.Name.text = s.Name; r.Name.color = here ? Palette.Cream : Grey;
                r.State.text = here ? "" : "not here right now";
                r.Name.rectTransform.anchoredPosition = new(96, here ? 8 : 15);
                Show(r.Cells[0], from, $"{Litres(s.Tally.Dug)}", race && s.Tally.Dug >= dug, "SAND CHAMPION", Gold, here ? Palette.Cream : Grey);
                Show(r.Cells[1], from + step, Upgrades.Short(s.Tally.Earned), race && s.Tally.Earned >= earned, "TOP EARNER", Gold, here ? Palette.Cream : Grey);
                long luck = s.Tally.Luck; r.Cells[2].Box.gameObject.SetActive(wheel);
                Show(r.Cells[2], from + 2 * step, s.Tally.Staked == 0 ? "-" : luck < 0 ? "-" + Upgrades.Short(-luck) : "+" + Upgrades.Short(luck), race && luck < 0 && luck <= lost, "BIGGEST LOSER", Palette.Red, luck < 0 ? new(1, 0.45f, 0.42f) : luck > 0 ? Palette.Mint : Grey);
            }
            team.text = $"Everybody together:  {Litres(game.Sand.RemovedLitres)} of sand, {game.CleanPercent:0.##} % of the desert";
        }

        static void Show(Cell c, float x, string value, bool best, string badge, Color shine, Color plain)
        {
            c.Box.anchoredPosition = new(x, 5);
            c.Face.color = best ? shine : Color.clear;
            bool dark = shine == Gold;
            c.Value.text = value; c.Value.color = best ? dark ? Palette.Navy : Palette.Cream : plain;
            c.Value.rectTransform.anchoredPosition = new(8, best ? 17 : 2); c.Value.rectTransform.sizeDelta = new(294, best ? 38 : 52);
            c.Badge.enabled = best; c.Badge.text = badge; c.Badge.color = dark ? Palette.Navy : Palette.Cream;
        }

        static string Litres(double l) => l >= 1e9 ? $"{l / 1e9:0.00} billion L" : l >= 1e8 ? $"{l / 1e6:0.0} million L" : $"{l:N0} L";
    }
}
