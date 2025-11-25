using UnityEngine;

public class CubeController : MonoBehaviour
{
    //キューブの移動速度
    private float speed = -12.0f;
    //消滅位置
    private float deadLine = -10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        //キューブを移動させる
        transform.Translate(this.speed * Time.deltaTime, 0, 0);
        //画面外に出たら破棄する
        if (transform.position.x < this.deadLine)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "CubeTag" ||
            collision.transform.tag == "GroundTag")
        {
            //キューブが地面と接地、キューブと重なる時に音を鳴らす
            AudioSource audio = GetComponent<AudioSource>();
            audio.Play();
        }
    }
}
