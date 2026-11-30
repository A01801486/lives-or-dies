
/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| PlayerSelectionManager.cs | Class that manages the player selection before      |
| starting the game.                                                               |
|                                                                                  |
\*================================================================================*/

using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayerSelectionManager : MonoBehaviourPunCallbacks
{
    public enum PlayerId
    {
        None = -1,
        Player1 = 0,
        Player2 = 1
    }

    [Header("UI Panels")]
    public GameObject playerSelectionPanel;
    public GameObject gamePanel;

    [Header("Selected Player")]
    public PlayerId selectedPlayer = PlayerId.None;

    public bool HasSelectedPlayer { get; private set; } = false;

    private const string PlayerRoleKey = "PlayerRole";

    private const int Player1Slot = 1;
    private const int Player2Slot = 2;

    private bool isLeavingRoom = false;

    /*--<summary>-----------------------------------------------------------------*\
    | Initializes the player selection screen.                                     |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    void Awake()
    {
        HasSelectedPlayer = false;
        selectedPlayer = PlayerId.None;

        isLeavingRoom = false;

        if (playerSelectionPanel != null)
            playerSelectionPanel.SetActive(true);

        if (gamePanel != null)
            gamePanel.SetActive(false);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Checks the current room when the scene starts.                               |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    void Start()
    {
        if (PhotonNetwork.InRoom)
        {
            AssignPlayerRoles();
            RefreshGameState();
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Assigns the local player role when joining a Photon room.                    |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnJoinedRoom()
    {
        Debug.Log("[PlayerSelection] Joined room.");

        isLeavingRoom = false;

        AssignPlayerRoles();
        RefreshGameState();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates player assignments when another player joins the room.               |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log(
            "[PlayerSelection] Player entered: " +
            newPlayer.ActorNumber);

        AssignPlayerRoles();
        RefreshGameState();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates the local player assignment when custom properties change.           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnPlayerPropertiesUpdate(
        Player targetPlayer,
        Hashtable changedProps)
    {
        if (changedProps.ContainsKey(PlayerRoleKey))
        {
            RefreshGameState();
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Reassigns available roles if the Master Client changes.                       |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        Debug.Log(
            "[PlayerSelection] New Master Client: " +
            newMasterClient.ActorNumber);

        AssignPlayerRoles();
        RefreshGameState();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Assigns Player 1 and Player 2 using Photon actor numbers.                     |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void AssignPlayerRoles()
    {
        if (!PhotonNetwork.InRoom || !PhotonNetwork.IsMasterClient)
            return;

        foreach (Player player in PhotonNetwork.PlayerList)
        {
            int assignedSlot = -1;

            // The first actor entering the room becomes Player 1.
            if (player.ActorNumber == 1)
                assignedSlot = Player1Slot;

            // The second actor entering the room becomes Player 2.
            else if (player.ActorNumber == 2)
                assignedSlot = Player2Slot;

            if (assignedSlot == -1)
            {
                Debug.LogWarning(
                    "[PlayerSelection] Unsupported actor: " +
                    player.ActorNumber);

                continue;
            }

            // Preserve an existing valid assignment.
            if (player.CustomProperties.TryGetValue(
                PlayerRoleKey, out object currentRole))
            {
                if (currentRole is int existingRole &&
                    existingRole == assignedSlot)
                {
                    continue;
                }
            }

            Hashtable properties = new Hashtable
            {
                { PlayerRoleKey, assignedSlot }
            };

            player.SetCustomProperties(properties);

            Debug.Log(
                "[PlayerSelection] Assigned Player " +
                assignedSlot + " to Actor " +
                player.ActorNumber);
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Reads the local player role and updates the game interface.                  |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void RefreshGameState()
    {
        HasSelectedPlayer = false;
        selectedPlayer = PlayerId.None;

        if (PhotonNetwork.InRoom)
        {
            if (PhotonNetwork.LocalPlayer.CustomProperties.TryGetValue(
                PlayerRoleKey, out object roleValue))
            {
                if (roleValue is int role)
                {
                    if (role == Player1Slot)
                    {
                        selectedPlayer = PlayerId.Player1;
                        HasSelectedPlayer = true;
                    }
                    else if (role == Player2Slot)
                    {
                        selectedPlayer = PlayerId.Player2;
                        HasSelectedPlayer = true;
                    }
                }
            }
        }

        if (playerSelectionPanel != null)
            playerSelectionPanel.SetActive(!HasSelectedPlayer);

        if (gamePanel != null)
            gamePanel.SetActive(HasSelectedPlayer);

        if (HasSelectedPlayer)
        {
            Debug.Log(
                "[PlayerSelection] Local role: " +
                selectedPlayer);
        }
        else
        {
            Debug.Log(
                "[PlayerSelection] Waiting for player assignment...");
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Closes the session when another player leaves the room.                     |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.LogWarning(
            "[PlayerSelection] Player " +
            otherPlayer.ActorNumber +
            " left the room. Closing session.");

        LeaveSession();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Leaves the current room and closes the local player session.                |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void LeaveSession()
    {
        if (isLeavingRoom)
            return;

        if (!PhotonNetwork.InRoom)
            return;

        isLeavingRoom = true;

        HasSelectedPlayer = false;
        selectedPlayer = PlayerId.None;

        Debug.Log("[PlayerSelection] Leaving current session...");

        PhotonNetwork.LeaveRoom();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Resets the local player assignment after leaving the room.                  |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnLeftRoom()
    {
        HasSelectedPlayer = false;
        selectedPlayer = PlayerId.None;

        isLeavingRoom = false;

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (playerSelectionPanel != null)
            playerSelectionPanel.SetActive(true);

        Debug.Log(
            "[PlayerSelection] Player left the room. Assignment reset.");
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Resets the player assignment when Photon disconnects.                       |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnDisconnected(DisconnectCause cause)
    {
        HasSelectedPlayer = false;
        selectedPlayer = PlayerId.None;

        isLeavingRoom = false;

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (playerSelectionPanel != null)
            playerSelectionPanel.SetActive(true);

        Debug.LogWarning(
            "[PlayerSelection] Disconnected: " + cause);
    }
}
