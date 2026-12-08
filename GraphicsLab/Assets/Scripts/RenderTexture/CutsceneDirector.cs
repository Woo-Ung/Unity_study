using UnityEngine;
using System.Collections;
using Unity.Cinemachine;

public class CutsceneDirector : MonoBehaviour
{
    private const string TAG_PLAYER = "Player";
    private const int CUTSCENE_PRIORITY_ON = 30;
    private const int CUTSCENE_PRIORITY_OFF = 0;
    private const float HOLD_SECONDS = 2f;

    [SerializeField] private CinemachineBrain _brain;
    [SerializeField] private CinemachineCamera _enemyCamera;
    [SerializeField] private PlayerMover _playerMover;

    private readonly WaitForSeconds _waitHold = new WaitForSeconds(HOLD_SECONDS);

    private bool _hasPlayed;

    private void OnTriggerEnter(Collider other)
    {
        TryStartCutscene(other);
    }

    private void TryStartCutscene(Collider other)
    {
        if(_hasPlayed || !other.CompareTag(TAG_PLAYER))
        {
            return;
        }

        _hasPlayed = true;
        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        _playerMover.enabled = false;

        _enemyCamera.Priority = CUTSCENE_PRIORITY_ON;
        yield return new WaitUntil(IsEnemyCameraActive);
        yield return new WaitUntil(() => !_brain.IsBlending);

        yield return _waitHold;

        _enemyCamera.Priority = CUTSCENE_PRIORITY_OFF;
        yield return new WaitUntil(() => !IsEnemyCameraActive());
        yield return new WaitUntil(() => !_brain.IsBlending);

        _playerMover.enabled = true;
    }

    private bool IsEnemyCameraActive()
    {
        return _brain.ActiveVirtualCamera == (ICinemachineCamera)_enemyCamera;
    }

}
