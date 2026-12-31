using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Xml.Linq;
using FanControl.Plugins;
using HidSharp;
using static FanControl.NzxtKraken.NzxtKrakenDevice;


namespace FanControl.NzxtKraken
{
   
    internal abstract class NzxtKrakenDevice
    {
        internal IPluginLogger _logger;
        internal HidDevice _hidDevice;
        internal IPluginSensorsContainer _container;
        internal readonly string _serial;

        internal abstract string Name { get; }

        public NzxtKrakenDevice(HidDevice hidDevice, IPluginLogger pluginLogger, IPluginSensorsContainer container)
        {
            _logger = pluginLogger;
            _hidDevice = hidDevice;
            _container = container;
            _serial = hidDevice.GetSerialNumber();
        }

        public abstract void Update();

        protected byte[] ReadStatus(int minLength, byte[] request = null)
        {
            if (!_hidDevice.TryOpen(out HidStream stream))
                return null;

            using (stream)
            {
                try
                {
                    if (request != null)
                        stream.Write(request);

                    // X2 streams its status. Newer models can also return acknowledgements.
                    for (int i = 0; i < 10; i++)
                    {
                        var packet = stream.Read();
                        if (request == null || (packet.Length >= 2 && packet[0] == 0x75 && packet[1] == 0x01))
                            return packet.Length >= minLength ? packet : null;
                    }
                }
                catch (TimeoutException)
                {
                    // A device resuming from sleep may miss a poll.
                    return null;
                }
            }

            return null;
        }

        public static bool SupportsDevice(HidDevice hidDevice)
        {
            return false;
        }
    }
}
