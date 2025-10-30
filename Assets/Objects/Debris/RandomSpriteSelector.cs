using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RandomSpriteSelector : MonoBehaviour
{ 
    [SerializeField] private Sprite[] sprites;

    private void Start()
    {
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogWarning($"{name}: список спрайтов пуст!");
            return;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        int randomIndex = Random.Range(0, sprites.Length);
        sr.sprite = sprites[randomIndex];
    }
}
