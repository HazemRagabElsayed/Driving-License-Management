using DVLDBusinessLayer;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MySolution.Global
{
    static public class clsGlobal
    {
        static public clsUser CurrentUser { get; set; }

        static public bool RememberUserNameAndPassword(string UserName, string Password)
        {
            string KeyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\DVLD";
            string UserValueName = "UserName";
            string PasswordValueName = "HashedPassword";

            string HashedPassword = ComputeHashing(Password);

            try
            {
                Registry.SetValue(KeyPath, UserValueName, UserName, RegistryValueKind.String);
                Registry.SetValue(KeyPath, PasswordValueName, Password, RegistryValueKind.String);

                Console.WriteLine($"UserName Data : {UserName}" +
                    $" is stored successfully in Value Name : {UserValueName}" +
                    $" in path : {KeyPath}");
                Console.WriteLine($"Password Data : {HashedPassword}" +
                    $" is stored successfully in Value Name : {PasswordValueName}" +
                    $" in path : {KeyPath}");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
                return false;
                
            }
            
        }

        static public bool DeleteValueNameFromRegistry(string ValueName)
        {
            string KeyPath = @"SOFTWARE\DVLD";

            try
            {
                using (RegistryKey BaseKey
                       = RegistryKey.
                       OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                {

                    using (RegistryKey SubKey = BaseKey.OpenSubKey(KeyPath, true))
                    {
                        if (SubKey != null)
                        {
                            SubKey.DeleteValue(ValueName);
                            Console.WriteLine($"Successfully deleted value '{ValueName}' from registry key '{KeyPath}'");
                            return true;
                        }
                        else
                        {
                            Console.WriteLine($"Registry key '{KeyPath}' not found");
                            return false;
                        }

                    }

                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("UnauthorizedAccessException: Run the program with administrative privileges.");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");  
                return false;
            }
       
        }

        static public bool GetStoredCredentials(ref string UserName, ref string Password)
        {
            string KeyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\DVLD";
            string UserValueName = "UserName";
            string PasswordValueName = "Password";

            string HashedPassword = ComputeHashing(Password);


            try
            {
                UserName = (string)Registry.GetValue(KeyPath, UserValueName, null);
                HashedPassword = (string)Registry.GetValue(KeyPath, PasswordValueName, null);

                if (UserName != null && HashedPassword != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
                return false;
            }
        }

        static public string ComputeHashing(string Password)
        {
            string HashedData = string.Empty;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] Bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(Password));

                HashedData = BitConverter.ToString(Bytes).Replace("-", "").ToLower();

            }
            return HashedData;
        }
    }
}
