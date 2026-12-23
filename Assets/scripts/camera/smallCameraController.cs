using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
public class smallCameraController : MonoBehaviour
// , IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool clickTab = false; //getAxis模擬 buttonDown
    public GameObject smallMap;
    public Camera smallMapCam;
    public int changeSize;

    Vector3 smallMapCam_pos;
    Vector3 smallMap_touchPos;
    public float moveSmallMapSpeed;


    void Update()
    {
        //
        changeSmallMap_status();
        changeSmallMap_size();
        changeSmallMapCamera_pos();

    }


    void changeSmallMap_status()
    {
        if (Input.GetAxisRaw("openMap") != 0)
        {
            if (clickTab == false)
            {
                clickTab = true;
                smallMap.SetActive(!smallMap.activeSelf);
            }
        }
        if (Input.GetAxisRaw("openMap") == 0)
        {
            clickTab = false;
        }
    }

    void changeSmallMap_size()
    {
        // Vector3 mapSize = smallMap.transform.GetChild(0).localScale;
        if ((Input.GetAxisRaw("Mouse ScrollWheel") != 0) && (smallMap.activeSelf))
        {
            smallMapCam.orthographicSize +=
                Input.GetAxisRaw("Mouse ScrollWheel") * changeSize * Time.deltaTime * -1;
            if (smallMapCam.orthographicSize < 10)
            {
                smallMapCam.orthographicSize = 10;
            }
            // smallMap.transform.GetChild(0).localScale = new Vector3(
            //     mapSize.x
            //         + Input.GetAxisRaw("Mouse ScrollWheel")
            //             * changeSize
            //             * Time.deltaTime
            //             * mapSize.x,
            //     mapSize.y
            //         + Input.GetAxisRaw("Mouse ScrollWheel")
            //             * changeSize
            //             * Time.deltaTime
            //             * mapSize.y,
            //     0
            // );
        }
    }

    void changeSmallMapCamera_pos()
    {
        // Local Space（局部坐标）：以物体自身为坐标系。

        // World Space（世界坐标）：我们在场景中添加物体（如：Cube），他们都是以世界坐标显示在场景中的。transform.position可以获得该位置坐标。

        // Screen Space（屏幕坐标）:以像素来定义的，以屏幕的左下角为（0，0）点，右上角为（Screen.width，Screen.height），Z的位置是以相机的世界单位来衡量的。
        // 注：鼠标位置坐标属于屏幕坐标，Input.mousePosition可以获得该位置坐标，手指触摸屏幕也为屏幕坐标，Input.GetTouch(0).position可以获得单个手指触摸屏幕坐标。

        // ViewPort Space（视口坐标）:视口坐标是标准的和相对于相机的。相机的左下角为（0，0）点，右上角为（1，1）点，Z的位置是以相机的世界单位来衡量的。

        // 世界坐标→屏幕坐标：camera.WorldToScreenPoint(transform.position);这样可以将世界坐标转换为屏幕坐标。其中camera为场景中的camera对象。
        // 屏幕坐标→视口坐标：camera.ScreenToViewportPoint(Input.GetTouch(0).position);这样可以将屏幕坐标转换为视口坐标。其中camera为场景中的camera对象。
        // 视口坐标→屏幕坐标：camera.ViewportToScreenPoint();
        // 视口坐标→世界坐标：camera.ViewportToWorldPoint();

        if (smallMap.activeSelf)
        {
            if (Input.GetMouseButtonDown(0))
            {
                smallMapCam_pos = Camera.main.ScreenToWorldPoint(
                    new Vector3(Input.mousePosition.x, Input.mousePosition.y, -10)
                ); //抓滑鼠戳的地方的世界座標
                smallMap_touchPos = transform.position;
            }
            if (Input.GetMouseButton(0))
            {
                // Debug.Log(Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0)));
                if ((Input.GetAxis("Mouse X") != 0) || (Input.GetAxis("Mouse Y") != 0))
                {
                    Vector3 point = Camera.main.ScreenToWorldPoint(
                        new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0)
                    );

                    smallMapCam.transform.position =
                        smallMap_touchPos
                        - (point - smallMapCam_pos)
                            * smallMapCam.orthographicSize
                            / moveSmallMapSpeed;
                }
            }
        }
    }

    public void ResetSmallMapCamera_pos()
    {
        smallMapCam.transform.position = new Vector3(0, 0, -10);
    }



    // UI用
    // public void OnBeginDrag(PointerEventData eventData)
    // {
    //     transform.position = eventData.position;
    // }

    // public void OnDrag(PointerEventData eventData)
    // {
    //     transform.position = eventData.position;
    // }

    // public void OnEndDrag(PointerEventData eventData)
    // {
    //     transform.position = eventData.position;
    // }


}
