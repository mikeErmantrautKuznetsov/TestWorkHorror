using System.Collections;
using UnityEngine;

public class ControllerCoffee : MonoBehaviour
{
    [SerializeField]
    private AudioClip _soundPrepareCoffee;
    [SerializeField]
    private AudioSource _audioSource;
    [SerializeField]
    private PrepareCoffeeView _prepareCoffeeView;

    private void OnEnable()
    {
        EventBus.Instance.Value.OnPlaySoundPrepareCoffee += PlaySoundPrepareCoffee;
    }

    private void OnDisable()
    {
        EventBus.Instance.Value.OnPlaySoundPrepareCoffee -= PlaySoundPrepareCoffee;
    }

    private void PlaySoundPrepareCoffee()
    {
        _audioSource.PlayOneShot(_soundPrepareCoffee);
        _prepareCoffeeView.SetActivePrepareCoffee();
        StartCoroutine(FinishPrepareCoffee());
    }

    private IEnumerator FinishPrepareCoffee()
    {
        yield return new WaitForSeconds(15f);
        _prepareCoffeeView.SetActiveFinishPrepare();
    }
}
