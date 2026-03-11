using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _choisePanel;
    [SerializeField] private GameObject _mainGoalPanel;
    [SerializeField] private GameObject _keyAssignmentPanel;
    [SerializeField] private GameObject _enemiesPanel;
    [SerializeField] private GameObject _eliteEnemiesPanel;
    [SerializeField] private GameObject _chestsPanel;

    private void Start()
    {
        SoundManager.Instance.PlayMusic("MainMenu", transform.position);
    }

    public void OnChoisePanel()
    {
        _choisePanel.gameObject.SetActive(!_choisePanel.gameObject.activeSelf);
    }
    public void OnMainGoalPanel()
    {
        _mainGoalPanel.gameObject.SetActive(!_mainGoalPanel.gameObject.activeSelf);
    }
    public void OnKeyAssignment()
    {
        _keyAssignmentPanel.gameObject.SetActive(!_keyAssignmentPanel.gameObject.activeSelf);
    }
    public void OnEnemiesPanel()
    {
        _enemiesPanel.gameObject.SetActive(!_enemiesPanel.gameObject.activeSelf);
    }
    public void OnEliteEnemiesPanel()
    {
        _eliteEnemiesPanel.gameObject.SetActive(!_eliteEnemiesPanel.gameObject.activeSelf);
    }
    public void OnChestsPanel()
    {
        _chestsPanel.gameObject.SetActive(!_chestsPanel.gameObject.activeSelf);
    }

    public void OnNewGameButton() => SceneManager.LoadScene("SampleScene");
}
