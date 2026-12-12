// ============================================================
// Logic/CashDrawerHelper.cs
// Control del cajón de dinero vía puerto serial (ESC/POS)
// ============================================================
using System;
using System.IO.Ports;
using System.Threading;

namespace TacosElRemolque.Logic
{
    public class CashDrawerHelper
    {
        private SerialPort? _serialPort;
        private readonly string _portName;
        private readonly int _baudRate;

        // ============================================================
        // COMANDOS ESC/POS PARA ABRIR CAJÓN
        // ============================================================
        
        // Comando estándar: ESC p m n1 n2
        private static readonly byte[] OPEN_DRAWER_COMMAND = new byte[]
        {
            0x1B,  // ESC
            0x70,  // p
            0x00,  // Modo (pin 2)
            0x32,  // Duración on (50ms = 0x32)
            0x32   // Duración off (50ms = 0x32)
        };

        // Comando alternativo si el anterior no funciona
        private static readonly byte[] OPEN_DRAWER_COMMAND_ALT = new byte[]
        {
            0x1B,  // ESC
            0x70,  // p
            0x01,  // Modo alternativo
            0x19,  // Duración on
            0x19   // Duración off
        };

        public CashDrawerHelper(string portName = "COM1", int baudRate = 9600)
        {
            _portName = portName;
            _baudRate = baudRate;
        }

        // ============================================================
        // ABRIR CAJÓN - Método Principal
        // ============================================================
        public bool AbrirCajon()
        {
            try
            {
                // 1. Crear conexión serial si no existe
                if (_serialPort == null || !_serialPort.IsOpen)
                {
                    InicializarPuertoSerial();
                }

                // 2. Enviar comando
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Write(OPEN_DRAWER_COMMAND, 0, OPEN_DRAWER_COMMAND.Length);
                    
                    // Esperar a que se procese
                    Thread.Sleep(300);
                    
                    System.Diagnostics.Debug.WriteLine($"✅ Cajón abierto exitosamente en puerto {_portName}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al abrir cajón: {ex.Message}");
                
                // Intentar con comando alternativo
                try
                {
                    if (_serialPort != null && _serialPort.IsOpen)
                    {
                        _serialPort.Write(OPEN_DRAWER_COMMAND_ALT, 0, OPEN_DRAWER_COMMAND_ALT.Length);
                        Thread.Sleep(300);
                        System.Diagnostics.Debug.WriteLine($"✅ Cajón abierto (comando alternativo) en puerto {_portName}");
                        return true;
                    }
                }
                catch (Exception ex2)
                {
                    System.Diagnostics.Debug.WriteLine($"❌ Error con comando alternativo: {ex2.Message}");
                }
            }

            return false;
        }

        // ============================================================
        // INICIALIZAR PUERTO SERIAL
        // ============================================================
        private void InicializarPuertoSerial()
        {
            try
            {
                if (_serialPort == null)
                {
                    _serialPort = new SerialPort(_portName, _baudRate)
                    {
                        Handshake = Handshake.None,
                        Parity = Parity.None,
                        DataBits = 8,
                        StopBits = StopBits.One,
                        ReadTimeout = 1000,
                        WriteTimeout = 1000
                    };
                }

                if (!_serialPort.IsOpen)
                {
                    _serialPort.Open();
                    System.Diagnostics.Debug.WriteLine($"🔌 Puerto serial {_portName} abierto correctamente");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al inicializar puerto serial: {ex.Message}");
                throw;
            }
        }

        // ============================================================
        // CERRAR PUERTO SERIAL
        // ============================================================
        public void CerrarPuertoSerial()
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                    _serialPort.Dispose();
                    System.Diagnostics.Debug.WriteLine($"🔌 Puerto serial {_portName} cerrado");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al cerrar puerto: {ex.Message}");
            }
        }

        // ============================================================
        // VERIFICAR PUERTOS DISPONIBLES (Helper)
        // ============================================================
        public static string[] ObtenerPuertosDisponibles()
        {
            try
            {
                return SerialPort.GetPortNames();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener puertos: {ex.Message}");
                return new string[] { };
            }
        }

        // ============================================================
        // CAMBIAR PUERTO
        // ============================================================
        public void CambiarPuerto(string nuevoPuerto)
        {
            CerrarPuertoSerial();
            // Esperar a que se cierre
            Thread.Sleep(500);
            _serialPort = null;
            System.Diagnostics.Debug.WriteLine($"Puerto cambiado a: {nuevoPuerto}");
        }
    }
}