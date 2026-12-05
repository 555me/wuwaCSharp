namespace CSharpScript.Launcher.BaseConfig;

public class VersionInfo
{
	private readonly int MajVer;

	private readonly int MinVer;

	private readonly int PatVer;

	public int Major => MajVer;

	public int Minor => MinVer;

	public int Patch => PatVer;

	private VersionInfo(int major, int minor, int patch)
	{
		MajVer = major;
		MinVer = minor;
		PatVer = patch;
	}

	public string ToString(int num = 3)
	{
		return num switch
		{
			1 => $"{MajVer}", 
			2 => $"{MajVer}.{MinVer}", 
			_ => $"{MajVer}.{MinVer}.{PatVer}", 
		};
	}

	public static (bool, VersionInfo?) TryParse(string version)
	{
		if (string.IsNullOrEmpty(version) || version.Length <= 0)
		{
			return (false, null);
		}
		string[] array = version.Split('.');
		if (array.Length < 3)
		{
			return (false, null);
		}
		if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2) || !int.TryParse(array[2], out var result3))
		{
			return (false, null);
		}
		return (true, new VersionInfo(result, result2, result3));
	}

	public static bool PackageEquals(VersionInfo? a, VersionInfo? b)
	{
		if (a != null && b != null && a.MajVer == b.MajVer)
		{
			return a.MinVer == b.MinVer;
		}
		return false;
	}

	public static bool Equals(VersionInfo? a, VersionInfo? b)
	{
		if (a != null && b != null && a.MajVer == b.MajVer && a.MinVer == b.MinVer)
		{
			return a.PatVer == b.PatVer;
		}
		return false;
	}

	public static bool LessThanOrEqual(VersionInfo a, VersionInfo b)
	{
		if (a.MajVer < b.MajVer)
		{
			return true;
		}
		if (a.MajVer > b.MajVer)
		{
			return false;
		}
		if (a.MinVer < b.MinVer)
		{
			return true;
		}
		if (a.MinVer > b.MinVer)
		{
			return false;
		}
		if (a.PatVer <= b.PatVer)
		{
			return true;
		}
		return false;
	}
}
