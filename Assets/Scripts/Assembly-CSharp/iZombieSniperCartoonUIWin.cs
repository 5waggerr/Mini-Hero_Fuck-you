using UnityEngine;

[RequireComponent(typeof(MobileMovieTexture))]
public class iZombieSniperCartoonUIWin : MonoBehaviour, TUIHandler
{
    public TUI m_TUI;

    private iZombieSniperGameState m_GameState;

    private bool m_bEnter;

    private MobileMovieTexture m_moveTextrue;

    private void Awake()
    {
        m_moveTextrue = GetComponent<MobileMovieTexture>();
        m_moveTextrue.onFinished += OnFinshed;
    }

    private void OnFinshed(MobileMovieTexture sender)
    {
        if (!m_bEnter)
        {
            m_bEnter = true;
            Debug.Log(m_GameState.m_CartoonState);
            switch (m_GameState.m_CartoonState)
            {
                case CartoonEnum.kGame:
                    iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kGame);
                    break;
                case CartoonEnum.kWin:
                case CartoonEnum.kLose:
                    iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kMenu);
                    break;
            }
        }
    }

    private void Start()
    {
        m_TUI = TUI.Instance("TUI");
        m_TUI.SetHandler(this);
        m_GameState = iZombieSniperGameApp.GetInstance().m_GameState;
        m_bEnter = false;
        GameObject gameObject = null;
        switch (m_GameState.m_CartoonState)
        {
            case CartoonEnum.kGame:
                m_moveTextrue.Path = "XAdVideo.mp4";
                m_moveTextrue.Play();
                gameObject = (GameObject)Object.Instantiate(Resources.Load("ZombieSniper/Video/XAdVideo"));
                if (gameObject != null)
                {
                    iMovieAudio component2 = gameObject.GetComponent<iMovieAudio>();
                    if (component2 != null && component2.m_AudioClip != null)
                    {
                        AudioSource.PlayClipAtPoint(component2.m_AudioClip, Camera.main.transform.position, 1f);
                    }
                }
                break;
            case CartoonEnum.kWin:
                m_moveTextrue.Path = "XAdVideo_win.mp4";
                m_moveTextrue.Play();
                gameObject = (GameObject)Object.Instantiate(Resources.Load("ZombieSniper/Video/XAdVideoWin"));
                if (gameObject != null)
                {
                    iMovieAudio component3 = gameObject.GetComponent<iMovieAudio>();
                    if (component3 != null && component3.m_AudioClip != null)
                    {
                        AudioSource.PlayClipAtPoint(component3.m_AudioClip, Camera.main.transform.position, 1f);
                    }
                }
                break;
            case CartoonEnum.kLose:
                m_moveTextrue.Path = "XAdVideo_lose.mp4";
                m_moveTextrue.Play();
                gameObject = (GameObject)Object.Instantiate(Resources.Load("ZombieSniper/Video/XAdVideoLose"));
                if (gameObject != null)
                {
                    iMovieAudio component = gameObject.GetComponent<iMovieAudio>();
                    if (component != null && component.m_AudioClip != null)
                    {
                        AudioSource.PlayClipAtPoint(component.m_AudioClip, Camera.main.transform.position, 1f);
                    }
                }
                break;
        }
        if (gameObject != null)
        {
            Object.Destroy(gameObject);
            gameObject = null;
        }
        Resources.UnloadUnusedAssets();
    }

    private void Update()
    {
        TUIInput[] input = TUIInputManager.GetInput();
        TUIInput[] array = input;
        foreach (TUIInput input2 in array)
        {
            m_TUI.HandleInput(input2);
        }
    }

    public void HandleEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
    {
        if (!(control.name == "btnSkip") || eventType != 3)
        {
            return;
        }
        m_moveTextrue.Stop();
        if (!m_bEnter)
        {
            m_bEnter = true;
            Debug.Log(m_GameState.m_CartoonState);
            switch (m_GameState.m_CartoonState)
            {
                case CartoonEnum.kGame:
                    iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kGame);
                    break;
                case CartoonEnum.kWin:
                case CartoonEnum.kLose:
                    iZombieSniperGameApp.GetInstance().EnterScene(SceneEnum.kMenu);
                    break;
            }
        }
    }
}