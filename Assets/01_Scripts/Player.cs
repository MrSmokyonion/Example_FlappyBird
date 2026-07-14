using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    // 점프할 때, 점프할 힘의 량
    public float jumpPower;
    // Rigidbody 컴포넌트를 사용하기 위해서 만든 변수.
    public Rigidbody2D rigidBody2D;
    
    
    
    //InputSystem 기능을 담당하는 변수.
    private InputSystem_Actions _inputSystemActions;

    private void Start()
    {
        //새로운 InputSystem 객체를 만듬.
        _inputSystemActions = new InputSystem_Actions();
        
        //InputSystem 의 Player 레이어의 Jump 신호를 눌렀을 때, Jump() 함수를 실행하도록 등록.
        _inputSystemActions.Player.Jump.performed += Jump;
        
        //InputSystem 객체를 활성화해서 입력을 감지하기 시작!
        _inputSystemActions.Enable();
    }

    //점프를 했을 때 실행할 코드.
    public void Jump(InputAction.CallbackContext context)
    {
        Debug.Log("점프!");

        rigidBody2D.linearVelocityY = 0f;
        
        //rigidBody2D.AddForce() : 특정 방향으로 힘을 준다.
        //Vector2.up * jumpPower : y+ 방향(윗방향)(0, 1)으로 jumpPower 만큼 벡터를 계산함.
        //ForceMode2D.Impulse : AddForce 가 작동할 때의 세팅값(따로 몰라도 괜찮음)
        rigidBody2D.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        switch (other.tag)
        {
            case "Deadline":
                GameManager.instance.GameOver();
                Destroy(gameObject);
                break;
            
            case "Pipe":
                GameManager.instance.GameOver();
                Destroy(gameObject);
                break;
            
            case "ScoreTrigger":
                GameManager.instance.AddScore(1);
                break;
        }
    }
}
