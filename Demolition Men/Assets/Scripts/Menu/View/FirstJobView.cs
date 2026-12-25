using System;
using Demolition;
using Demolition.Levels;
using Demolition.Meta;
using Demolition.Run;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>A new profile's first PLAY, under the title: the Tutorial or straight to level 1.
/// Esc / B goes back to the lobby.</summary>
public class FirstJobView : MonoBehaviour
{
    private Action _back;

    public static void Open(Action back)
    {
        UiFactory.EnsureEventSystem();
        new GameObject("FirstJob").AddComponent<FirstJobView>()._back = back;
    }

    private void Awake()
    {
        Canvas canvas = UiFactory.Canvas(transform, "FirstJobCanvas", 30);
        var root = (RectTransform)canvas.transform;
        var centre = new Vector2(0.5f, 0.5f);

        UiFactory.TitledPanel(root, new Vector2(0f, -100f), new Vector2(1200f, 560f), "FIRST DAY ON SITE?", 64f, 1100f);
        UiFactory.Text(root, "Question", centre, new Vector2(0f, 10f), 36f, TextAlignmentOptions.Center, new Vector2(1100f, 110f))
            .text = $"THE TUTORIAL SHOWS YOU THE ROPES AND PAYS ${Economy.StartingCash:N0}.\nYOU CAN ALSO DO IT LATER: PICK TRAINING.";

        var size = new Vector2(480f, 150f);
        Button tutorial = UiFactory.Button(root, "TUTORIAL", centre, new Vector2(-270f, -140f), size, () =>
        {
            LevelSelection.Clear();
            RunController.LoadScene(GameConfig.Instance.tutorialScene);
        });
        UiFactory.Label(tutorial, "TUTORIAL", 56f);
        UiFactory.Label(UiFactory.Button(root, "LEVEL 1", centre, new Vector2(270f, -140f), size, () => LevelSelection.PlayCampaign(0)), "LEVEL 1", 56f);
        UiFactory.Button(root, "BACK", centre, new Vector2(0f, -290f), new Vector2(280f, 90f), Close);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(tutorial.gameObject);
    }

    private void Update()
    {
        bool back = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        foreach (Gamepad pad in Gamepad.all)
            back |= pad.buttonEast.wasPressedThisFrame;
        if (back)
            Close();
    }

    private void Close()
    {
        Destroy(gameObject);
        _back?.Invoke();
    }
}
