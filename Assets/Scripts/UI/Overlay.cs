using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Overlay : MonoBehaviour
{
    private struct AlertStyle
    {
        public string text;
        public Color color;
        public bool bold;
    }

    [SerializeField] PanelRenderer panelRenderer;

    AlertStyle suspicion = new() { text = "Suspicion", color = Color.yellow, bold = false };
    AlertStyle alert = new() { text = "Alerte", color = Color.orange, bold = true };
    AlertStyle shoot = new() { text = "Repéré !", color = Color.red, bold = true };

    private Label _warningLabel;

    private void Awake()
    {
        if (panelRenderer == null)
            panelRenderer = GetComponent<PanelRenderer>();
    }

    void OnEnable()
    {
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
        Guard.AnyGuardStateChanged += OnAnyGuardStateChanged;
        Refresh();
    }

    void OnDisable()
    {
        Guard.AnyGuardStateChanged -= OnAnyGuardStateChanged;

        if (panelRenderer != null)
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement rootElement)
    {
        _warningLabel = rootElement.Q<Label>("WarningState");
        Refresh();
    }

    private void OnAnyGuardStateChanged(Guard guard) => Refresh();

    private void Refresh()
    {
        if (_warningLabel == null)
            return;

        /**
         * AI Generated
         */
        AlertStyle? found = Guard.MostAlertedState
            switch
            {
                SuspicionState => suspicion,
                AlertState => alert,
                ShootState => shoot,
                _ => null,
            };

        if (found is not { } style)
        {
            _warningLabel.style.display = DisplayStyle.None;
            return;
        }

        _warningLabel.text = style.text;
        _warningLabel.style.color = style.color;
        _warningLabel.style.unityFontStyleAndWeight = style.bold ? FontStyle.Bold : FontStyle.Normal;
        _warningLabel.style.display = DisplayStyle.Flex;
        /**
         * -------------------------------------
         */
    }
}