//Todos los estados tendrán lo de aquí

public interface IState
{
    void Execute(currentState Game);
    void Enter(currentState Game);
    void Exit(CurrentState Game);
}