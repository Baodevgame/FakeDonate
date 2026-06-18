using System;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class DonateClient : MonoBehaviour
{
    [Header("Connection")]
    [SerializeField] private InputField ipInput;

    [Header("Chat")]
    [SerializeField] private InputField userInput;
    [SerializeField] private InputField messageInput;

    private string serverIp;

    private const int PORT = 7777;

    private void Start()
    {
        serverIp = PlayerPrefs.GetString("SERVER_IP", "");

        if (ipInput != null)
        {
            ipInput.text = serverIp;
        }
    }

    public void Connect()
    {
        serverIp = ipInput.text.Trim();

        PlayerPrefs.SetString("SERVER_IP", serverIp);
        PlayerPrefs.Save();

        Debug.Log("Connected To: " + serverIp);
    }

    public void SendChat()
    {
        string user = userInput.text;
        string msg = messageInput.text;

        Send($"CHAT|{user}|{msg}");
    }

    // Send donate for enemy
    public void SendDonate1ForEnemy()
    {
        Send("DONATE_ENEMY_1");
    }

    public void SendDonate20ForEnemy()
    {
        Send("DONATE_ENEMY_20");
    }

    public void SendDonate100ForEnemy()
    {
        Send("DONATE_ENEMY_100");
    }

    public void SendDonate999ForEnemy()
    {
        Send("DONATE_ENEMY_999");
    }

    // Send donate for player
    public void SendDonate1ForPlayer()
    {
        Send("DONATE_PLAYER_1");
    }

    public void SendDonate20ForPlayer()
    {
        Send("DONATE_PLAYER_20");
    }

    public void SendDonate100ForPlayer()
    {
        Send("DONATE_PLAYER_100");
    }

    public void SendDonate999ForPlayer()
    {
        Send("DONATE_PLAYER_999");
    }


    private void Send(string msg)
    {
        if (string.IsNullOrEmpty(serverIp))
        {
            Debug.LogError("Please connect first.");
            return;
        }

        try
        {
            TcpClient client = new TcpClient(serverIp, PORT);

            NetworkStream stream = client.GetStream();

            byte[] data = Encoding.UTF8.GetBytes(msg);

            stream.Write(data, 0, data.Length);

            Debug.Log("Sent: " + msg);

            stream.Close();
            client.Close();
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }
}