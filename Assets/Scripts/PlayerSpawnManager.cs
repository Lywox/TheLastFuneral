using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Approves connections and spawns players at designated spawn points.
/// </summary>
[DefaultExecutionOrder(-10)]
public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;

    private readonly System.Collections.Generic.Dictionary<ulong,int> seats = new();

    private void Start()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
        NetworkManager.Singleton.ConnectionApprovalCallback += OnApprove;
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += ReleaseSeat;
        NetworkManager.Singleton.OnServerStopped += OnServerStopped;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.ConnectionApprovalCallback -= OnApprove;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= ReleaseSeat;
        NetworkManager.Singleton.OnServerStopped -= OnServerStopped;
    }

    // Approve up to 4 players; tell NGO we handle spawning ourselves.
    private void OnApprove(NetworkManager.ConnectionApprovalRequest req, NetworkManager.ConnectionApprovalResponse res)
    {
        int seat=0;
        while(seats.ContainsValue(seat)) seat++;
        if(Funeral.Instance && GameManager.Instance && GameManager.Instance.CurrentState.Value==GameState.Playing && !Funeral.Instance.LobbyOpen){
            res.Approved=false; res.CreatePlayerObject=false; res.Reason="Shift underway. Wait for the lobby."; return;
        }
        res.Approved=seat<_spawnPoints.Length;
        if(res.Approved) seats[req.ClientNetworkId]=seat;
        else res.Reason="All four positions are filled.";
        res.CreatePlayerObject = false;
    }

    // Runs on server only — instantiate the player at the next available spawn point.
    private void OnClientConnected(ulong clientId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (!seats.TryGetValue(clientId,out int spawnIndex)) return;

        
        Transform spawn = _spawnPoints[spawnIndex];
        var prefab = NetworkManager.Singleton.NetworkConfig.PlayerPrefab;
        if (prefab == null) { Debug.LogError("[SpawnManager] PlayerPrefab is null on NetworkConfig!"); return; }

        var go = Instantiate(prefab, spawn.position, spawn.rotation);
        var no = go.GetComponent<NetworkObject>();
        if (no == null) { Debug.LogError("[SpawnManager] Player prefab has no NetworkObject!"); return; }

        no.SpawnAsPlayerObject(clientId, destroyWithScene: true);

        var colour = go.GetComponent<PlayerColour>();
        if (colour != null) colour.PlayerIndex.Value = spawnIndex;
    }

    // Reset the index when the session ends so the next host starts fresh.
    private void ReleaseSeat(ulong id) => seats.Remove(id);
    private void OnServerStopped(bool _) => seats.Clear();
}

