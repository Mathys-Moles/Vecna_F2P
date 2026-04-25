using PurrNet;
using PurrNet.Transports;
using UnityEngine;
using UnityEngine.UI;

public class AdressSeter : BaseButton
{
    [SerializeField] private Text _adressTexte;
    [SerializeField] private UDPTransport _transport;
    protected override void OnClick()
    {
      string[] lSplite = _adressTexte.text.Split(':');
 
      _transport.address = lSplite[0];
      _transport.serverPort = ushort.Parse(lSplite[1]);
      _transport.StartClient();
      
    }
}
