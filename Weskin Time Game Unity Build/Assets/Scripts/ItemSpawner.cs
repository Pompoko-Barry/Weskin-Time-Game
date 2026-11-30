using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public SortableItem[] itemPrefabs;   // drag all 3 prefabs in
    public Color[] colors;               // 3 colors, same order as the enum: Red, Blue, Yellow

    public float startInterval = 2f;
    public float minInterval = 0.5f;
    public float speedUpAmount = 0.05f;

    private float currentInterval;
    private float timer;
    private bool isRunning;

    private void Start()
    {
        StartShift();   // temporary, until the Game State Manager calls this
    }

    public void StartShift()
    {
        currentInterval = startInterval;
        timer = 0;
        isRunning = true;
       
    }

    public void StopShift()
    {
        isRunning = false;
    }

    private void Update()
    {
        if (isRunning != true)
        {
            return;
        }

        timer -= Time.deltaTime;
        
        if (timer <= 0)
        {
            SpawnItem();
            timer = currentInterval;
            currentInterval = Mathf.Max(currentInterval - speedUpAmount, minInterval);
        }
       
    }

    private void SpawnItem()
    {
        // 1. Pick a random prefab:  
        SortableItem prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];


        // 2. Instantiate it at transform.position, store the result in a variable
        SortableItem newItem = Instantiate(prefab, transform.position, Quaternion.identity);



        // 3. Pick a random color   
        ItemColor c = (ItemColor)Random.Range(0, 3);

        // 4. Set the new item's itemColor to c
        newItem.itemColor = c;

       // ItemColor = itemColor(c);
        // 5. Set its SpriteRenderer color to colors[(int)c]

        newItem.GetComponent<SpriteRenderer>().color = colors[(int)c];
    }
}