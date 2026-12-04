//Todos los estados tendrán lo de aquí

using System;
using System.Runtime.CompilerServices;

public interface IState
{
    void Execute(GameManager Game);
    void Enter(GameManager Game);
    void Exit(GameManager Game);
}