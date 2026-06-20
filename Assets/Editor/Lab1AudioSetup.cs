using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Lab1AudioSetup
{
    private const string MainMenuScene = "Assets/Scenes/MainMenu.unity";
    private const string GameplayScene = "Assets/Scenes/Gameplay.unity";
    private const string EndGameScene = "Assets/Scenes/EndGame.unity";
    private const string MainMenuMusicPath = "Assets/Music/yakastreams-retro-gaming-271301.mp3";
    private const string GameplayMusicPath = "Assets/Music/fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3";
    private const string EndGameMusicPath = "Assets/Music/xtremefreddy-game-music-loop-6-144641.mp3";

    public static void Apply()
    {
        ApplyMusicToScene(MainMenuScene, "Main Menu Music", MainMenuMusicPath, 0.45f);
        ApplyMusicToScene(GameplayScene, "Gameplay Music", GameplayMusicPath, 0.38f);
        ApplyMusicToScene(EndGameScene, "EndGame Music", EndGameMusicPath, 0.42f);
        AssetDatabase.SaveAssets();
        Debug.Log("Lab 1 audio setup completed.");
    }

    private static void ApplyMusicToScene(string scenePath, string objectName, string clipPath, float volume)
    {
        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
        if (clip == null)
        {
            Debug.LogError($"Missing audio clip: {clipPath}");
            return;
        }

        GameObject musicObject = GameObject.Find(objectName);
        if (musicObject == null)
        {
            musicObject = new GameObject(objectName);
        }

        AudioSource audioSource = musicObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = musicObject.AddComponent<AudioSource>();
        }

        audioSource.clip = clip;
        audioSource.playOnAwake = true;
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f;
        audioSource.priority = 128;

        EditorUtility.SetDirty(musicObject);
        EditorUtility.SetDirty(audioSource);
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
    }
}
