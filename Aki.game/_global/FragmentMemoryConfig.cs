using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FragmentMemoryConfig : ConfigBase
{
	private static FragmentMemoryConfig? _Instance;

	public static FragmentMemoryConfig Instance => _Instance;

	public Nullable GetPhotoMemoryTopicById(int id)
	{
		return ConfigPhotoMemoryTopicById.GetConfig(id, true);
	}

	public IReadOnlyList<PhotoMemoryTopic>? GetAllPhotoMemoryTopic()
	{
		return ConfigPhotoMemoryTopicAll.GetConfigList(true);
	}

	public IReadOnlyList<PhotoMemoryCollect>? GetPhotoMemoryCollectConfigListByTopicId(int topicId)
	{
		return ConfigPhotoMemoryCollectByTopicID.GetConfigList(topicId, true);
	}

	public Nullable GetPhotoMemoryCollectById(int id)
	{
		return ConfigPhotoMemoryCollectById.GetConfig(id, true);
	}

	public Nullable GetPhotoMemoryActivityById(int id)
	{
		return ConfigPhotoMemoryActivityById.GetConfig(id, true);
	}

	public Nullable GetClueEntrance(int id)
	{
		return ConfigClueEntranceById.GetConfig(id, true);
	}

	public IReadOnlyList<ClueContent>? GetClueContent(int id)
	{
		return ConfigClueContentByGroupId.GetConfigList(id, true);
	}

	public string GetTopicNotOpenTexturePath()
	{
		return ConfigCommonParamById.GetStringConfig("FragmentMemoryNotOpenTexture");
	}

	public string GetTopicNotOpenTextureLightPath()
	{
		return ConfigCommonParamById.GetStringConfig("FragmentMemoryNotOpenLightTexture");
	}

	public int GetFragmentMemoryPreNeedItemId()
	{
		return ConfigCommonParamById.GetIntConfig("OpenFragmentNeedItem").Value;
	}

	public static FragmentMemoryConfig GetOrCreateInstance()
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
		_Instance = new FragmentMemoryConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FragmentMemoryConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
