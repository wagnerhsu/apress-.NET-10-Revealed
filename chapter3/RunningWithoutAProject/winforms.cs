#:sdk Microsoft.NET.Sdk
#:property UseWindowsForms=true
#:property EnableWindowsTargeting=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishAot=false

using System;
using System.Drawing;
using System.Windows.Forms;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		ApplicationConfiguration.Initialize();
		Application.Run(new MainForm());
	}
}

sealed class MainForm : Form
{
	public MainForm()
	{
		Text = "File-Based WinForms App";
		ClientSize = new Size(420, 180);

		Label description = new()
		{
			Dock = DockStyle.Fill,
			Text = "Hello from a Windows Forms file-based app!",
			TextAlign = ContentAlignment.MiddleCenter,
			Font = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Bold)
		};

		Controls.Add(description);
	}
}