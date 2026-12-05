using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace;

public class SeekTraceModel : ModelBase
{
	public bool IsGameFinish;

	public bool GameFinishResult;

	public ITraceTracing? Config;

	public int AddStep;

	public int PanelWidth;

	public int PanelHeight;

	public int ResetTimes;

	public bool RemainUiAfterCompletion;

	public int CurrentInteractEntityId = -1;

	public ETraceTracingImageType IconType = (ETraceTracingImageType)1;

	public Action<bool>? OnSeekTraceFinish;

	public int StepLimit;

	public List<SeekTraceItemData>? ItemDataList;

	public List<bool>? EnableGridList;

	public SeekTraceItemData? SelectedItem;

	public int[]? SelectedStartPosition;

	public HashSet<int>? SelectedStartFilledIndexSet;

	public Dictionary<int, SeekTraceItemData>? IndexToItemMap;

	public Dictionary<int, HashSet<SeekTraceItemData>>? PreSelectedIndexToItemsMap;

	public Dictionary<SeekTraceItemData, HashSet<int>>? ItemToPreSelectedIndexSetMap;

	public Dictionary<int, SeekTraceItemData>? MainItemMap;

	private static SeekTraceModel? _Instance;

	public static SeekTraceModel Instance => _Instance;

	public static SeekTraceModel GetOrCreateInstance()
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
		_Instance = new SeekTraceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SeekTraceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SeekTraceModel()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	}
}
