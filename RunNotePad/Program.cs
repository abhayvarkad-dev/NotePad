using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Windows;
using System;

namespace RunNotePad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WindowsDriver<WindowsElement> notePadSession = null;

            try
            {
                // Set Appium options
                var appiumOptions = new AppiumOptions();
                appiumOptions.AddAdditionalCapability("app", "notepad.exe");

                // Create Windows Driver session
                notePadSession = new WindowsDriver<WindowsElement>(
                    new Uri("http://127.0.0.1:4723"),
                    appiumOptions
                );

                if (notePadSession == null)
                {
                    Console.WriteLine("Notepad application did not start.");
                    return;
                }

                Console.WriteLine("Application started successfully.");
                Console.WriteLine("Application title: " + notePadSession.Title);

                // Maximize window
                notePadSession.Manage().Window.Maximize();

                // Take Screenshot
                Screenshot screenshot = (Screenshot)notePadSession.GetScreenshot();
                string fileName = $"screenshot_{DateTime.Now:ddMMyyyy_HHmmss}.png";
                screenshot.SaveAsFile(fileName);

                Console.WriteLine("Screenshot saved: " + fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
               // notePadSession.Quit();
            }
        }
    }
}
