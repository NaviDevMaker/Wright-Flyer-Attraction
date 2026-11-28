using UnityEngine;

public class ObjectChanger
{
    public void Switch(GameObject currentObj, GameObject newObj)
    {
        if (currentObj != null && newObj != null && currentObj.transform.position != newObj.transform.position)
        {
            newObj.transform.position = currentObj.transform.position;
        }

        if (newObj != null)
        {
            newObj.SetActive(true);
        }

        if (currentObj != null)
        {
            currentObj.SetActive(false);
        }
    }
}
