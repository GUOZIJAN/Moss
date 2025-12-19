using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG;
using DG.Tweening;
using UnityEditor.Experimental.GraphView;

public class Slime : MonoBehaviour
{
    float timer = 0;
    float jumpGap = 2f;
    float jumpTime = 1f;
    float jumpPower = 1.5f;
    float jumpDis = 1.5f;
    int jumpNum = 1;

    public float HP = 100f;

    public Transform PlayerTrans;
    public Renderer Render;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > jumpGap)
        {
            Jump();
            timer = 0;
        }
    }

    public void GetDamage(float val)
    {
        HP -= val;
        if (HP <= 0) Destroy(this.gameObject);
    }


    void Jump()
    {
        float dir = PlayerTrans.position.x - transform.position.x > 0 ? 1 : -1;
        Vector3 endpos = new Vector3(transform.position.x + dir * jumpDis, transform.position.y, transform.position.z);
        transform.DOJump(endpos, jumpPower, jumpNum, jumpTime).SetEase(Ease.OutQuad);
    }

    public void Blink()
    {
        StartCoroutine(DoBlink(2, 0.1f));
    }
    
    IEnumerator DoBlink(int blinkNum, float seconds)
    {
        for (int i = 0; i < blinkNum * 2; i++)
        {
            Render.enabled = !Render.enabled;
            yield return new WaitForSeconds(seconds);
        }
        Render.enabled = true;
    }
}
