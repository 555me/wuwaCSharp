using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

[Model(0)]
public class RoverlikeModel : ModelBase
{
	private readonly StateRef CurRoomMusicStateInternal = new StateRef("game_rogue_room_type", "none");

	public RoverlikeInstanceData? InstanceData;

	private readonly Dictionary<int, int> CurrencyCountMap = new Dictionary<int, int>();

	private int CurrentRunRoleTypeId;

	public RoverlikeActionData? ActionData;

	public RoverlikeActionStack? ActionStack;

	public RoverlikeActionSubViewManager? ActionSubViewManager;

	public bool HasNewSettle;

	private readonly List<IRoverlikeFloatTextData> FloatTextQueue = new List<IRoverlikeFloatTextData>();

	private int ReviveTimes;

	private int ReviveTimesMax;

	private static RoverlikeModel? _Instance;

	public string CurRoomMusicState
	{
		get
		{
			return CurRoomMusicStateInternal.State;
		}
		set
		{
			CurRoomMusicStateInternal.State = value ?? "none";
		}
	}

	public int? GoldItemId
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			RoverlikeActivityData roverlikeActivityData = RoverlikeActivityController.Instance?.GetCurrentActivityData();
			if (roverlikeActivityData == null)
			{
				return null;
			}
			RoverRogueActivity value = roverlikeActivityData.GetParamConfig().Value;
			return value.InsideCurrencyItemId;
		}
	}

	public int Gold
	{
		get
		{
			if (!GoldItemId.HasValue)
			{
				return 0;
			}
			if (!CurrencyCountMap.TryGetValue(GoldItemId.Value, out var value))
			{
				return 0;
			}
			return value;
		}
	}

	public bool NeedOpenMainView
	{
		get
		{
			bool hasNewSettle = HasNewSettle;
			HasNewSettle = false;
			return hasNewSettle;
		}
	}

	public bool IsFloatTextEmpty => FloatTextQueue.Count <= 0;

	public static RoverlikeModel Instance => _Instance;

	public void CreateInstanceData()
	{
		ClearInstanceData();
		InstanceData = RoverlikeInstanceData.Create();
	}

	public void ClearInstanceData()
	{
		if (InstanceData != null)
		{
			InstanceData.Clear();
			InstanceData = null;
		}
		ClearActionData();
		ClearFloatText();
	}

	public int GetMainRoleId()
	{
		if (WorldLevelModel.Instance.Sex != 1)
		{
			return 5053001;
		}
		return 5053002;
	}

	public int GetCurrency(int configId)
	{
		if (!CurrencyCountMap.TryGetValue(configId, out var value))
		{
			return 0;
		}
		return value;
	}

	public void UpdateCurrency(IReadOnlyList<RoverRogueItemCurrencyData>? itemData)
	{
		foreach (RoverRogueItemCurrencyData item in itemData ?? new List<RoverRogueItemCurrencyData>())
		{
			UpdateCurrencyByItemId(item.ItemId, item.Count);
		}
	}

	public void UpdateCurrencyByItemId(int itemId, int count)
	{
		CurrencyCountMap[itemId] = count;
		EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, itemId);
	}

	public void SetCurrentRunRoleTypeId(int roleTypeId)
	{
		CurrentRunRoleTypeId = roleTypeId;
	}

	public void SaveLastPassRoleTypeId()
	{
		if (CurrentRunRoleTypeId > 0)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoverRogueLastPassRoleType, CurrentRunRoleTypeId);
		}
	}

	public int GetLastPassRoleTypeId()
	{
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.RoverRogueLastPassRoleType, 0);
	}

	public void CreateActionData()
	{
		ClearActionData();
		ActionData = new RoverlikeActionData();
		ActionSubViewManager = new RoverlikeActionSubViewManager();
		ActionStack = new RoverlikeActionStack();
	}

	public void ClearActionData()
	{
		if (ActionData != null)
		{
			ActionData.Clear();
			ActionData = null;
		}
		if (ActionSubViewManager != null)
		{
			ActionSubViewManager.Dispose();
			ActionSubViewManager = null;
		}
		if (ActionStack != null)
		{
			ActionStack.Clear();
			ActionStack = null;
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ClearInstanceData();
		return true;
	}

	public void EnqueueFloatText(List<IRoverlikeFloatTextData> list)
	{
		foreach (IRoverlikeFloatTextData item in list)
		{
			FloatTextQueue.Add(item);
		}
	}

	public IRoverlikeFloatTextData? ShiftFloatText()
	{
		if (FloatTextQueue.Count <= 0)
		{
			return null;
		}
		IRoverlikeFloatTextData result = FloatTextQueue[0];
		FloatTextQueue.RemoveAt(0);
		return result;
	}

	public void ClearFloatText()
	{
		FloatTextQueue.Clear();
	}

	public void UpdateReviveTimes(int reviveTimes, int reviveTimesMax)
	{
		ReviveTimes = reviveTimes;
		ReviveTimesMax = reviveTimesMax;
	}

	public bool ConsumeReviveTimes()
	{
		if (ReviveTimes > 0)
		{
			ReviveTimes--;
			return true;
		}
		return false;
	}

	public bool HasReviveTimes()
	{
		return ReviveTimes > 0;
	}

	public int GetReviveTimes()
	{
		return ReviveTimes;
	}

	public int GetReviveTimesMax()
	{
		return ReviveTimesMax;
	}

	public static RoverlikeModel GetOrCreateInstance()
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
		_Instance = new RoverlikeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoverlikeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public RoverlikeModel()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
	}
}
