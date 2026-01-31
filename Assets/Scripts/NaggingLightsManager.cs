using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NaggingLightsManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera cam;              
    [SerializeField] private RoomManager activeRoom; 

    [Header("Debug Pulse Timing")]
    [SerializeField] private float minInterval = 4f;
    [SerializeField] private float maxInterval = 6f;

    [Header("Debug Sampling")]
    [SerializeField] private int maxTargetsPerPulse = 4;

    private Coroutine routine;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    public void SetActiveRoom(RoomManager room)
    {
        activeRoom = room;

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(DebugPulseRoutine());
    }

    public void ClearActiveRoom()
    {
        activeRoom = null;

        if (routine != null) StopCoroutine(routine);
        routine = null;
    }

    private IEnumerator DebugPulseRoutine()
    {
        while (true)
        {
            float wait = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(wait);

            if (cam == null || activeRoom == null) continue;

            var targets = activeRoom.GetUnsolvedWrongObjects(mustBeActiveInHierarchy: true);
            if (targets.Count == 0)
            {
                Debug.Log("[NaggingLights] No unsolved targets.");
                continue;
            }

            int n = Mathf.Min(maxTargetsPerPulse, targets.Count);

            var pool = new List<WrongObject>(targets);

            Debug.Log($"[NaggingLights] Pulse: {targets.Count} unsolved targets, sampling {n}");

            for (int i = 0; i < n; i++)
            {
                int idx = Random.Range(0, pool.Count);
                var wo = pool[idx];
                pool.RemoveAt(idx);

                var info = DescribeDirection(wo.transform.position);
                Debug.Log($"  -> {wo.name} | {info}");
            }
        }
    }

    private string DescribeDirection(Vector3 worldPos)
    {
        Vector3 vp = cam.WorldToViewportPoint(worldPos);

        Vector2 fromCenter = new Vector2(vp.x - 0.5f, vp.y - 0.5f);

        if (vp.z < 0f)
            fromCenter = -fromCenter;

        if (fromCenter.sqrMagnitude < 0.000001f)
            return $"CENTER-ish (vp={vp})";

        string dir8 = ToDir8(fromCenter);

        bool inFront = vp.z >= 0f;
        bool onScreen = vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;

        return $"{dir8} | vp=({vp.x:0.00},{vp.y:0.00},{vp.z:0.00}) front={inFront} onScreen={onScreen}";
    }

    private string ToDir8(Vector2 v)
    {
        // angle 0 = right, 90 = up
        float angle = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        int sector = Mathf.FloorToInt((angle + 22.5f) / 45f) % 8;

        return sector switch
        {
            0 => "R",
            1 => "UR",
            2 => "U",
            3 => "UL",
            4 => "L",
            5 => "DL",
            6 => "D",
            7 => "DR",
            _ => "?"
        };
    }
}
