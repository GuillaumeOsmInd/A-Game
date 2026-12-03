using System;
using UnityEngine;
using UnityEngine.UIElements;

public class StartMenu : MonoBehaviour
{
    [SerializeField] PanelRenderer panelRenderer;

    private void Awake()
    {
        if (panelRenderer == null)
            panelRenderer = GetComponent<PanelRenderer>();

        // Après un "Rejouer", la scène est rechargée mais le jeu n'est plus en pause :
        // on saute alors le menu de démarrage.
        if (GameManager.Instance != null && !GameManager.Instance.IsPaused)
            panelRenderer.enabled = false;
    }

    void OnEnable()
    {
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnDisable()
    {
        panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement rootElement)
    {
        Button startButton = rootElement.Q<Button>("StartButton");
        
        if (startButton != null)
        {
            startButton.clicked -= OnStartButtonClicked;
            startButton.clicked += OnStartButtonClicked;
        }
    }

    private void OnStartButtonClicked()
    {
        GameManager.Instance.StartGame();
        panelRenderer.enabled = false;
    }
}