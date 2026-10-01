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
    private Dictionary<Object, AsyncOperationHandle> _handleCache = new Dictionary<Object, AsyncOperationHandle>();

    public void Awake()
    {
        Instance = this;
    }

    public async Task<T> Load<T>(string path) where T : Object
    {
        AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);
        await handle.Task;
        
        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            T result = handle.Result;
            _handleCache[result] = handle;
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
            _handleCache[result] = handle;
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
        _handleCache[result] = handle;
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
            _handleCache[result] = handle;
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
            _handleCache[result] = handle;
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
        if (_handleCache.TryGetValue(asset, out AsyncOperationHandle handle))
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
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
        List<Object> assetsToRelease = new List<Object>(_handleCache.Keys);
        foreach (var asset in assetsToRelease)
        {
            Release(asset);
        }
        
        _handleCache.Clear();
    }

    private void OnDestroy()
    {
        foreach (var handle in _handleCache.Values)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
        _handleCache.Clear();
    }
}