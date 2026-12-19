using UnityEngine;

public class Player : MonoBehaviour
{
    //移動ベクトル
    private Vector3 vector_ = new Vector3(0.0f, 0.0f, 0.0f);
　　//移動量  
    private float scaler_ = 0.1f;
    //各速度
    private const float angularVelocity_ = 3.0f;
    //現在の角度
    private float rotate_ = 0.0f;
    // Update is called once per frame
    void Update()
    {
        //角度を更新する
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rotate_ = angularVelocity_;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            rotate_ = -angularVelocity_;
        }
        //角度をラジアンに変換
        float radian = rotate_ * Mathf.Deg2Rad;

        //三角関数からxとyの移動量を計算して移動ベクトルを作成
        vector_.x = Mathf.Cos(radian);
        vector_.y = Mathf.Sin(radian);
        //移動ベクトルの計算量を計算する
        vector_ = vector_ * scaler_;
        //移動判定
        vector_.z = 0;
        //Wで前進
        if (Input.GetKey(KeyCode.W))
        {
            vector_.z = scaler_;
        }
        //Sで後退
        else if (Input.GetKey(KeyCode.S))
        {
            vector_.z = -scaler_;
        }
        //移動先の座標取得
        var pos = transform.position;

        pos.z += vector_.z;

        transform.position = pos;
    }
}
