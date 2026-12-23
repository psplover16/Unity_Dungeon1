using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class roomGenerate : MonoBehaviour
{
    public static roomGenerate instance;

    public enum Dirction
    {
        top,
        down,
        left,
        right
    }

    public Dirction dir;
    public float Xdistance; //19.2 10.8
    public float Ydistance;

    public Transform basicTrans;

    public GameObject basicRoom;
    public GameObject bossRoom;
    public LayerMask lair;
    public List<room> rooms;
    public int roomNum;
    public Color startRoomColor,
        endRoomColor;
    public GameObject endroom;

    // 以下， 不額外添加房間的情況下，找到最後一間房間
    public int maxStep; //最遠房間的數字
    public List<GameObject> farRooms = new List<GameObject>(); //最遠房間
    public List<GameObject> lessfarRooms = new List<GameObject>(); //次遠房間
    public List<GameObject> oneWayRooms = new List<GameObject>(); //只有一門的房間

    public WallType walltype;
    public bool isDone;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        StartCoroutine(instantiateRoom());



    }

    IEnumerator instantiateRoom()
    {
        endroom = basicRoom;
        for (int i = 0; i < roomNum; i++)
        {
            // 先生成，在移動位置，若位置上有其他點，位置再移動
            GameObject tempObj = Instantiate(basicRoom, basicTrans.position, Quaternion.identity); //Quaternion.identity 無旋轉)
            // 
            int _enemyCount = Random.Range(1, GameManager.instance.MapLV + 1);
            tempObj.GetComponent<enemyGenerate>().enemyCount = _enemyCount; //生成的敵人數量，
            // 
            tempObj.transform.SetParent(transform);
            rooms.Add(tempObj.GetComponent<room>());
            tempObj.name = i.ToString();
            // tempObj.layer = lair;
            changePos();
        }
        // 第一間房，背後有門>>通往其他場景

        rooms[0].gameObject.GetComponent<SpriteRenderer>().color = startRoomColor;
        // 最後一道門，旁邊生成房間，該房間單扇門
        FindEndRoom();
        endroom.GetComponent<SpriteRenderer>().color = endRoomColor;
        // bossRoom
        yield return null;
        instantiateBossRoom(); //假的王門,實際要傳送

        foreach (var room in rooms)
        {
            setupRoom(room, room.transform.position);
            // if (room.transform.position.sqrMagnitude > endroom.transform.position.sqrMagnitude)
            // {
            //     endroom = room.gameObject;
            // }
        }
        isDone = true;
        // yield return null;


    }

    private void Update()
    {
        // if (Input.anyKeyDown)
        // {
        //     SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        // }
    }

    public void changePos()
    {
        do
        {
            dir = (Dirction)Random.Range(0, 4);
            switch (dir)
            {
                case Dirction.top:
                    basicTrans.position += new Vector3(0, Ydistance, 0);
                    break;
                case Dirction.down:
                    basicTrans.position += new Vector3(0, -Ydistance, 0);
                    break;
                case Dirction.left:
                    basicTrans.position += new Vector3(-Xdistance, 0, 0);
                    break;
                case Dirction.right:
                    basicTrans.position += new Vector3(Xdistance, 0, 0);
                    break;
            }
        } while (Physics2D.OverlapCircle(basicTrans.position, 0.2f, lair));
    }

    // private void OnDrawGizmos()
    // {
    //     Gizmos.color = Color.yellow;
    //     Gizmos.DrawSphere(basicTrans.position, 0.2f);
    // }
    public void setupRoom(room newroom, Vector3 roomPos)
    {
        // 生門
        newroom.roomup = Physics2D.OverlapCircle(
            roomPos + new Vector3(0, Ydistance, 0),
            0.2f,
            lair
        );
        newroom.roomdown = Physics2D.OverlapCircle(
            roomPos + new Vector3(0, -Ydistance, 0),
            0.2f,
            lair
        );
        newroom.roomleft = Physics2D.OverlapCircle(
            roomPos + new Vector3(-Xdistance, 0, 0),
            0.2f,
            lair
        );
        newroom.roomright = Physics2D.OverlapCircle(
            roomPos + new Vector3(Xdistance, 0, 0),
            0.2f,
            lair
        );
        room _room = newroom.GetComponent<room>();
        _room.doorup.SetActive(newroom.roomup);
        _room.doordown.SetActive(newroom.roomdown);
        _room.doorleft.SetActive(newroom.roomleft);
        _room.doorright.SetActive(newroom.roomright);


        newroom.updatRoom();
        // 生牆
        switch (newroom.doorCount)
        {
            case 1:
                if (newroom.roomup)
                {
                    GameObject tempWall = Instantiate(
                        walltype.singleUp,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }

                if (newroom.roomdown)
                {
                    GameObject tempWall = Instantiate(
                        walltype.singleBottm,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomleft)
                {
                    GameObject tempWall = Instantiate(
                        walltype.singleLeft,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.singleRight,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }

                break;
            case 2:
                if (newroom.roomleft && newroom.roomup)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleLU,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomleft && newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleLR,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomleft && newroom.roomdown)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleLB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomup && newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleUR,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomup && newroom.roomdown)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleUB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomright && newroom.roomdown)
                {
                    GameObject tempWall = Instantiate(
                        walltype.doubleRB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                break;
            case 3:
                if (newroom.roomleft && newroom.roomup && newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.tripleLUR,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomleft && newroom.roomdown && newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.tripleLRB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomup && newroom.roomdown && newroom.roomright)
                {
                    GameObject tempWall = Instantiate(
                        walltype.tripleURB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                if (newroom.roomup && newroom.roomdown && newroom.roomleft)
                {
                    GameObject tempWall = Instantiate(
                        walltype.tripleLUB,
                        roomPos,
                        Quaternion.identity
                    );
                    tempWall.transform.SetParent(transform);
                }
                break;

            case 4:
                GameObject tempWall2 = Instantiate(
                    walltype.fourDoors,
                    roomPos,
                    Quaternion.identity
                );
                tempWall2.transform.SetParent(transform);
                break;
        }
    }

    public void FindEndRoom()
    {
        // 不額外添加房間的情況下，找到最後一間房間

        // 獲得最大數值
        for (int i = 0; i < rooms.Count; i++)
        {
            if (rooms[i].stepToStart > maxStep)
            {
                maxStep = rooms[i].stepToStart;
            }
        }
        // 獲得最大數值的房間 與 次大數值的房間
        foreach (var room in rooms)
        {
            if (room.stepToStart == maxStep)
            {
                farRooms.Add(room.gameObject);
            }
            if (room.stepToStart == (maxStep - 1))
            {
                lessfarRooms.Add(room.gameObject);
            }
        }

        // (最遠距離 及 次遠距離) 且 單向出口
        for (int i = 0; i < farRooms.Count; i++)
        {
            if (farRooms[i].GetComponent<room>().doorCount == 1)
            {
                oneWayRooms.Add(farRooms[i]);
            }
        }

        for (int i = 0; i < lessfarRooms.Count; i++)
        {
            if (lessfarRooms[i].GetComponent<room>().doorCount == 1)
            {
                oneWayRooms.Add(lessfarRooms[i]);
            }
        }

        if (oneWayRooms.Count != 0)
        {
            endroom = oneWayRooms[Random.Range(0, oneWayRooms.Count)];
        }
        else
        {
            // 若沒單向出口房間
            endroom = farRooms[Random.Range(0, farRooms.Count)];
        }
    }

    void instantiateBossRoom()
    {
        GameObject tempObj = Instantiate(bossRoom, basicTrans.position, Quaternion.identity);
        tempObj.GetComponent<room>().bossRoom = true;
        tempObj.transform.SetParent(transform);
        rooms.Add(tempObj.GetComponent<room>());
        tempObj.name = "BossRoom";
    }
}

[System.Serializable]
public class WallType
{
    public GameObject singleLeft,
        singleRight,
        singleUp,
        singleBottm,
        doubleLU,
        doubleLR,
        doubleLB,
        doubleUR,
        doubleUB,
        doubleRB,
        tripleLUR,
        tripleLUB,
        tripleURB,
        tripleLRB,
        fourDoors;
}
