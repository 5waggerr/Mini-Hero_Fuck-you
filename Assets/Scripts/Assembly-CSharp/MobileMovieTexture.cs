using System;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class MobileMovieTexture : MonoBehaviour
{
    public delegate void OnFinished(MobileMovieTexture sender);

    [SerializeField] private string m_path;
    [SerializeField] private Material m_movieMaterial;
    [SerializeField] private bool m_playAutomatically = true;
    [SerializeField] private bool m_loop = true;

    private VideoPlayer m_videoPlayer;
    private RenderTexture m_renderTexture;
    private bool m_isPaused = false;

    public string Path
    {
        get { return m_path; }
        set { m_path = value; }
    }

    public bool playAutomatically
    {
        set { m_playAutomatically = value; }
    }

    public int width
    {
        get { return (m_videoPlayer != null && m_videoPlayer.texture != null) ? m_videoPlayer.texture.width : 1280; }
    }

    public int height
    {
        get { return (m_videoPlayer != null && m_videoPlayer.texture != null) ? m_videoPlayer.texture.height : 720; }
    }

    public float aspectRatio
    {
        get { return height > 0 ? (float)width / height : 1f; }
    }

    public bool isPlaying
    {
        get { return m_videoPlayer != null && m_videoPlayer.isPlaying; }
    }

    public bool pause
    {
        get { return m_isPaused; }
        set
        {
            if (m_videoPlayer == null) return;
            m_isPaused = value;
            if (value) m_videoPlayer.Pause();
            else m_videoPlayer.Play();
        }
    }

    public event OnFinished onFinished;

    private void Awake()
    {
        m_videoPlayer = GetComponent<VideoPlayer>();
        if (m_videoPlayer == null)
        {
            m_videoPlayer = gameObject.AddComponent<VideoPlayer>();
        }
        m_videoPlayer.playOnAwake = false;
        m_videoPlayer.source = VideoSource.Url;
        m_videoPlayer.isLooping = m_loop;
        m_videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        m_videoPlayer.loopPointReached += HandleVideoFinished;
    }

    private void Start()
    {
        if (m_playAutomatically)
        {
            Play();
        }
    }

    public void Play()
    {
        if (m_videoPlayer == null) return;

        string fileName = string.IsNullOrEmpty(m_path) ? "XAdVideo.mp4" : m_path;
        string fullPath = System.IO.Path.Combine(Application.streamingAssetsPath, fileName);

        m_isPaused = false;
        m_videoPlayer.source = VideoSource.Url;
        m_videoPlayer.url = fullPath;
        m_videoPlayer.isLooping = m_loop;

        m_videoPlayer.prepareCompleted -= OnVideoPrepared;
        m_videoPlayer.prepareCompleted += OnVideoPrepared;
        m_videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        m_videoPlayer.prepareCompleted -= OnVideoPrepared;

        int w = (source.texture != null && source.texture.width > 0) ? source.texture.width : 1280;
        int h = (source.texture != null && source.texture.height > 0) ? source.texture.height : 720;

        if (m_renderTexture == null || m_renderTexture.width != w || m_renderTexture.height != h)
        {
            if (m_renderTexture != null) m_renderTexture.Release();
            m_renderTexture = new RenderTexture(w, h, 0);
        }

        m_videoPlayer.targetTexture = m_renderTexture;

        if (m_movieMaterial != null)
        {
            m_movieMaterial.shader = Shader.Find("Unlit/Texture");
            m_movieMaterial.mainTexture = m_renderTexture;
            m_movieMaterial.mainTextureScale = Vector2.one;
            m_movieMaterial.mainTextureOffset = Vector2.zero;
        }

        m_videoPlayer.Play();
    }

    public void Stop()
    {
        if (m_videoPlayer != null)
        {
            m_isPaused = false;
            m_videoPlayer.Stop();
        }
    }

    private void HandleVideoFinished(VideoPlayer source)
    {
        if (!m_loop && onFinished != null)
        {
            onFinished(this);
        }
    }

    private void OnDestroy()
    {
        if (m_videoPlayer != null)
        {
            m_videoPlayer.loopPointReached -= HandleVideoFinished;
        }
        if (m_renderTexture != null)
        {
            m_renderTexture.Release();
        }
    }
}   