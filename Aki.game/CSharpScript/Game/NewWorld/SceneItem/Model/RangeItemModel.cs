using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
public class RangeItemModel : ModelBase
{
	private Dictionary<string, TsBoxRangeItem>? BoxRangeCache;

	private static RangeItemModel? _Instance;

	public static RangeItemModel Instance => _Instance;

	protected override bool OnInit()
	{
		BoxRangeCache = new Dictionary<string, TsBoxRangeItem>();
		return true;
	}

	public void AddBoxRange(string rangeId, TsBoxRangeItem range)
	{
		if (BoxRangeCache.ContainsKey(rangeId))
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)30, "[RangeItemModel] Box Range Id 重复", new ReadOnlySpan<(string, object)>(("BoxRangeItem", (object)range)));
		}
		BoxRangeCache[rangeId] = range;
	}

	public void RemoveBoxRange(string rangeId)
	{
		BoxRangeCache.Remove(rangeId);
	}

	public TsBoxRangeItem GetBoxRange(string rangeId)
	{
		return BoxRangeCache[rangeId];
	}

	protected override bool OnClear()
	{
		BoxRangeCache = null;
		return true;
	}

	public static RangeItemModel GetOrCreateInstance()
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
		_Instance = new RangeItemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RangeItemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
