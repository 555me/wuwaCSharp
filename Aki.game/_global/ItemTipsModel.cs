using System;
using CSharpScript.Game.Module.Item;

[Model(0)]
public class ItemTipsModel : ModelBase
{
	private ItemTipsData? CurrentItemTipsData;

	public ItemTipsParam? SharpTempOpenParam;

	private int DebugCacheTipsItemIdInternal;

	private static ItemTipsModel? _Instance;

	public int DebugCacheTipsItemId => DebugCacheTipsItemIdInternal;

	public static ItemTipsModel Instance => _Instance;

	public void SetCurrentItemTipsData(ItemTipsData? itemTipsData)
	{
		CurrentItemTipsData = itemTipsData;
	}

	public ItemTipsData? GetCurrentItemTipsData()
	{
		return CurrentItemTipsData;
	}

	public static ItemTipsModel GetOrCreateInstance()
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
		_Instance = new ItemTipsModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemTipsModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
