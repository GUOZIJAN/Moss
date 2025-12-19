using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Player : MonoBehaviour
{
    private Animator Anim;
    private Rigidbody2D Rigbody;
    private SpriteRenderer SR;
    public Renderer Render;
    public GameObject AttEffect;

    float moveX;
    float moveSpeed = 5f;
    float jumpSpeed = 5f;
    float dashX = 5f;
    public float HP = 100f;
    bool super = false;
    PlayerState playerState = PlayerState.Idle;
    public enum PlayerState
    {
        Idle,
        Walk
    }

    void Start()
    {
        Anim = GetComponent<Animator>();
        Rigbody = GetComponent<Rigidbody2D>();
        SR = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        moveX = Input.GetAxis("Horizontal");
        Rigbody.velocity = new Vector2(moveSpeed * moveX, Rigbody.velocity.y);
        if (moveX == 0)
        {
            SetIdle();
        }
        else if (moveX > 0)
        {
            SetWalk();
            SR.flipX = false;
        }
        else
        {
            SetWalk();
            SR.flipX = true;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Anim.SetTrigger("isJump");
            Rigbody.velocity = new Vector2(moveSpeed * moveX, jumpSpeed);
        }

        if (Input.GetKeyDown(KeyCode.Keypad2))
        {
            Anim.SetTrigger("isDash");
            transform.DOMoveX(transform.position.x + dashX * (SR.flipX ? -1 : 1), 0.53f);
        }

        if (Input.GetKeyDown(KeyCode.Keypad1))
        {
            AttEffect.SetActive(true);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Slime" && !super)
        {
            GetDamage(20);
            Blink();
        }
    }

    void SetIdle()
    {
        Anim.SetBool("isWalk", false);
        playerState = PlayerState.Idle;
    }
    void SetWalk()
    {
        Anim.SetBool("isWalk", true);
        playerState = PlayerState.Walk;
    }

    public void GetDamage(float val)
    {
        HP -= val;
        if (HP <= 0) Destroy(this.gameObject);
    }
    
    public void Blink()
    {
        StartCoroutine(DoBlink(2, 0.1f));
    }
    
    IEnumerator DoBlink(int blinkNum, float seconds)
    {
        super = true;
        for (int i = 0; i < blinkNum * 2; i++)
        {
            Render.enabled = !Render.enabled;
            yield return new WaitForSeconds(seconds);
        }
        Render.enabled = true;
        super = false;
    }
}
