using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAim : MonoBehaviour
{
    public Transform crosshair;
    private Camera cam;
    private Plane ground;
    private bool wasAiming;

    void Start()
    {
        cam = Camera.main;
        if (cam == null || crosshair == null)
        {
            Debug.LogError("PlayerAim 有槽没拖！");
            enabled = false;
            return;
        }

        ground = new Plane(Vector3.up, Vector3.zero);
        crosshair.gameObject.SetActive(false);
    }

    void Update()
    {
        bool aiming = Input.GetMouseButton(1);
        if (aiming != wasAiming)
        {
            crosshair.gameObject.SetActive(aiming);
            wasAiming = aiming;
        }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (ground.Raycast(ray, out float enter))
        {
            Vector3 hit = ray.GetPoint(enter);

            Vector3 dir = hit - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0f)
                transform.rotation = Quaternion.LookRotation(dir);

            Vector3 p = crosshair.position;
            crosshair.position = new Vector3(hit.x, p.y, hit.z);
        }
    }
}
