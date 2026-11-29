using System;
using Rihla;
using UnityEngine;
using UnityEngine.UIElements;

namespace AlQuds
{
    /// <summary>Small pieces of interface in the core's style (Amiri, gold on dark, right to left in Arabic).</summary>
    public static class UiKit
    {
        public static readonly Color Gold = new Color(0.91f, 0.78f, 0.42f), Ink = new Color(0.96f, 0.93f, 0.87f),
            Soft = new Color(0.85f, 0.82f, 0.75f), Panel = new Color(0.09f, 0.07f, 0.05f, 0.86f), Dark = new Color(0.17f, 0.13f, 0.09f);

        public static Label Centered(Label l) { l.AddToClassList("center"); l.style.unityTextAlign = TextAnchor.MiddleCenter; return l; }

        public static void Pad(VisualElement e, float v, float h) { e.style.paddingTop = e.style.paddingBottom = v; e.style.paddingLeft = e.style.paddingRight = h; }
        public static void Round(VisualElement e, float r) { e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r; }
        public static void Border(VisualElement e, float w, Color c)
        {
            e.style.borderTopWidth = e.style.borderBottomWidth = e.style.borderLeftWidth = e.style.borderRightWidth = w;
            e.style.borderTopColor = e.style.borderBottomColor = e.style.borderLeftColor = e.style.borderRightColor = c;
        }

        /// <summary>A full-screen layer that lets clicks through to the scene.</summary>
        public static VisualElement Layer()
        {
            var l = new VisualElement { pickingMode = PickingMode.Ignore };
            l.style.position = Position.Absolute; l.style.left = l.style.right = l.style.top = l.style.bottom = 0;
            return l;
        }

        /// <summary>A card on dark glass with a gold edge.</summary>
        public static VisualElement Card(float width)
        {
            var c = new VisualElement(); c.style.width = width; c.style.backgroundColor = Panel;
            Pad(c, 16, 22); Round(c, 14); Border(c, 2, Gold); c.style.alignItems = Align.Stretch;
            return c;
        }

        /// <summary>A button: gold (main) or dark with a gold edge, with an optional smaller line under the label.</summary>
        public static Button Button(RihlaUI ui, string label, Action click, bool main = false, string sub = null, float size = 20)
        {
            var b = new Button(click); b.text = "";
            b.style.backgroundColor = main ? Gold : new Color(0.16f, 0.12f, 0.08f, 0.95f);
            Pad(b, 8, 16); Round(b, 10); Border(b, 2, main ? new Color(1f, 0.95f, 0.8f) : Gold);
            b.style.marginTop = b.style.marginBottom = 5; b.style.marginLeft = b.style.marginRight = 0;
            b.style.alignItems = Align.Center;
            var l = Centered(ui.Text(label, size, true, main ? Dark : Ink)); l.name = "label";
            b.Add(l);
            if (!string.IsNullOrEmpty(sub)) { var s = Centered(ui.Text(sub, 15, false, main ? Dark : Soft)); s.name = "sub"; b.Add(s); }
            return b;
        }

        public static void SetSelected(Button b, bool on)
        {
            Border(b, on ? 4 : 2, on ? new Color(1f, 0.9f, 0.55f) : Gold);
            b.style.backgroundColor = on ? new Color(0.36f, 0.27f, 0.1f, 0.98f) : new Color(0.16f, 0.12f, 0.08f, 0.95f);
        }
    }
}
