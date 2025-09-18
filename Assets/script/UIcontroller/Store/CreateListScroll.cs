using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CreateListScroll : MonoBehaviour
{
    public Scrollbar scrollbar;
    public RectTransform CreateList;
    public Transform CheckLeft;
    public Transform CheckRight;
    float CheckLeft_x;
    float CheckRight_x;
    float step;
    // Start is called before the first frame update
    void Start()
    {
        CheckLeft_x = CheckLeft.position.x;
        CheckRight_x = CheckRight.position.x;
        step = 580 / (CreateList.rect.width -1920);
    }

    // Update is called once per frame
    void Update()
    {
        ValueChange();
    }
    public void ValueChange()
    {
        float Selcet_x = StoreButtonController.LastSelected.transform.position.x;
        if (Selcet_x > CheckRight_x)
        {
            scrollbar.value += step ;
        }
        if (Selcet_x < CheckLeft_x)
        {
            scrollbar.value -= step ;
        }
    }
}
