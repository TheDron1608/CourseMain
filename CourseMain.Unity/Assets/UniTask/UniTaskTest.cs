using Cysharp.Threading.Tasks;
using UnityEngine;

public class UniTaskTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        await TimerAsync();
        Debug.Log("boom");
    }

    private async UniTask TimerAsync()
    {
        for (int i = 10; i > 0; i--)
        {
            await UniTask.WaitForSeconds(1f);
            Debug.Log(i);
        }
    }
}
