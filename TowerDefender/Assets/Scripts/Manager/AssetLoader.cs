using System.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Collections;

public class AssetLoader : MonoBehaviour
{
    public static AssetLoader Instance;
    // Loading the same asset twice returns the same object, so each key can own several handles
    private Dictionary<Object, List<AsyncOperationHandle>> _handleCache = new Dictionary<Object, List<AsyncOperationHandle>>();

    private void TrackHandle(Object asset, AsyncOperationHandle handle)
    {
        if (!_handleCache.TryGetValue(asset, out List<AsyncOperationHandle> handles))
        {
            handles = new List<AsyncOperationHandle>();
            _handleCache[asset] = handles;
        }
        handles.Add(handle);
    }

    public void Awake()
    {
        // Lives on the persistent GameManager object; the duplicate in the next scene gets destroyed with it
        if (Instance != null && Instance != this) return;
        Instance = this;
    }

    public async Task<T> Load<T>(string path) where T : Object
    {
        AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);
        await handle.Task;
        
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            T result = handle.Result;
            TrackHandle(result, handle);
            return result;
        }
        return null;
    }

    public async Task<AudioSource> AddSound(GameObject owner, string path, bool playOnAwake)
    {
        AudioSource audioSource = owner.AddComponent<AudioSource>();
        AudioClip clip = await Load<AudioClip>(path);
        audioSource.clip = clip;
        audioSource.playOnAwake = playOnAwake;
        return audioSource;
    }

    public async Task<T> LoadAsync<T>(string path) where T : Object
    {
        AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            T result = handle.Result;
            TrackHandle(result, handle);
            return result;
        }
        return null;
    }

    public async Task<GameObject> Spawn(string path, Vector3? position = null, Quaternion? rotation = null, Transform parent = null)
    {
        AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(path,   
            position ?? new Vector3(0,-10,0), 
            rotation ?? Quaternion.identity, 
            parent);
        
        await handle.Task;

        if (handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError($"AssetLoader.Spawn failed for '{path}': {handle.OperationException}");
            return null;
        }

        GameObject result = handle.Result;
        TrackHandle(result, handle);
        return result;
    }

    public async Task<GameObject> SpawnAsync(string path, Vector3? position = null, Quaternion? rotation = null, Transform parent = null)
    {
        AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(path, 
            position ?? Vector3.zero, 
            rotation ?? Quaternion.identity, 
            parent);
        
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject result = handle.Result;
            TrackHandle(result, handle);
            return result;
        }
        return null;
    }

    public async Task<GameObject> InstantiateGameObjectAsync(string path)
    {
        AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(path);
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            GameObject result = handle.Result;
            TrackHandle(result, handle);
            return result;
        }
        return null;
    }

    public void Release<T>(T asset, float delay = 0) where T : Object
    {
        if (asset == null) return;

        if (delay > 0)
        {
            StartCoroutine(DelayedRelease(asset, delay));
            return;
        }

        ReleaseImmediate(asset);
    }

    private void ReleaseImmediate<T>(T asset) where T : Object
    {
        if (_handleCache.TryGetValue(asset, out List<AsyncOperationHandle> handles))
        {
            AsyncOperationHandle handle = handles[handles.Count - 1];
            handles.RemoveAt(handles.Count - 1);
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
            if (handles.Count == 0)
                _handleCache.Remove(asset);
        }

        if (asset is GameObject gameObject)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator DelayedRelease<T>(T asset, float delay) where T : Object
    {
        yield return new WaitForSeconds(delay);
        ReleaseImmediate(asset);
    }

    public async Task<GameObject> LoadGameObject(string path) => await Load<GameObject>(path);

    public async Task<Sprite> LoadSprite(string path) => await Load<Sprite>(path);

    public async Task<AudioClip> LoadAudioClip(string path) => await Load<AudioClip>(path);

    public void ReleaseGameObject(GameObject obj, float delay = 0) => Release(obj, delay);

    public void ReleaseSprite(Sprite sprite, float delay = 0) => Release(sprite, delay);

    public void ReleaseAudioClip(AudioClip clip, float delay = 0) => Release(clip, delay);

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ReleaseAllAssets();
    }

    public void ReleaseAllAssets()
    {
        foreach (var entry in _handleCache)
        {
            // Objects already destroyed with the previous scene are skipped, as before
            if (entry.Key == null) continue;

            ReleaseHandles(entry.Value);
            if (entry.Key is GameObject gameObject)
                Destroy(gameObject);
        }

        _handleCache.Clear();
    }

    private void ReleaseHandles(List<AsyncOperationHandle> handles)
    {
        foreach (var handle in handles)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;

        foreach (var handles in _handleCache.Values)
            ReleaseHandles(handles);
        _handleCache.Clear();
    }
}