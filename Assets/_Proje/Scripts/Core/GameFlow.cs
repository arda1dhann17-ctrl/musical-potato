using UnityEngine;
using UnityEngine.SceneManagement;

public enum FlowState { MainMenu, Story, Playing, Paused, Shop, Jumpscare, GameOver, Victory, Journal }

/// <summary>
/// Oyunun akışı: ana menü → hikaye → oyun → duraklatma / dükkân / ölüm / zafer.
/// Kayıtların ne zaman alınacağı da buradan yönetilir.
/// </summary>
public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance { get; private set; }
    public static FlowState State => Instance != null ? Instance.state : FlowState.Playing;
    public static bool IsPlaying => State == FlowState.Playing;

    [Tooltip("Ana menüde görünen oyun adı.")]
    public string gameTitle = "KARAÇAM";
    public string gameSubtitle = "Gün doğmadan köyü ayağa kaldır.";

    public PlayerController player;
    [Tooltip("Ana menüde arka planda köyü gezen kamera.")]
    public Camera menuCamera;
    public Transform[] menuCameraPath;
    public float autosaveInterval = 60f;

    public string CurrentSave { get; private set; }
    public float PlayTime { get; private set; }
    public ShopCounter CurrentShop { get; private set; }
    public bool IsNewGame { get; private set; }

    FlowState state = FlowState.MainMenu;
    float autosaveTimer, menuCamT, relockUntil;
    static string pendingLoad, pendingRestart;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; pendingLoad = null; pendingRestart = null; }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        if (!string.IsNullOrEmpty(pendingRestart))
        {
            string name = pendingRestart;
            pendingRestart = null;
            StartNewGame(name);
            return;
        }
        if (!string.IsNullOrEmpty(pendingLoad))
        {
            var data = SaveSystem.Load(pendingLoad);
            pendingLoad = null;
            if (data != null) { LoadGame(data); return; }
        }
        EnterMenu();
    }

    // ---------- Durum geçişleri ----------

    void EnterMenu()
    {
        state = FlowState.MainMenu;
        SetCameras(menu: true);
        SetCursor(locked: false);
        AudioManager.Instance.SetMusic("menu_muzik", 0.55f);
        AudioManager.Instance.SetAmbience("ortam", 0.3f);
    }

    public void StartNewGame(string saveName)
    {
        CurrentSave = saveName;
        IsNewGame = true;
        PlayTime = 0f;
        state = FlowState.Story;
        AudioManager.Instance.SetMusic(null, 0f);
        StoryUI.Instance.Begin(BeginPlay);
    }

    public void LoadGame(SaveData data)
    {
        CurrentSave = data.name;
        IsNewGame = false;
        PlayTime = data.playTime;
        GameManager.Instance.ApplySave(data);
        BeginPlay();
        GameHUD.Show(Loc.T($"\"{data.name}\" kaydı yüklendi.", $"Save \"{data.name}\" loaded."), 3f);
    }

    void BeginPlay()
    {
        state = FlowState.Playing;
        Time.timeScale = 1f;
        SetCameras(menu: false);
        SetCursor(locked: true);
        AudioManager.Instance.SetMusic(null, 0f);
        AudioManager.Instance.SetAmbience("ortam", 0.6f);
        autosaveTimer = autosaveInterval;
        SaveNow(silent: true);
        if (IsNewGame) GameHUD.ShowControlsHint();
    }

    public void Pause()
    {
        if (state != FlowState.Playing) return;
        state = FlowState.Paused;
        Time.timeScale = 0f;
        SetCursor(false);
    }

    public void Resume()
    {
        if (state != FlowState.Paused && state != FlowState.Shop) return;
        state = FlowState.Playing;
        Time.timeScale = 1f;
        CurrentShop = null;
        SetCursor(true);
        // Esc tuşu editörde/tarayıcıda fare kilidini kendisi de bırakır; kısa bir süre tekrar kilitlemeyi dene.
        relockUntil = Time.unscaledTime + 1.2f;
    }

    public void OpenShop(ShopCounter counter)
    {
        if (state != FlowState.Playing) return;
        CurrentShop = counter;
        state = FlowState.Shop;
        Time.timeScale = 0f;
        SetCursor(false);
    }

    public void CloseShop() => Resume();

    /// <summary>Dedenin defterini açar (oyun durur). page: gösterilecek sayfa (-1: son seçilen).</summary>
    public void OpenJournal(int page = -1)
    {
        if (state != FlowState.Playing && state != FlowState.Paused) return;
        if (page >= 0) JournalUI.SelectedPage = page;
        state = FlowState.Journal;
        Time.timeScale = 0f;
        SetCursor(false);
        AudioManager.Play2D("tik", 0.4f, 0.7f);
    }

    public void CloseJournal()
    {
        if (state != FlowState.Journal) return;
        state = FlowState.Playing;
        Time.timeScale = 1f;
        SetCursor(true);
        relockUntil = Time.unscaledTime + 1.2f;
    }

    public void SetJumpscare(bool on)
    {
        if (on && state == FlowState.Playing) state = FlowState.Jumpscare;
        else if (!on && state == FlowState.Jumpscare) state = FlowState.Playing;
    }

    /// <summary>Can bitti: kayıt silinir, her şey (eşyalar, akçe, onarımlar) sıfırlanır.</summary>
    public void GameOver()
    {
        state = FlowState.GameOver;
        if (!string.IsNullOrEmpty(CurrentSave)) SaveSystem.Delete(CurrentSave);
        SetCursor(false);
        AudioManager.Instance.SetAmbience("ortam", 0.25f);
    }

    public void Victory()
    {
        SaveNow(silent: true);
        state = FlowState.Victory;
        SetCursor(false);
        AudioManager.Instance.SetMusic("menu_muzik", 0.5f);
    }

    public void SaveNow(bool silent = false)
    {
        if (string.IsNullOrEmpty(CurrentSave)) return;
        if (state != FlowState.Playing && state != FlowState.Paused && state != FlowState.Shop && state != FlowState.Victory) return;
        SaveSystem.Write(GameManager.Instance.BuildSave(CurrentSave, PlayTime));
        if (!silent) GameHUD.Toast(Loc.T("Oyun kaydedildi", "Game saved"));
    }

    public void ReturnToMenu()
    {
        if (state == FlowState.Playing || state == FlowState.Paused || state == FlowState.Shop) SaveNow(true);
        ReloadScene();
    }

    /// <summary>Ölünce: aynı kayıt adıyla en baştan, hikâyeden başlar.</summary>
    public void RestartFromBeginning()
    {
        pendingRestart = string.IsNullOrEmpty(CurrentSave) ? Loc.T("Kayıt", "Save") : CurrentSave;
        ReloadScene();
    }

    static void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ---------- Her kare ----------

    void Update()
    {
        switch (state)
        {
            case FlowState.Playing:
                PlayTime += Time.deltaTime;
                autosaveTimer -= Time.deltaTime;
                if (autosaveTimer <= 0f) { autosaveTimer = autosaveInterval; SaveNow(); }
                if (InputBridge.PausePressed()) Pause();
                else if (InputBridge.JournalPressed()) OpenJournal();
                // Tarayıcıda fare kilidi kaybolursa tıklayınca geri al
                if (Cursor.lockState != CursorLockMode.Locked && (InputBridge.ClickPressed() || Time.unscaledTime < relockUntil)) SetCursor(true);
                break;
            case FlowState.Paused:
                if (InputBridge.PausePressed() && !OverlayUI.InSubmenu) Resume();
                break;
            case FlowState.Shop:
                if (InputBridge.PausePressed()) CloseShop();
                break;
            case FlowState.Journal:
                if (InputBridge.PausePressed() || InputBridge.JournalPressed()) CloseJournal();
                break;
        }

        if (state == FlowState.MainMenu || state == FlowState.Story) MoveMenuCamera();
    }

    void MoveMenuCamera()
    {
        if (menuCamera == null || menuCameraPath == null || menuCameraPath.Length < 2) return;
        menuCamT += Time.unscaledDeltaTime * 0.025f;
        float f = menuCamT % 1f * menuCameraPath.Length;
        int i = Mathf.FloorToInt(f);
        var a = menuCameraPath[i % menuCameraPath.Length];
        var b = menuCameraPath[(i + 1) % menuCameraPath.Length];
        float k = Mathf.SmoothStep(0f, 1f, f - i);
        menuCamera.transform.SetPositionAndRotation(Vector3.Lerp(a.position, b.position, k), Quaternion.Slerp(a.rotation, b.rotation, k));
    }

    void SetCameras(bool menu)
    {
        if (menuCamera) menuCamera.gameObject.SetActive(menu);
        if (player && player.cam) player.cam.enabled = !menu;
    }

    public static void SetCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
