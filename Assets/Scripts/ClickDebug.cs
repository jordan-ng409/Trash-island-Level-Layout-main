using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDebug : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Click. Cursor lock = " + Cursor.lockState + ", visible = " + Cursor.visible);

            if (EventSystem.current == null)
            {
                Debug.Log("No active EventSystem");
                return;
            }

            PointerEventData data = new PointerEventData(EventSystem.current);
            data.position = Input.mousePosition;

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, results);

            if (results.Count == 0) Debug.Log("The click hit no UI at all");

            foreach (RaycastResult r in results)
                Debug.Log("Click hit: " + r.gameObject.name);
        }
    }
}