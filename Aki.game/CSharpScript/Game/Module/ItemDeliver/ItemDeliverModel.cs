using System;

namespace CSharpScript.Game.Module.ItemDeliver;

[Model(0)]
public class ItemDeliverModel : ModelBase
{
	private DeliverData? ItemDeliverData;

	private static ItemDeliverModel? _Instance;

	public static ItemDeliverModel Instance => _Instance;

	protected override bool OnClear()
	{
		ItemDeliverData = null;
		return true;
	}

	public void SetItemDeliverData(DeliverData? itemDeliverData)
	{
		ItemDeliverData = itemDeliverData;
	}

	public DeliverData GetItemDeliverData()
	{
		return ItemDeliverData;
	}

	public static ItemDeliverModel GetOrCreateInstance()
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
		_Instance = new ItemDeliverModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ItemDeliverModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
