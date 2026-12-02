/*
 * Description: Fichier contenant la classe qui gère les états de la simulation
 */
namespace Class
{
    public static class GameStateManager
    {
        public static GameState CurrentState { get; private set; }
        /// <summary>
        /// Change l'état actuel de la simulation
        /// </summary>
        /// <param name="newState"></param>
        public static void ChangeState(GameState newState)
        {
            CurrentState = newState;
        }
    }
}
