using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Cinemachine;

public class DontDestroy : MonoBehaviour
{
    public CinemachineVirtualCamera cinemachineVirtualCamera;
    public static DontDestroy instance;
    public static bool ChangePlayerPosition; //是否要固定角色起始位置

    private void Awake()
    {
        cinemachineVirtualCamera.m_Lens.OrthographicSize = 7;
        ChangePlayerPosition = false;
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }
    private void Update()
    {
        if (LordingBar.NextScene == 1)
        {
            SceneManager.MoveGameObjectToScene(instance.gameObject, SceneManager.GetActiveScene());
        }
        if (SceneManager.GetActiveScene().buildIndex == 9)
        {
            gura.canmoving = true;
            gura.canjumping = true;
            gura.canattacking = true;
            cinemachineVirtualCamera.m_Lens.OrthographicSize = 10;
            SceneManager.MoveGameObjectToScene(instance.gameObject, SceneManager.GetActiveScene());
        }
        if (ChangePlayerPosition)
        {
            instance.gameObject.transform.GetChild(0).transform.position = new Vector3(-12, -2, transform.position.z); //固定角色起始位置(Position)
            instance.gameObject.transform.GetChild(0).transform.localScale = new Vector3(1,1,1); //固定角色起始面對方向
            instance.gameObject.transform.GetChild(0).GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static; //固定角色起始位置(重力)
        }
        if (!ChangePlayerPosition)
        {
            instance.gameObject.transform.GetChild(0).GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic; //關卡載入完成時恢復重力
        }
    }
}
