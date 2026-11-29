using System;
using Newtonsoft.Json.Linq;
using Rihla;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AlQuds
{
    /// <summary>
    /// The tatreez satchel Nana sews (M1d): it becomes the player's bag, opened with S or the Satchel button (bottom
    /// corner). It holds what the player carries for Layla: so far her letter, the olive-wood key and the olive leaf.
    /// Each item opens again on a click. Gifts for her school come in Chapter 1.
    /// </summary>
    public class Satchel : MonoBehaviour
    {
        public Texture2D tatreez;
        public static Satchel Instance { get; private set; }
        public bool Ready { get; private set; }
        public event Action Closed;
        public Action showLetter, showKey, showLeaf;

        RihlaUI ui; Button button; VisualElement layer; bool open;

        void Awake() => Instance = this;

        void Start()
        {
            ui = RihlaUI.Instance; if (!ui) return;
            layer = UiKit.Layer();
            button = new Button(Open);
            button.style.position = Position.Absolute; button.style.bottom = 20;
            button.style.width = 96; button.style.height = 96; UiKit.Round(button, 48); UiKit.Border(button, 3, UiKit.Gold);
            button.style.backgroundColor = new Color(0.45f, 0.1f, 0.1f);
            if (tatreez) { button.style.backgroundImage = tatreez; button.style.unityBackgroundImageTintColor = new Color(1f, 0.92f, 0.85f); }
            var label = UiKit.Centered(ui.Text("", 18, true, UiKit.Ink)); label.name = "label";
            label.style.backgroundColor = new Color(0.1f, 0.06f, 0.04f, 0.8f); UiKit.Round(label, 6); UiKit.Pad(label, 0, 6);
            label.style.position = Position.Absolute; label.style.bottom = -8; label.style.left = 0; label.style.right = 0;
            button.Add(label);
            button.style.display = DisplayStyle.None;
            layer.Add(button);
            ui.AddLayer(layer);
            Lang.Changed += Relabel; Relabel();
        }

        void OnDestroy() { Lang.Changed -= Relabel; if (Instance == this) Instance = null; }

        void Relabel()
        {
            if (button == null) return;
            button.Q<Label>("label").text = Lang.T("satchel.button");
            button.style.right = Lang.Arabic ? StyleKeyword.Auto : 24; button.style.left = Lang.Arabic ? 24 : StyleKeyword.Auto;
        }

        /// <summary>Nana has finished it: the button appears.</summary>
        public void Give() { Ready = true; if (button != null) button.style.display = DisplayStyle.Flex; Debug.Log("[AlQuds] satchel ready"); }

        void Update()
        {
            var kb = Keyboard.current;
            if (Ready && kb != null && kb.sKey.wasPressedThisFrame && ui && !ui.ModalOpen) Open();
        }

        public void Open()
        {
            if (!Ready || ui == null) return;
            open = true;
            Debug.Log("[AlQuds] satchel opened");
            ui.OpenModal(() =>
            {
                ui.H1(GameContent.H("satchel.title"));
                ui.P(GameContent.H("satchel.intro"));
                ui.Choice(GameContent.H("letterPage.title"), () => { ui.CloseModal(); showLetter?.Invoke(); });
                ui.Choice(GameContent.H("objects.key.name"), () => { ui.CloseModal(); showKey?.Invoke(); });
                ui.Choice(GameContent.H("objects.leaf.name"), () => { ui.CloseModal(); showLeaf?.Invoke(); });
                ui.P(GameContent.H("satchel.empty"), true);
                GameContent.Shot("m1d-satchel");
            }, "close", () => { if (open) { open = false; Closed?.Invoke(); } });
        }
    }
}
