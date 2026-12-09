//Todos los estados tendrán lo de aquí

using System;
using System.Runtime.CompilerServices;

public interface IState
{
    void Enter(GameManager Game);
    void Update(GameManager Game);
    void Exit(GameManager Game);
}