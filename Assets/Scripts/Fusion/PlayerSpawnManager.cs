using Fusion;
using Fusion.Sockets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PlayerSpawnerManager : SimulationBehaviour, IPlayerJoined, IPlayerLeft
{
    [SerializeField] private DataScriptable _data;
    [SerializeField] private Texture2D[] _texture;
    [SerializeField] private NetworkObject _playerObject;

    public Vector3[] spawnPos;
    public bool isElderPlayer = false;

    private ReliableKey key = new ReliableKey();

    public void PlayerJoined(PlayerRef player)
    {
        if (Runner.LocalPlayer == player)
        {
            //ç≈èâÇæÇ¡ÇΩÇÁÇªÇÃÇ‹Ç‹ÉXÉ|Å[Éì
            //êÊãqÇ™Ç¢ÇΩÇÁêÊãqëSàıÇìoò^ÇµÇ»Ç¢Ç∆Ç¢ÇØÇ»Ç¢ÇΩÇﬂÅAë“ã@
            if (Runner.SessionInfo.PlayerCount == 1 )
                SpawnPlayer();
        }
        else if (isElderPlayer)
        {
            if (_data.imageIndex == 0)
            {
                key = ReliableKey.FromInts(PlayerRegister.GetPlayer(Runner.LocalPlayer).Index, 1, 0, 0);
                Runner.SendReliableDataToPlayer(player, key, new byte[2] { 0, 1 });
            }
            else
            {
                key = ReliableKey.FromInts(PlayerRegister.GetPlayer(Runner.LocalPlayer).Index, 0, 0, 0);
                Runner.SendReliableDataToPlayer(player, key, _data.playerImageData);
            }
        }
    }

    public void SpawnPlayer()
    {
        isElderPlayer=true;
        var plObject = Runner.Spawn(_playerObject).GetComponent<PlayerObject>();

        if (_data.imageIndex == 0)
        {
            GetComponent<FusionLobbyManager>().SetCommonPlayerImage(plObject.Index);
            key = ReliableKey.FromInts(PlayerRegister.GetPlayer(Runner.LocalPlayer).Index, 1, 0, 0);
            foreach (var player in PlayerRegister.Instance.ObjectByRef)
            {
                if (player.Value.Ref == Runner.LocalPlayer)
                    continue;
                Runner.SendReliableDataToPlayer(player.Value.Ref, key, new byte[2] {0, 1});
            }
        }
        else
        {
            GetComponent<FusionLobbyManager>().SetPlayerImage(plObject.Index, _data.playerImageData);
            key = ReliableKey.FromInts(PlayerRegister.GetPlayer(Runner.LocalPlayer).Index, 0, 0, 0);
            foreach (var player in PlayerRegister.Instance.ObjectByRef)
            {
                if (player.Value.Ref == Runner.LocalPlayer)
                    continue;
                Runner.SendReliableDataToPlayer(player.Value.Ref, key, _data.playerImageData);
            }
        }
    }

    public void PlayerLeft(PlayerRef player)
    {
        bool canDespawn = (Runner.Topology == Topologies.ClientServer && Runner.IsServer) ||
            (Runner.Topology == Topologies.Shared && Runner.IsSharedModeMasterClient);

        if (canDespawn && player == Runner.LocalPlayer)
        {
            PlayerObject leavingPlayer = PlayerRegister.GetPlayer(player);
            Runner.Despawn(leavingPlayer.Object);
        }
    }
}
