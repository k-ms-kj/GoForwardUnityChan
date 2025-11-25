using UnityEngine;
using UnityEngine.InputSystem;

public class UnityChanController : MonoBehaviour
{
    //アニメーション制御用コンポーネント
    Animator animator;
    //地面の位置
    private readonly float groundLevel = -3.0f;
    //移動用
    Rigidbody2D rigid2D;
    //上向き速度の減衰
    private readonly float dump = 0.8f;
    //ジャンプ初速
    private readonly float jumpVelocity = 20.0f;
    //ゲームオーバーになる位置
    private readonly float deadLine = -9.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //アニメーターのコンポーネントを取得
        animator = GetComponent<Animator>();
        //Rigidbody2Dコンポーネントを取得
        rigid2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //走行アニメーション再生用のパラメーター
        animator.SetFloat("Horizontal", 1.0f);
        //接地判定
        bool isGround = transform.position.y <= groundLevel;
        animator.SetBool("isGround", isGround);
        //ジャンプ時は音量０、接地で１
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null) audio.volume = isGround ? 1.0f : 0.0f;
        
        //接地中のクリックでジャンプ
        if (Mouse.current?.leftButton.isPressed == true && isGround)
        {
            rigid2D.linearVelocity = new Vector2(0.0f, jumpVelocity);
        }
        //クリックをやめたら上向き速度を減衰
        if (Mouse.current?.leftButton.isPressed != true)
        {
            if (rigid2D.linearVelocityY > 0.0f)
            {
                rigid2D.linearVelocity *= dump;
            }
        }

        //デッドラインを超えたらゲームオーバー
        if (transform.position.x < deadLine)
        {
            GameObject.Find("Canvas").GetComponent<UIController>().GameOver();
            Destroy(gameObject);
        }
    }
}
