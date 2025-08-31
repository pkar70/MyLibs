using System;
using System.Linq;
using Windows.ApplicationModel;

namespace pkar.UI.Configs
{

    public static class UnoConfig
    {

        /// <summary>
        /// initialization of library - as a wrapper to pkar.NetConfigs. Used sources: (1) INI source; (2) Environment variables, prefixed with appname; (3) JSON source, roaming and local; (4) command line arguments
        /// </summary>
        /// <param name="sIniContent">INI source; Content of INI file, NULL or "" if you don't want to use it</param>
        /// <param name="bIniUseDebug">True if [debug] section is to be used ([main] is used always)</param>
        public static void InitSettings(string sIniContent, bool bIniUseDebug)
        {

            // as GetEntryAssembly() returns NULL, we have to override it
            // https://github.com/dotnet/sdk/issues/7976

            string sAppName = Package.Current.DisplayName;
            // ale i tak jest Empty
            var oDict = Environment.GetEnvironmentVariables();    // że, w 1.4, zwraca HashTable?
            var cmdLineArgs = Environment.GetCommandLineArgs().ToList();

            NetConfigs.GetSet.InitSettings(sIniContent, bIniUseDebug, sAppName, oDict, null, Windows.Storage.ApplicationData.Current.LocalFolder.Path, Windows.Storage.ApplicationData.Current.RoamingFolder.Path, false, cmdLineArgs);


            // use cmdline, envVars, JSON local+roam (no temp)
            // pkar.NetConfigs.InitSettings(sIniContent, bIniUseDebug, True, Nothing, False, True, True)

        }

    }
}

