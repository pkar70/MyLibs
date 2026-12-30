Imports System.Reflection
Imports NUnit.Framework

Namespace test_Config

    Public Class Tests

        <SetUp>
        Public Sub Setup()
        End Sub

        <Test>
        Public Sub Test1()

            Dim asm As Assembly = System.Reflection.Assembly.GetEntryAssembly()



            Assert.AreEqual(pkar.NetConfigs.GetSettingsInt("autoset"), 10, "autoconfig nie działa")
        End Sub

    End Class


    Public Class IniLikeDefaults

    Public Const sIniContent As String = "
[main]
key=value 
autoset=10
"
    End Class

End Namespace
