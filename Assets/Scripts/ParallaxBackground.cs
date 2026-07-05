using System;
using Unity.VisualScripting;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float parallaxEffectMultiplier;
    public Renderer backgroundRenderer;
    public GameObject gameController;
    public CameraMovement camera;

    void Start()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController");
        camera = gameController.GetComponent<CameraMovement>();
    }

    void Update() {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            float multiplier = camera.getSpeed() / 4 * parallaxEffectMultiplier;
            backgroundRenderer.material.mainTextureOffset += new Vector2(multiplier * Time.deltaTime, 0f);
        }
    }
}
