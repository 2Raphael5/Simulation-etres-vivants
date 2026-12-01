/*
 * Description: Fichier contenant la classe qui gère les états de la simulation
 */
namespace Class
{
    public static class GameStateManager
    {
        public static GameState CurrentState { get; private set; }
        public static void ChangeState(GameState newState)
        {
            CurrentState = newState;
        }
        public static bool Is(GameState state)
        {
            return CurrentState == state;
        }
    }
}
