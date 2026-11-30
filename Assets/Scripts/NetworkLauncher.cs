
/*================================================================================*\
| Daniel Diaz Romero                                      | November 29th, 2026    |
|                                                                                  |
| NetworkLauncher.cs | Class that manages the connection to Photon Cloud.         |
|                                                                                  |
\*================================================================================*/

using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class NetworkLauncher : MonoBehaviourPunCallbacks
{
    [Header("Network Settings")]
    public string gameVersion = "1.0";

    [Header("Connection Status")]
    public bool connectOnStart = true;

    /*--<summary>-----------------------------------------------------------------*\
    | Initializes the Photon connection when the game starts.                      |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    void Start()
    {
        if (connectOnStart)
        {
            ConnectToPhoton();
        }
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Connects the client to Photon Cloud using the configured settings.           |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public void ConnectToPhoton()
    {
        if (PhotonNetwork.IsConnected)
        {
            Debug.Log("[Photon] Already connected to Photon Cloud.");
            return;
        }

        PhotonNetwork.GameVersion = gameVersion;

        Debug.Log("[Photon] Connecting to Photon Cloud...");

        PhotonNetwork.ConnectUsingSettings();
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client successfully connects to Photon Master Server.        |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnConnectedToMaster()
    {
        Debug.Log(
            "[Photon] Successfully connected to Photon Cloud.");

        Debug.Log(
            "[Photon] Local User: " +
            PhotonNetwork.LocalPlayer.UserId);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client disconnects from Photon Cloud.                        |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning(
            "[Photon] Disconnected from Photon Cloud: " + cause);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the connection attempt fails.                                    |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnJoinRoomFailed(
        short returnCode,
        string message)
    {
        Debug.LogError(
            "[Photon] Join Room Failed: " + message);
    }

    /*--<summary>-----------------------------------------------------------------*\
    | Called when the client successfully joins the Photon Lobby.                  |
    |                                                                              |
    \*----------------------------------------------------------------------------*/
    public override void OnJoinedLobby()
    {
        Debug.Log(
            "[Photon] Successfully joined the Lobby.");
    }
}
