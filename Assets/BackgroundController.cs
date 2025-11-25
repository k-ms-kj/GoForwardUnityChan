using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    //スクロール速度
    private float scrollSpeed = -1.0f;
    //背景終了位置
    private float deadLine = -16.0f;
    //背景開始位置
    private float startLine = 15.8f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //背景を移動する
        transform.Translate(this.scrollSpeed * Time.deltaTime, 0.0f, 0.0f);
        //画面外に出たら、画面右端に移動する
        if (transform.position.x < this.deadLine)
        {
            transform.position = new Vector2(this.startLine, 0.0f);
        }
    }
}
