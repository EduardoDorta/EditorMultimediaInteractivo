using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class GameManager : MonoBehaviour
{
    //Estado actual
    private IState currentStatus;
    
    void Start()
    {
        ChangeState();
    }

    // Update is called once per frame
    void Update()
    {
        if ( currentStatus != null)
        {
            //Si estamos en un estado este se ejecuta
            currentStatus.Execute(this);
        }
    }
    public void ChangeState()
    {
       
        if (currentStatus != null)
        {
            //Si estamos en un estado este se sale
            currentStatus.Exit.(this);
        }
        //Pasamos a un nuevo estado
        currentStatus = newState;
        //Entra al nuevo estado
        currentStatus.Enter.(this);
    }
}
