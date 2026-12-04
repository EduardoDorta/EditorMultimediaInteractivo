using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Estado actual
    IState currentStatus;
    
    void Start()
    {
        //PonerPantallaPrincipal (no crear objeto)
        ChangeState(new CreateObject());
    }

    void Update()
    {
        if ( currentStatus != null)
        {
            //Si estamos en un estado este se ejecuta
            currentStatus.Execute(this);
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
