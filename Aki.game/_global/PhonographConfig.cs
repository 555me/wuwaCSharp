using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class PhonographConfig : ConfigBase
{
	private static PhonographConfig? _Instance;

	public static PhonographConfig Instance => _Instance;

	public IReadOnlyList<PhonographMusic>? GetMusicList()
	{
		return ConfigPhonographMusicAll.GetConfigList(true);
	}

	public IReadOnlyList<PhonographMusic>? GetMusicListByAlbumId(int albumId)
	{
		return ConfigPhonographMusicByAlbumId.GetConfigList(albumId, true);
	}

	public Nullable GetMusicById(int id)
	{
		return ConfigPhonographMusicById.GetConfig(id, true);
	}

	public IReadOnlyList<PhonographAlbum>? GetMusicAlbumList()
	{
		return ConfigPhonographAlbumAll.GetConfigList(true);
	}

	public Nullable GetMusicAlbumById(int id)
	{
		return ConfigPhonographAlbumById.GetConfig(id, true);
	}

	public static PhonographConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PhonographConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PhonographConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
