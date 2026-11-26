using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FloatingTextObjectPool : MonoBehaviour
{
    public Camera MainCamera {  get; private set; }
    public List<TextMeshPro> TextList = new List<TextMeshPro>();
    public int CurrentText = 0;
    [SerializeField] private int _numberOfText = 5;
    [SerializeField] private int _textSize = 10;
    [SerializeField] private Vector3 _chaoticOffset = new Vector3(.1f, .1f, 0);
    private async void Awake()
    {
        TextList = new List<TextMeshPro>();
        TextMeshPro template = null;
        for (int i = 0; i < _numberOfText; i++)
        {
            float newPositionX = Random.Range(-_chaoticOffset.x, _chaoticOffset.x);
            float newPositionY = Random.Range(-_chaoticOffset.y, _chaoticOffset.y);
            // One Addressables instantiate per pool; the rest are synchronous clones
            TextMeshPro text;
            if (template == null)
            {
                text = (await AssetLoader.Instance.Spawn(GameResourcePath.FloatingTextPPath, parent: transform))
                    .GetComponent<TextMeshPro>();
                template = text;
            }
            else
                text = Instantiate(template, transform);

            text.rectTransform.localPosition = new Vector3(newPositionX, newPositionY, 0);
            text.fontSize = _textSize;
            TextList.Add(text);
        }
        SetAllTextState(false);
        MainCamera = Camera.main;
    }
    public void LateUpdate()
    {
        if (MainCamera == null) return;
        transform.LookAt(MainCamera.transform);
        transform.rotation = MainCamera.transform.rotation;
    }
    private void SetAllTextState(bool state)
    {
        foreach (TextMeshPro textMeshPro in TextList)
            textMeshPro.gameObject.SetActive(state);
    }
    public void DamageTaken(int damage, bool critical)
    {
        if (CurrentText > TextList.Count-1)
            CurrentText = 0;
        TextList[CurrentText].color = critical ? Color.red : Color.white;
        TextList[CurrentText].SetText("-{0}", damage); // no string allocation per hit
        TextList[CurrentText].gameObject.SetActive(true);
        CurrentText++;
    }



}
