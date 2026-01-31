using System.Collections;
using UnityEngine;

public class GameBootstrapper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScreenFader screenFader;
    [SerializeField] private RoomManager startingRoom;

    [Header("Timing")]
    [SerializeField] private float fadeInSeconds = 1.5f;
    [SerializeField] private int settleFrames = 2;

    private IEnumerator Start()
    {
        screenFader.SetInstant(1f);

        for (int i = 0; i < settleFrames; i++)
            yield return null;

        yield return screenFader.FadeTo(0f, fadeInSeconds);

        startingRoom.Reveal();
        startingRoom?.BeginRoomIntro();
    }
}