using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Item.Data;

[Config(0)]
public class ItemAccessedFromGiftPathConfig : ConfigBase
{
	private static ItemAccessedFromGiftPathConfig? _Instance;

	public static ItemAccessedFromGiftPathConfig Instance => _Instance;

	public Nullable GetItemAccessedFromGiftPathConfig(int id)
	{
		return ConfigItemAccessedPathById.GetConfig(id, true);
	}

	public List<int> GetGiftItemGroupById(int itemID, bool ignoreNotExistError = false)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		Nullable config = ConfigItemAccessedPathById.GetConfig(itemID, true);
		if (!config.HasValue)
		{
			if (!ignoreNotExistError)
			{
				Log.Instance.Error((ELogModule)219, (ELogAuthor)78, "[SkipInterface]道具ID不存在，找不到ItemAccessedPath配置", new ReadOnlySpan<(string, object)>(("itemID", (object)itemID)));
			}
			return list;
		}
		ItemAccessedPath value = config.Value;
		int[] array = value.GiftItemGroup();
		foreach (int num in array)
		{
			Nullable config2 = ConfigItemInfoById.GetConfig(num, true);
			if (config2.HasValue)
			{
				ItemInfo value2 = config2.Value;
				if (value2.ItemType == 11)
				{
					value2 = config2.Value;
					if (value2.Parameters().ContainsKey(2))
					{
						value2 = config2.Value;
						int num2 = value2.Parameters()[2];
						Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(num2);
						if (giftPackageConfig.HasValue)
						{
							GiftPackage value3 = giftPackageConfig.Value;
							if (value3.Content().ContainsKey(itemID))
							{
								list.Add(num);
								continue;
							}
						}
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("itemID", itemID);
						buffer[1] = ("giftItemID", num);
						buffer[2] = ("giftID", num2);
						instance.Error((ELogModule)219, (ELogAuthor)78, "[SkipInterface]礼包内不存在对应道具", (ReadOnlySpan<(string, object)>)buffer);
						continue;
					}
				}
			}
			Log.Instance.Error((ELogModule)219, (ELogAuthor)78, "[SkipInterface]道具存在异常", new ReadOnlySpan<(string, object)>(("giftItemID", (object)num)));
		}
		return list;
	}

	public static ItemAccessedFromGiftPathConfig GetOrCreateInstance()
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
		_Instance = new ItemAccessedFromGiftPathConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemAccessedFromGiftPathConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
