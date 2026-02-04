using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bg_mover2 : MonoBehaviour
{
    public Transform[] tiles;   // 4 тайла фона
    public Camera cam;

    public float width = 10f;   // ширина тайла
    public float height = 5f;   // высота тайла

    void Update()
    {
        if (!cam) return;

        Vector3 c = cam.transform.position;
        float stepX = width * 2f;
        float stepY = height * 2f;

        foreach (var t in tiles)
        {
            Vector3 p = t.position;

            if (c.x - p.x > width) p.x += stepX;
            else if (p.x - c.x > width) p.x -= stepX;

            if (c.y - p.y > height) p.y += stepY;
            else if (p.y - c.y > height) p.y -= stepY;

            t.position = p;
        }
    }
}
