using UnityEngine;
using UnityEngine.UIElements;

public class EndUI : MonoBehaviour
{
    [SerializeField] PanelRenderer panelRenderer;

    private Label _endLabel;
    private string _message;

    private void Awake()
    {
        if (panelRenderer == null)
            panelRenderer = GetComponent<PanelRenderer>();

        panelRenderer.enabled = false;
    }

    void OnEnable()
    {
        panelRenderer.RegisterUIReloadCallback(OnUIReload);

        if (GameManager.Instance != null)
            GameManager.Instance.GameEnded += OnGameEnded;
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.GameEnded -= OnGameEnded;

        if (panelRenderer != null)
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement rootElement)
    {
        _endLabel = rootElement.Q<Label>("EndText");
        if (_endLabel != null && _message != null)
            _endLabel.text = _message;

        Button restartButton = rootElement.Q<Button>("RestartButton");
        if (restartButton != null)
        {
            restartButton.clicked -= OnRestartButtonClicked;
            restartButton.clicked += OnRestartButtonClicked;
        }
    }

    private void OnRestartButtonClicked()
    {
        GameManager.Instance.Restart();
    }

    private void OnGameEnded(bool win)
    {
        _message = "Game Over\n" + (win ? "Gagné !" : "Perdu...");
        if (_endLabel != null && _message != null)
            _endLabel.text = _message;
        panelRenderer.enabled = true;
    }

}
