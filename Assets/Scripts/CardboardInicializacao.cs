using Google.XR.Cardboard;
using UnityEngine;

/// <summary>
/// Inicialização do Cardboard no celular (baseado no CardboardStartup do exemplo
/// HelloCardboard): leitura do QR code do visor, botões de engrenagem e fechar,
/// recentralização com toque longo e atualização dos parâmetros de tela.
/// No Unity Editor (sem XR ativo) não faz nada, evitando erros no Console.
/// </summary>
public class CardboardInicializacao : MonoBehaviour
{
    private bool configurado;

    private void Update()
    {
        if (Application.isEditor || !EntradaRV.XRAtivo)
            return;

        if (!configurado)
        {
            configurado = true;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.brightness = 1.0f;

            if (!Api.HasDeviceParams())
                Api.ScanDeviceParams();
        }

        if (Api.IsGearButtonPressed)
            Api.ScanDeviceParams();

        if (Api.IsCloseButtonPressed)
            Application.Quit();

        // Toque longo (mantido pressionado) recentraliza a visão.
        if (Api.IsTriggerHeldPressed)
            Api.Recenter();

        if (Api.HasNewDeviceParams())
            Api.ReloadDeviceParams();

        Api.UpdateScreenParams();
    }
}
