using System;

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using VBlib = pkar.NetConfigs;

namespace pkar.UI.Configs
{


    public static class Extensions
    {

        #region text block

        /// <summary>
        /// Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsString(this TextBlock oItem)
        {
            oItem.GetSettingsString("", "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use empty string as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsString(this TextBlock oItem, string sName)
        {
            oItem.GetSettingsString(sName, "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="sDefault">default value</param>
        public static void GetSettingsString(this TextBlock oItem, string sName, string sDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            string sTxt = VBlib.GetSet.GetSettingsString(sName, sDefault);
            oItem.Text = sTxt;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsString(this TextBlock oItem)
        {
            oItem.SetSettingsString("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsString(this TextBlock oItem, string sName)
        {
            oItem.SetSettingsString(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsString(this TextBlock oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsString(sName, oItem.Text, useRoam);
        }
        #endregion

        #region TextBox


        #region as string
        /// <summary>
        /// Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void GetSettingsString(this TextBox oItem)
        {
            oItem.GetSettingsString("", "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use empty string as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void GetSettingsString(this TextBox oItem, string sName)
        {
            oItem.GetSettingsString(sName, "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="sDefault">default value</param>
        //[DefaultOverload]
        public static void GetSettingsString(this TextBox oItem, string sName, string sDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            string sTxt = VBlib.GetSet.GetSettingsString(sName, sDefault);
            oItem.Text = sTxt;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void SetSettingsString(this TextBox oItem)
        {
            oItem.SetSettingsString("", false);
        }


        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void SetSettingsString(this TextBox oItem, string sName)
        {
            oItem.SetSettingsString(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        //[DefaultOverload]
        public static void SetSettingsString(this TextBox oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsString(sName, oItem.Text, useRoam);
        }

        #endregion

        #region as int

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsInt(this TextBox oItem)
        {
            oItem.SetSettingsInt("", false, 1d);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsInt(this TextBox oItem, string sName)
        {
            oItem.SetSettingsInt(sName, false, 1d);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsInt(this TextBox oItem, string sName, bool useRoam)
        {
            oItem.SetSettingsInt(sName, useRoam, 1d);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming; using scaling
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        /// <param name="dScale">scale factor; for storing double from currency, use scale 100</param>
        public static void SetSettingsInt(this TextBox oItem, string sName, bool useRoam, double dScale)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            double dTmp;
            if (!double.TryParse(oItem.Text, out dTmp))
                return;
            dTmp *= dScale;
            VBlib.GetSet.SetSettingsInt(sName, (int)Math.Round(dTmp), useRoam);
        }

        /// <summary>
        /// Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsInt(this TextBox oItem)
        {
            oItem.GetSettingsInt("", 1d);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use 0 as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsInt(this TextBox oItem, string sName)
        {
            oItem.GetSettingsInt(sName, 1d);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use 0 as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="dScale">scale factor; for storing double from currency, use scale 100</param>
        public static void GetSettingsInt(this TextBox oItem, string sName, double dScale)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            int dTmp = VBlib.GetSet.GetSettingsInt(sName);
            dTmp = (int)Math.Round(dTmp / dScale);
            oItem.Text = dTmp.ToString();
        }


        #endregion

        #endregion

        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If Not PK_WPF Then
        */
        #region ToggleSwitch

        /// <summary>
        /// Read setting and place it in UI, use FALSE as default. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void GetSettingsBool(this ToggleSwitch oItem)
        {
            oItem.GetSettingsBool("", false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use FALSE as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void GetSettingsBool(this ToggleSwitch oItem, string sName)
        {
            oItem.GetSettingsBool(sName, false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="bDefault">default value</param>
        //[DefaultOverload]
        public static void GetSettingsBool(this ToggleSwitch oItem, string sName, bool bDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            bool bBool = VBlib.GetSet.GetSettingsBool(sName, bDefault);
            oItem.IsOn = bBool;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void SetSettingsBool(this ToggleSwitch oItem)
        {
            oItem.SetSettingsBool("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void SetSettingsBool(this ToggleSwitch oItem, string sName)
        {
            oItem.SetSettingsBool(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        //[DefaultOverload]
        public static void SetSettingsBool(this ToggleSwitch oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsBool(sName, oItem.IsOn, useRoam);
        }

        #endregion
        /* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        #region ToggleButton

        /// <summary>
        /// Read setting and place it in UI, use FALSE as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsBool(this ToggleButton oItem)
        {
            oItem.GetSettingsBool("", false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use FALSE as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsBool(this ToggleButton oItem, string sName)
        {
            oItem.GetSettingsBool(sName, false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="bDefault">default value</param>
        public static void GetSettingsBool(this ToggleButton oItem, string sName, bool bDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            bool bBool = VBlib.GetSet.GetSettingsBool(sName, bDefault);
            oItem.IsChecked = bBool;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsBool(this ToggleButton oItem)
        {
            oItem.SetSettingsBool("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsBool(this ToggleButton oItem, string sName)
        {
            oItem.SetSettingsBool(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsBool(this ToggleButton oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsBool(sName, (bool)oItem.IsChecked, useRoam);
        }
        #endregion

        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If Not NETFX_CORE Then
        */
        // PK_WPF Or PK_WINUI Or PK_UNO

        #region PasswordBox
        /// <summary>
        /// Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsString(this PasswordBox oItem)
        {
            oItem.GetSettingsString("", "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use empty string as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsString(this PasswordBox oItem, string sName)
        {
            oItem.GetSettingsString(sName, "");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="sDefault">default value</param>
        public static void GetSettingsString(this PasswordBox oItem, string sName, string sDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            string sTxt = VBlib.GetSet.GetSettingsString(sName, sDefault);
            oItem.Password = sTxt;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsString(this PasswordBox oItem)
        {
            oItem.SetSettingsString("", false);
        }


        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsString(this PasswordBox oItem, string sName)
        {
            oItem.SetSettingsString(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsString(this PasswordBox oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsString(sName, oItem.Password, useRoam);
        }

        #endregion

        /* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        /* TODO ERROR: Skipped IfDirectiveTrivia
        #If Not PK_WPF Then
        */
        #region AppBarToggleButton

        /// <summary>
        /// Read setting and place it in UI, use FALSE as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsBool(this AppBarToggleButton oItem)
        {
            oItem.GetSettingsBool("", false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use FALSE as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsBool(this AppBarToggleButton oItem, string sName)
        {
            oItem.GetSettingsBool(sName, false);
        }

        /// <summary>
        /// Read setting sName and place it in UI, use given default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="bDefault">default value</param>
        public static void GetSettingsBool(this AppBarToggleButton oItem, string sName, bool bDefault)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            bool bBool = VBlib.GetSet.GetSettingsBool(sName, bDefault);
            oItem.IsChecked = bBool;
        }

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsBool(this AppBarToggleButton oItem)
        {
            oItem.GetSettingsBool("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsBool(this AppBarToggleButton oItem, string sName)
        {
            oItem.GetSettingsBool(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsBool(this AppBarToggleButton oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsBool(sName, (bool)oItem.IsChecked, useRoam);
        }

        #endregion
        /* TODO ERROR: Skipped EndIfDirectiveTrivia
        #End If
        */
        #region Slider

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void SetSettingsInt(this Slider oItem)
        {
            oItem.SetSettingsInt("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void SetSettingsInt(this Slider oItem, string sName)
        {
            oItem.SetSettingsInt(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        //[DefaultOverload]
        public static void SetSettingsInt(this Slider oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsInt(sName, (int)Math.Round(oItem.Value), useRoam);
        }

        /// <summary>
        /// Read setting and place it in UI, use 0 as default. Setting name (key) is same as UI element name.
        /// </summary>
        //[DefaultOverload]
        public static void GetSettingsInt(this Slider oItem)
        {
            oItem.GetSettingsInt("");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use 0 as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        //[DefaultOverload]
        public static void GetSettingsInt(this Slider oItem, string sName)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            oItem.Value = VBlib.GetSet.GetSettingsInt(sName);
        }
        #endregion

        #region ComboBox

        /// <summary>
        /// Save UI content (index of selected item) in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsInt(this ComboBox oItem)
        {
            oItem.SetSettingsInt("", false);
        }

        /// <summary>
        /// Save UI content (index selected of item) in sName local setting.
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsInt(this ComboBox oItem, string sName)
        {
            oItem.SetSettingsInt(sName, false);
        }

        /// <summary>
        /// Save UI content (index selected of item) in sName locally or roaming.
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsInt(this ComboBox oItem, string sName, bool useRoam)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            VBlib.GetSet.SetSettingsInt(sName, oItem.SelectedIndex, useRoam);
        }

        /// <summary>
        /// Read setting (index selected of item) and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsInt(this ComboBox oItem)
        {
            oItem.GetSettingsInt("");
        }

        /// <summary>
        /// Read setting (index selected of item) sName and place it in UI, use empty string as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsInt(this ComboBox oItem, string sName)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            int temp = VBlib.GetSet.GetSettingsInt(sName);
            if (temp < oItem.Items.Count)
            {
                oItem.SelectedIndex = temp;
            }
            else
            {
                oItem.SelectedIndex = -1;
            }
        }

        #endregion

        #region CalendarDatePicker

        /// <summary>
        /// Save UI content in sName local setting. Setting name (key) is same as UI element name.
        /// </summary>
        public static void SetSettingsDate(this CalendarDatePicker oItem)
        {
            oItem.SetSettingsDate("", false);
        }

        /// <summary>
        /// Save UI content in sName local setting
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void SetSettingsDate(this CalendarDatePicker oItem, string sName)
        {
            oItem.SetSettingsDate(sName, false);
        }

        /// <summary>
        /// Save UI content in sName setting, locally or roaming
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        /// <param name="useRoam">True if value should be placed also in roaming settings</param>
        public static void SetSettingsDate(this CalendarDatePicker oItem, string sName, bool useRoam)
        {
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If PK_WPF Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    If oItem.SelectedDate Is Nothing Then Return
            *//* TODO ERROR: Skipped ElseDirectiveTrivia
            #Else
            */
            if (oItem.Date is null)
                return;
            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;

            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If PK_WPF Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    VBlib.SetSettingsDate(sName, oItem.SelectedDate.Value, useRoam)
            *//* TODO ERROR: Skipped ElseDirectiveTrivia
            #Else
            */
            VBlib.GetSet.SetSettingsDate(sName, oItem.Date.Value, useRoam);
            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        /// <summary>
        /// Read setting and place it in UI, use empty string as default. Setting name (key) is same as UI element name.
        /// </summary>
        public static void GetSettingsDate(this CalendarDatePicker oItem)
        {
            oItem.GetSettingsDate("");
        }

        /// <summary>
        /// Read setting sName and place it in UI, use empty string as default
        /// </summary>
        /// <param name="sName">setting name (key)</param>
        public static void GetSettingsDate(this CalendarDatePicker oItem, string sName)
        {
            if (string.IsNullOrEmpty(sName))
                sName = oItem.Name;
            var dDTOff = VBlib.GetSet.GetSettingsDate(sName);
            /* TODO ERROR: Skipped IfDirectiveTrivia
            #If PK_WPF Then
            *//* TODO ERROR: Skipped DisabledTextTrivia
                    oItem.SelectedDate = New Date(dDTOff.Ticks)
            *//* TODO ERROR: Skipped ElseDirectiveTrivia
            #Else
            */
            oItem.Date = dDTOff;
            /* TODO ERROR: Skipped EndIfDirectiveTrivia
            #End If
            */
        }

        #endregion

    }
}

