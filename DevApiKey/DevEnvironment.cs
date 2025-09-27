using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace DevApiKey
{
    public static class DevEnvironment
    {
        private static string? GetAddressApiKey => Environment.GetEnvironmentVariable("ADDRESS_API_KEY", EnvironmentVariableTarget.User);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, UIntPtr wParam, string lParam,
    uint fuFlags, uint uTimeout, out UIntPtr lpdwResult);

        private static void BroadcastEnvironmentChange()
        {
            const uint WM_SETTINGCHANGE = 0x001A;
            const uint SMTO_ABORTIFHUNG = 0x0002;
            SendMessageTimeout(
                new IntPtr(0xffff), WM_SETTINGCHANGE, UIntPtr.Zero, "Environment",
                SMTO_ABORTIFHUNG, 100, out _);
        }

        private static Func<string> AddressApiKey => static () => {
            var getAddressApiKey = GetAddressApiKey;
            try
            {
                if (getAddressApiKey is null) Environment.SetEnvironmentVariable("ADDRESS_API_KEY", "Dev Address Api Key", EnvironmentVariableTarget.User);

                getAddressApiKey = GetAddressApiKey;

                if (getAddressApiKey is null) return "The Address Api key was not stored.";

                BroadcastEnvironmentChange();

            }
            catch (Exception e)
            {

                return e.Message;
            }


            return "Dev Address Api Key has been created";
        };

        public static string GetDevAddressApiKey => AddressApiKey();

        
    }
}
