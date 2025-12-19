using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class AttEffect : MonoBehaviour
{
    private LineRenderer LR;
    private BoxCollider2D Collider;
    public SpriteRenderer SR;
    private float timer = 0;
    private float animTime = 0.1f;
    private Vector3[] pos1 =
    {
        new Vector3(-0.0539152622f,0.0261852741f,-6.15494919f),
        new Vector3(1.14005744f,0.8865484f,-6.15494919f),
        new Vector3(1.06982374f,1.97517061f,-6.15494919f),
        new Vector3(0.209461093f,3.01111746f,-6.15494919f)
    };

    private Vector3[] pos2 =
    {
        new Vector3(-1.2860847718f,0.0261852741f,-6.15494919f),
        new Vector3(-2.480057474f,0.8865484f,-6.15494919f),
        new Vector3(-2.409823774f,1.97517061f,-6.15494919f),
        new Vector3(-1.54946112f,3.01111746f,-6.15494919f)
    };

    private Vector2 pos3 = new Vector2(0.603396177f, 1.61344826f);
    private Vector2 pos4 = new Vector2(-2f, 1.61344826f);

    void OnEnable()
    {
        LR = GetComponent<LineRenderer>();
        Collider = GetComponent<BoxCollider2D>();
        if (SR.flipX == false) LoadPos(pos1, pos3);
        else LoadPos(pos2, pos4);
    }
    void Update()
    {
        timer += Time.deltaTime;
        float t = timer / animTime;

        Gradient gradient = new Gradient();

        GradientColorKey[] colorKeys = new GradientColorKey[2];
        colorKeys[0] = new GradientColorKey(Color.white, 0f);
        colorKeys[1] = new GradientColorKey(Color.white, 1f);

        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(0f, 1f - t);
        alphaKeys[1] = new GradientAlphaKey(1f, 1f);

        gradient.SetKeys(colorKeys, alphaKeys);

        LR.colorGradient = gradient;

        if (timer > animTime)
        {
            timer = 0;
            gameObject.SetActive(false);
        }
    }

    void LoadPos(Vector3[] pos1,Vector2 pos2)
    {
        LR.SetPositions(pos1);
        Collider.offset = pos2;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Slime")
        {
            collision.GetComponent<Slime>().GetDamage(20f);
            collision.GetComponent<Slime>().Blink();
        }
    }
}
