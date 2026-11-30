
/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| LobbyManager.cs | Class that manages the creation and joining of multiplayer     |
| rooms using Photon PUN 2.                                                        |
|                                                                                  |
\*================================================================================*/

using System.Text;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    [Header("Room Settings")]
    public byte maxPlayers = 2;
    public int roomCodeLength = 6;
    public int maxCreateRetries = 5;

    [Header("Main Menu UI")]
    public GameObject mainMenuPanel;
    public Button createRoomButton;
    public TMP_InputField roomCodeInput;
    public Button joinRoomButton;
    public TMP_Text statusText;

    [Header("Lobby UI")]
    public GameObject lobbyPanel;
    public TMP_Text roomCodeText;
    public TMP_Text playerCountText;
    public TMP_Text playersListText;
    public Button leaveRoomButton;

    private string currentRoomCode;
    private int createAttempts = 0;
    private bool isJoiningLobby = false;

    private const string CodeCharacters = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    /*--<summary>-----------------------------------------------------------------*\
    | Initializes the Lobby Manager and prepares the UI.                           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    void Start()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (lobbyPanel != null)
            lobbyPanel.SetActive(false);

        SetStatus("Connecting to Photon...");

        if (PhotonNetwork.IsConnectedAndReady)
        {
            JoinPhotonLobby();
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Joins the Photon Lobby after connecting to Photon Cloud.                     |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnConnectedToMaster()
    {
        JoinPhotonLobby();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Requests to join the default Photon Lobby.                                   |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void JoinPhotonLobby()
    {
        if (PhotonNetwork.InLobby || isJoiningLobby)
            return;

        isJoiningLobby = true;

        SetStatus("Joining Photon Lobby...");

        PhotonNetwork.JoinLobby();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client successfully joins the Photon Lobby.                  |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnJoinedLobby()
    {
        isJoiningLobby = false;

        SetStatus("Connected. Create or join a room.");

        Debug.Log("[Lobby] Successfully joined Photon Lobby.");
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Creates a private room with a randomly generated invitation code.            |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void CreateRoom()
    {
        if (!PhotonNetwork.InLobby)
        {
            SetStatus("You must be connected to the Lobby first.");
            return;
        }

        createAttempts = 0;

        TryCreateRoom();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Attempts to create a room and retries if the generated code already exists. |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void TryCreateRoom()
    {
        if (createAttempts >= maxCreateRetries)
        {
            SetStatus("Could not create a room. Please try again.");
            return;
        }

        createAttempts++;

        currentRoomCode = GenerateRoomCode();

        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = maxPlayers,
            IsVisible = false,
            IsOpen = true
        };

        SetStatus("Creating room...");

        Debug.Log("[Lobby] Creating room: " + currentRoomCode);

        PhotonNetwork.CreateRoom(currentRoomCode, roomOptions);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Generates a random alphanumeric room invitation code.                       |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private string GenerateRoomCode()
    {
        StringBuilder code = new StringBuilder();

        for (int i = 0; i < roomCodeLength; i++)
        {
            int index = Random.Range(0, CodeCharacters.Length);

            code.Append(CodeCharacters[index]);
        }

        return code.ToString();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when room creation fails. Retries with another invitation code.      |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogWarning("[Lobby] Room creation failed: " + message);

        TryCreateRoom();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Joins an existing room using the code entered by the player.                 |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void JoinRoom()
    {
        if (!PhotonNetwork.InLobby)
        {
            SetStatus("You must be connected to the Lobby first.");
            return;
        }

        if (roomCodeInput == null)
            return;

        string roomCode = roomCodeInput.text.Trim().ToUpper();

        if (roomCode.Length != roomCodeLength)
        {
            SetStatus("Enter a valid room code.");
            return;
        }

        currentRoomCode = roomCode;

        SetStatus("Joining room...");

        Debug.Log("[Lobby] Joining room: " + currentRoomCode);

        PhotonNetwork.JoinRoom(currentRoomCode);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client successfully creates or joins a room.                 |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnJoinedRoom()
    {
        currentRoomCode = PhotonNetwork.CurrentRoom.Name;

        Debug.Log("[Lobby] Joined room: " + currentRoomCode);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (lobbyPanel != null)
            lobbyPanel.SetActive(true);

        if (roomCodeText != null)
            roomCodeText.text = currentRoomCode;

        UpdateRoomInfo();

        SetStatus("Waiting for players...");
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates the number and names of players currently inside the room.           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void UpdateRoomInfo()
    {
        if (!PhotonNetwork.InRoom)
            return;

        int currentPlayers = PhotonNetwork.CurrentRoom.PlayerCount;

        if (playerCountText != null)
        {
            playerCountText.text =
                "Players: " + currentPlayers + " / " + maxPlayers;
        }

        if (playersListText != null)
        {
            StringBuilder playerList = new StringBuilder();

            foreach (Player player in PhotonNetwork.PlayerList)
            {
                playerList.Append("Player ");
                playerList.Append(player.ActorNumber);

                if (player.IsLocal)
                    playerList.Append(" (You)");

                playerList.AppendLine();
            }

            playersListText.text = playerList.ToString();
        }

        if (currentPlayers >= maxPlayers)
        {
            SetStatus("Room full. Both players are connected.");
        }
        else
        {
            SetStatus("Waiting for another player...");
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when another player successfully joins the room.                     |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("[Lobby] Player joined: " + newPlayer.ActorNumber);

        UpdateRoomInfo();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when another player leaves the room.                                 |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Debug.Log("[Lobby] Player left: " + otherPlayer.ActorNumber);

        UpdateRoomInfo();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Leaves the current room and returns to the main menu.                        |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void LeaveRoom()
    {
        if (PhotonNetwork.InRoom)
        {
            SetStatus("Leaving room...");

            PhotonNetwork.LeaveRoom();
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client successfully leaves the current room.                 |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnLeftRoom()
    {
        Debug.Log("[Lobby] Successfully left the room.");

        currentRoomCode = null;

        if (lobbyPanel != null)
            lobbyPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        SetStatus("You left the room.");
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Updates the connection status displayed in the UI.                           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
