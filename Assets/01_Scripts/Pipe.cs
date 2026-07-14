using System;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    public bool enableMove; // 이 파이프를 움직이게 할 것인가? (true/false)
    public float moveSpeed; // 파이프의 이동속도 값
    public float destroyXPosition;  // 파이프가 이 값 이상으로 X를 넘어가면 파괴함.

    private void Update()
    {
        if (enableMove) 
        {
            // 유니티에서 오브젝트를 이동시키는 대표적인 3가지
            // 1. Rigidbody.AddForce()
            // 2. Transform.Translate()
            
            // 방향값 x 크기값 = 벡터
            // Vector3.left = (-1, 0, 0)
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);

            if (transform.position.x < destroyXPosition)
            {
                Destroy(gameObject);
            }
        }
    }
}
