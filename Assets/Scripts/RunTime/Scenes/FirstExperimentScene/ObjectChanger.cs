using UnityEngine;

public class ObjectChanger
{
    public void Switch(GameObject currentObj, GameObject newObj, bool isSetPos = true)
    {
        Switch(new[] { currentObj }, isSetPos, newObj);
    }

    public void Switch(GameObject[] currentObjects, bool isSetPos = true, params GameObject[] newObjects)
    {
        GameObject currentObj = First(currentObjects);
        GameObject newObj = First(newObjects);
        if (isSetPos && currentObj != null && newObj != null && currentObj.transform.position != newObj.transform.position)
        {
            newObj.transform.position = currentObj.transform.position;
        }

        SetActive(newObjects, true);
        SetActive(currentObjects, false);
    }

    static GameObject First(GameObject[] objects)
    {
        if (objects == null)
        {
            return null;
        }

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                return objects[i];
            }
        }

        return null;
    }

    static void SetActive(GameObject[] objects, bool active)
    {
        if (objects == null)
        {
            return;
        }

        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null)
            {
                objects[i].SetActive(active);
            }
        }
    }
}
