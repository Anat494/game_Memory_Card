using UnityEngine;
using System.Collections;


public class AddButtons : MonoBehaviour
{
    [SerializeField] private Transform puzzleField;
    [SerializeField] private GameObject btn;

    public void CreateButtons(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject button = Instantiate(btn, puzzleField, false);
            button.name = i.ToString();
        }
    }
}


//public class AddButtons : MonoBehaviour
//{
//    [SerializeField]
//    private Transform puzzleField;

//    [SerializeField]
//    private GameObject btn;

//    void Awake()
//    {
//        for (int i = 0; i < 12; i++)
//        {
//            GameObject button = Instantiate(btn);
//            button.name = "" + i;
//            button.transform.SetParent(puzzleField,false);


//        }
//    }



//}
