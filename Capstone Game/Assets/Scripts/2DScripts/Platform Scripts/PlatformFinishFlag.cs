
using UnityEngine;
using System.Collections;

public class PlatformFinishFlag : MonoBehaviour
{
    public GameObject winScreen;
    public ComputerManager computerManager;

    private bool levelFinished = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (levelFinished || !collision.CompareTag("Player"))
            return;

        levelFinished = true;
        StartCoroutine(WinSequence());
    }

    IEnumerator WinSequence()
    {
        winScreen.SetActive(true);

        yield return new WaitForSeconds(3f);

        computerManager.CompletePlatformer();
        computerManager.ReturnToDesktop();
    }
}
