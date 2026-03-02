using UnityEngine;

namespace BattleRoyale.Foundation
{
    public enum MatchState
    {
        Lobby,
        Match,
        Results
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private MatchState initialState = MatchState.Lobby;
        public MatchState CurrentState { get; private set; }

        public event System.Action<MatchState> OnStateChanged;

        private void Start()
        {
            SetState(initialState);
        }

        public void SetState(MatchState newState)
        {
            if (CurrentState == newState) return;
            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }

        public void StartMatch() => SetState(MatchState.Match);
        public void EndMatch() => SetState(MatchState.Results);
        public void ReturnToLobby() => SetState(MatchState.Lobby);
    }
}
