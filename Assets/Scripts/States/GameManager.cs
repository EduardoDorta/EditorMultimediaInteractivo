using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject UIPrincipal;
    //Estado actual
    IState currentStatus;
    
    void Start()
    {
        //PonerPantallaPrincipal
        ChangeState(new StateNeutral());
        UIPrincipal.SetActive(true);
    }

    void Update()
    {
        if ( currentStatus != null)
        {
            //Si estamos en un estado este se ejecuta
            currentStatus.Update(this);
        }
       Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
       RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
           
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
}
