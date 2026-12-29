using System.Diagnostics;

public static class MinDoorstop
{
#if WINDOWS
	enum DllReason : uint 
	{
		ProcessAttach = 1,
		ProcessDetach = 0,
		ThreadAttach = 2,
		ThreadDetach = 3
	}

	//lol
	const int TRUE = 1;
	const int FALSE = 0;

	[UnmanagedCallersOnly(EntryPoint = "DllMain")]
	public static int DllMain(nint hinstDll, DllReason fwdReason, nint lpvReserved)
	{
		if (fwdReason == DllReason.ProcessAttach)
		{
			var system32_path = Environment.GetFolderPath(Environment.SpecialFolder.System);

			BCrypt_def.LoadOriginalLibrary(NativeLibrary.Load(Path.Combine(system32_path, "bcrypt.dll")));

			return InitDoorstop() ? TRUE : FALSE;
		}

		return TRUE;
	}
#endif

	static bool InitDoorstop()
	{
		using var file = File.CreateText(Path.Combine(Environment.CurrentDirectory, "DoorstopLog.txt"));

		file.WriteLine("Hello from Doorstop! wow!");
		file.WriteLine($"Current time {DateTime.Now}, waow!");
		
		var current_exe = Path.GetFileNameWithoutExtension(Environment.ProcessPath);

		switch (current_exe)
		{
			case "sbox":
				file.WriteLine("Current exe is sbox, I need not provoke the wrath of the formidable quote unquote faciespound, skipping!");

				//sbox's editor is in the same folder as sbox.exe, so if we want to mod the editor and also play the game, we should just pretend like the load went fine and let the game on its merry way ^^
				return true;
			case "sbox-launcher":
				file.WriteLine("Current exe is sbox-launcher, skipping!");

                //I don't think there's anything we want to do with the launcher, i felt like it was kinda annoying because it would open twice and shit and aaaaaaaaaaaaaaaaaa? idk, feel free to disable this check :) not the one above though, I'd be very cross if you did >:(
				return true;
			case "sbox-editor":
				file.WriteLine("Current exe is sbox-editor, won't work, skipping!");
				return true;
		}

		var settings = RetrieveSettingsFromArgs();

		if (!settings.enabled)
		{
			return true;
		}

		//handle additional hooks that have already been set by other programs :)
		var additional_hooks = Environment.GetEnvironmentVariable("DOTNET_STARTUP_HOOKS");

		Environment.SetEnvironmentVariable("DOTNET_STARTUP_HOOKS", (additional_hooks != null ? additional_hooks + Path.PathSeparator : string.Empty) + settings.target_assembly_path);

		Process.Start
		( new ProcessStartInfo(Path.Combine(Environment.CurrentDirectory, "sbox-launcher"), Environment.GetCommandLineArgs()) 
		{ 
		UseShellExecute = true 
		} 
		);

		return true;
	}

	static DoorstopSettings RetrieveSettingsFromArgs()
	{
		//defaults
		bool enabled = true;
		string target_assembly_path = Path.Combine(Environment.CurrentDirectory, "BepInSbox", "core", "BepInSbox.NET.CoreCLR.dll");

		List<string> bruh = new List<string>();

		var args = Environment.GetCommandLineArgs();

		for (int i = 0; i < args.Length; i++)
		{
			if (args[i].StartsWith("--doorstop-"))
			{
				var doorstop_arg_name = args[i]["--doorstop-".Length..];

				var doorstop_arg_value = args[++i];

				switch (doorstop_arg_name)
				{
					case "enabled":
						if (bool.TryParse(doorstop_arg_value, out var result))
							enabled = result;
						else
							Console.WriteLine($"{doorstop_arg_value} isn't a valid bool value :(");
						break;
					case "target-assembly-path":
						target_assembly_path = doorstop_arg_value;
						break;
				}
			}
		}

		return new DoorstopSettings(enabled, target_assembly_path);
	}

	private readonly struct DoorstopSettings(bool enabled, string target_assembly_path)
	{
		public readonly bool enabled = enabled;
		public readonly string target_assembly_path = target_assembly_path;
	}
}
