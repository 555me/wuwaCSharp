using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

[Config(0)]
public class GiftPackageConfig : ConfigBase
{
	private static GiftPackageConfig? _Instance;

	public static GiftPackageConfig Instance => _Instance;

	public Nullable GetGiftPackageConfig(int id)
	{
		return ConfigGiftPackageById.GetConfig(id, true);
	}

	public void GetGiftItemList(int id, List<TItem> outList)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		outList.Clear();
		Nullable config = ConfigGiftPackageById.GetConfig(id, true);
		if (config.HasValue)
		{
			outList.Clear();
			GiftPackage value = config.Value;
			{
				foreach (KeyValuePair<int, int> item2 in value.Content())
				{
					int key = item2.Key;
					int value2 = item2.Value;
					TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value2);
					outList.Add(item);
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)4, (ELogAuthor)10, "GiftPackage里没有该id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
	}

	public static GiftPackageConfig GetOrCreateInstance()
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
		_Instance = new GiftPackageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GiftPackageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
