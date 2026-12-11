using Google.XR.Cardboard;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Centraliza o "acionamento" do jogo (um disparo por acionamento):
/// - Android com Cardboard: botão do visor ou toque na tela (Api.IsTriggerPressed);
/// - Android sem XR ativo: toque na tela;
/// - Unity Editor / computador: botão esquerdo do mouse;
/// - controle Bluetooth: botão A/X, gatilho direito, Espaço ou Enter.
/// Para óculos sem botão, veja também DisparoPorOlhar.
/// O resultado é calculado uma única vez por quadro, para que todos os scripts
/// enxerguem o mesmo valor.
/// </summary>
public static class EntradaRV
{
    private static int quadroCalculado = -1;
    private static bool acionouNoQuadro;

    public static bool AcionouNesteQuadro
    {
        get
        {
            if (quadroCalculado != Time.frameCount)
            {
                quadroCalculado = Time.frameCount;
                acionouNoQuadro = Calcular();
            }

            return acionouNoQuadro;
        }
    }

    /// <summary>Verdadeiro quando o Cardboard (XR) está renderizando em estéreo.</summary>
    public static bool XRAtivo => UnityEngine.XR.XRSettings.isDeviceActive;

    private static bool Calcular()
    {
        // Botão do Cardboard / toque na tela, como nas Aulas 08 e 09.
        if (Api.IsTriggerPressed)
            return true;

#if ENABLE_INPUT_SYSTEM
        // Controle Bluetooth (gamepad) ou controle remoto que envia teclas.
        Gamepad controle = Gamepad.current;
        if (controle != null && (controle.buttonSouth.wasPressedThisFrame || controle.rightTrigger.wasPressedThisFrame))
            return true;

        Keyboard teclado = Keyboard.current;
        if (teclado != null && (teclado.spaceKey.wasPressedThisFrame || teclado.enterKey.wasPressedThisFrame))
            return true;

#if UNITY_EDITOR || UNITY_STANDALONE
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            return true;
#endif
        // Alternativa para celular caso o XR não tenha sido iniciado.
        if (!XRAtivo)
        {
            Touchscreen tela = Touchscreen.current;
            if (tela != null && tela.primaryTouch.press.wasPressedThisFrame)
                return true;
        }
#else
        if (Input.GetMouseButtonDown(0))
            return true;
#endif
        return false;
    }
}
