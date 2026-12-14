using Unity.AppUI.UI;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //LA UI DE OBJECTOS
    public GameObject uIObjects;
    //LA UI PRINCIPAL
    
    public GameObject uIPrincipal;
    //LOS OBJETOS PARA INSTANCIAR
    [SerializeField]
    GameObject objectA;
    [SerializeField]
    GameObject objectB;
    [SerializeField]
    GameObject objectC;
    [SerializeField]
    GameObject objectD;
    //PUNTO DONDE APARECE OBJETOS AL CREARSE
    [SerializeField]
    GameObject puntoSpawn;
    [SerializeField]
    GameObject paleta;
    [SerializeField]
    Material red;
    //Estado actual
    IState currentStatus;
    
    void Start()
    {
        //PonerPantallaPrincipal
        ChangeState(new StateNeutral());
        uIPrincipal.SetActive(true);
        uIObjects.SetActive(false);
        paleta.SetActive(true);
        Debug.Log("cambia de estado");
    }

    void Update()
    {
        if ( currentStatus != null)
        {
            //Si estamos en un estado este se ejecuta
            currentStatus.Update(this);
        }
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Impacto en" + hit.collider.name);
            }
        }

    }
    public void ChangeState(IState newState)
    {
       
        if (currentStatus != null)
        {
            //Si estamos en un estado este se sale
            currentStatus.Exit(this);
        }
        //Pasamos a un nuevo estado
        currentStatus = newState;
        //Entra al nuevo estado
        currentStatus.Enter(this);
    }

    //Cuando clikeas va a rotate con el onclick
    public void SetRotateState()
    {
        ChangeState(new Rotate());
    }
    //Cuando clikeas va a create con el onclick
    public void SetCreateState()
    {
        ChangeState(new CreateObject());
    }
    //Cuando clikeas va a move con el onclick
    public void SetMoveState()
    {
        ChangeState(new Move());
    }
    //Cuando clikeas va a eliminate con el onclick
    public void SetEliminateState()
    {
        ChangeState(new Eliminate());
    }
    public void SetPersonalizeState()
    {
        ChangeState(new StatePersonalize());
    }

    public void SpawnObjectA()
    {
        Instantiate(objectA,puntoSpawn.transform.position,puntoSpawn.transform.rotation); 
    }
  
    public void SpawnObjectB()
    {
        Instantiate(objectB, puntoSpawn.transform.position, puntoSpawn.transform.rotation);
    }
   
    public void SpawnObjectC()
    {
        Instantiate(objectC, puntoSpawn.transform.position, puntoSpawn.transform.rotation);
    }
    
    public void SpawnObjectD()
    {
        Instantiate(objectD, puntoSpawn.transform.position, puntoSpawn.transform.rotation);
    }

    public void ChangeRed()
    {

    }
}
