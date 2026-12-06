using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance {  get; private set; }
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeDuration = 0.7f;
    [SerializeField] CinemachineCamera vcam;


    Vector3 originalDamping;

    private void Awake()
    {
        if (Instance == null) Instance=this;
        else Destroy(gameObject);

        var transposer = vcam.GetComponent<CinemachinePositionComposer>();
        if (transposer != null)
        {
            // В новых версиях Damping хранится в структуре Vector3
            originalDamping = transposer.Damping;
        }
        //originalDamping = new Vector3(transposer.m_XDamping, transposer.m_YDamping, transposer.m_ZDamping );
    }

    async Task Fade(float targetTransparency)
    {
        float start = canvasGroup.alpha, t = 0;
        while (t < fadeDuration)
        {
            t+= Time.deltaTime;
            canvasGroup.alpha=Mathf.Lerp(start, targetTransparency, t/fadeDuration);
            await Task.Yield();
        }
        canvasGroup.alpha=targetTransparency;
    }

    public async Task FadeOut()
    {
        await Fade(1);

        SetBamping(Vector3.zero);
    }

    public async Task FadeIn()
    {
        await Fade(0);
        SetBamping(originalDamping);
    }
    public void WarpCameraToTarget()
    {
        if (vcam == null) return;

        // Заставляем Cinemachine сбросить состояние и телепортировать камеру к цели
        vcam.PreviousStateIsValid = false;
    }
    void SetBamping(Vector3 d)
    {
        var composer = vcam.GetComponent<CinemachinePositionComposer>();
        if (composer != null)
        {
            composer.Damping = d;
        }

    }
}
