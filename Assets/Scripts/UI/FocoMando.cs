using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FocoMando : MonoBehaviour
{
    [Header("Paneles a vigilar")]
    public GameObject[] paneles;

    [Header("Pausa (solo en gameplay)")]
    public GameplayUI gameplayUI;
    public InputActionReference pausaAction;

    GameObject panelAnterior;

    void OnEnable()
    {
        if (pausaAction != null)
        {
            pausaAction.action.Enable();
            pausaAction.action.performed += AlPausar;
        }
    }

    void OnDisable()
    {
        if (pausaAction != null)
            pausaAction.action.performed -= AlPausar;
    }

    void AlPausar(InputAction.CallbackContext ctx)
    {
        if (gameplayUI == null) return;
        if (gameplayUI.pausePanel.activeSelf) gameplayUI.Gameplay();
        else if (gameplayUI.gameplayPanel.activeSelf) gameplayUI.Pausa();
    }

    void Update()
    {
        var es = EventSystem.current;
        if (es == null) return;

        GameObject activo = null;
        foreach (var p in paneles)
            if (p != null && p.activeInHierarchy) { activo = p; break; }

        bool cambio = activo != panelAnterior;
        bool perdido = es.currentSelectedGameObject == null
                       || !es.currentSelectedGameObject.activeInHierarchy;

        if (activo != null && (cambio || perdido))
            Seleccionar(activo, es);

        panelAnterior = activo;
    }

    void Seleccionar(GameObject panel, EventSystem es)
    {
        var sel = panel.GetComponentInChildren<Selectable>(false);
        while (sel != null && !sel.IsInteractable())
            sel = null;
        if (sel == null)
        {
            foreach (var s in panel.GetComponentsInChildren<Selectable>(false))
                if (s.IsInteractable()) { sel = s; break; }
        }
        if (sel != null)
        {
            es.SetSelectedGameObject(null);
            es.SetSelectedGameObject(sel.gameObject);
        }
    }
}