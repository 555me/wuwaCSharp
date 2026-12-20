using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.MailBind;
using CSharpScript.Game.Module.RecallQuest.Model;

[Model(0)]
public class FunctionModel : ModelBase
{
	private readonly Dictionary<int, FunctionInstance> FunctionMap = new Dictionary<int, FunctionInstance>();

	private List<FunctionCondition> NewOpenFunctionList = new List<FunctionCondition>();

	private readonly Dictionary<EFunctionType, Func<bool>> ExCheckConditionMap = new Dictionary<EFunctionType, Func<bool>>();

	private static FunctionModel? _Instance;

	public int PlayerId => PlayerInfoModel.Instance.GetId().GetValueOrDefault();

	public static FunctionModel Instance => _Instance;

	protected override bool OnInit()
	{
		ExCheckConditionMap[EFunctionType.Activity] = CheckActivityOpen;
		ExCheckConditionMap[EFunctionType.UserFeedback] = CheckCustomerServiceOpen;
		ExCheckConditionMap[EFunctionType.KuroStreet] = CheckKuroStreetOpen;
		ExCheckConditionMap[EFunctionType.MailBind] = CheckMailBindOpen;
		ExCheckConditionMap[EFunctionType.DirectTrainPro] = CheckDirectTrainProOpen;
		ExCheckConditionMap[EFunctionType.GameIntroduction] = CheckPioneerClientLimit;
		return true;
	}

	private bool CheckActivityOpen()
	{
		return ActivityModel.Instance.GetIfShowActivity();
	}

	private bool CheckCustomerServiceOpen()
	{
		return KuroSdkController.Instance.NeedShowCustomerService();
	}

	private bool CheckKuroStreetOpen()
	{
		return ChannelController.Instance.CheckKuroStreetOpen();
	}

	private bool CheckMailBindOpen()
	{
		return MailBindModel.Instance.CheckGlobalMailBindOpen();
	}

	private bool CheckDirectTrainProOpen()
	{
		return ActivityDirectTrainHelper.IsProOpen;
	}

	private bool CheckPioneerClientLimit()
	{
		return !FeatureRestrictionTemplate.TemplateForPioneerClient.Check();
	}

	public bool CheckExCondition(EFunctionType functionType)
	{
		ExCheckConditionMap.TryGetValue(functionType, out Func<bool> value);
		return value?.Invoke() ?? true;
	}

	public void SetFunctionOpenInfo(FuncOpenNotify? funcOpenNotify)
	{
		if (funcOpenNotify == null)
		{
			return;
		}
		foreach (Function item in funcOpenNotify.Func)
		{
			FunctionInstance functionInstance = new FunctionInstance(item.Flag, (EFunctionType)item.Id);
			FunctionMap[item.Id] = new FunctionInstance(item.Flag, (EFunctionType)item.Id);
			bool isOpen = functionInstance.GetIsOpen();
			EventSystem.Instance.Emit(EEventName.OnFunctionOpenSet, (EFunctionType)item.Id, isOpen);
		}
	}

	public void UpdateFunctionOpenInfo(FuncOpenUpdateNotify? functionOpenUpdateNotify)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (functionOpenUpdateNotify == null)
		{
			return;
		}
		foreach (Function item in functionOpenUpdateNotify.Func)
		{
			if (!FunctionMap.TryGetValue(item.Id, out FunctionInstance value))
			{
				Log.Instance.Error((ELogModule)50, (ELogAuthor)10, "当前刷新的功能id不在功能列表中", new ReadOnlySpan<(string, object)>(("功能Id", (object)item.Id)));
				continue;
			}
			value.SetFlag(item.Flag);
			bool isOpen = value.GetIsOpen();
			if (isOpen)
			{
				Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "功能数据更新", new ReadOnlySpan<(string, object)>(("Id", (object)item.Id)));
			}
			EventSystem.Instance.Emit(EEventName.OnFunctionOpenUpdate, (EFunctionType)item.Id, isOpen);
			Nullable config = ConfigFunctionConditionByFunctionId.GetConfig(item.Id, true);
			if (isOpen && config.HasValue)
			{
				FunctionCondition valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.ShowUIType == 1 && !SundryModel.Instance.IsBlockTips && !functionOpenUpdateNotify.Silent)
				{
					NewOpenFunctionList.Add(config.Value);
				}
			}
			if (SundryModel.Instance.IsBlockTips)
			{
				Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "[UpdateFunctionOpenInfo]用了GM屏蔽功能开启界面显示", default(ReadOnlySpan<(string, object)>));
			}
		}
		EventSystem.Instance.Emit(EEventName.OnFunctionOpenUpdateNotify);
	}

	public void UpdateFunctionOpenLockByBehaviorTree(int functionId, bool isLockByBehaviorTree)
	{
		if (!FunctionMap.TryGetValue(functionId, out FunctionInstance value))
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)10, "[BehaviorTree]当前的功能id不在功能列表中", new ReadOnlySpan<(string, object)>(("功能Id", (object)functionId)));
			return;
		}
		value.SetIsLockByBehaviorTree(isLockByBehaviorTree);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("功能ID", functionId);
		buffer[1] = ("是否禁用", isLockByBehaviorTree);
		instance.Info((ELogModule)50, (ELogAuthor)10, "[UpdateFunctionOpenLockByBehaviorTree]行为树执行了系统功能的启用/禁用", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void RefreshInfoManualState(int[] functionIdList)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		foreach (int num in functionIdList)
		{
			if (!FunctionMap.TryGetValue(num, out FunctionInstance value))
			{
				Log.Instance.Error((ELogModule)50, (ELogAuthor)10, "当前刷新的功能id不在功能列表中", new ReadOnlySpan<(string, object)>(("功能Id", (object)num)));
				continue;
			}
			Nullable config = ConfigFunctionConditionByFunctionId.GetConfig(num, true);
			if (value.GetIsOpen() && !SundryModel.Instance.IsBlockTips && config.HasValue)
			{
				NewOpenFunctionList.Add(config.Value);
			}
			Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "手动开启功能开启界面成功", new ReadOnlySpan<(string, object)>(("FunctionId", (object)num)));
			if (SundryModel.Instance.IsBlockTips)
			{
				Log.Instance.Info((ELogModule)50, (ELogAuthor)10, "[RefreshInfoManualState]用了GM屏蔽功能开启界面显示", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	public Nullable PopNewOpenFunctionList()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (IsExistNewOpenFunction())
		{
			FunctionCondition value = NewOpenFunctionList[0];
			NewOpenFunctionList.RemoveAt(0);
			return value;
		}
		return null;
	}

	public bool IsExistNewOpenFunction()
	{
		return NewOpenFunctionList.Count > 0;
	}

	public void ClearNewOpenFunctionList()
	{
		NewOpenFunctionList = new List<FunctionCondition>();
	}

	public List<int> GetNewOpenFunctionIdList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (FunctionCondition newOpenFunction in NewOpenFunctionList)
		{
			FunctionCondition current = newOpenFunction;
			list.Add(current.FunctionId);
		}
		return list;
	}

	public string? GetPlayerName()
	{
		if (GlobalData.IsPlayInEditor)
		{
			string text = UiBlueprintFunctionLibrary.TestSceneLoadPlayer();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return PlayerInfoModel.Instance.GetStringPropById(EPlayerInfoNumber.Name);
	}

	public int? GetPlayerLevel()
	{
		return PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Level);
	}

	public int? GetPlayerExp()
	{
		return PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.Experience);
	}

	public string GetPlayerCashCoin()
	{
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.CashCoin);
		if (!numberPropById.HasValue)
		{
			return "0";
		}
		return numberPropById.Value.ToString();
	}

	public int? GetWorldPermission()
	{
		return PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.WorldPermission);
	}

	public string? GetFunctionHitTextId(int functionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFunctionConditionByFunctionId.GetConfig(functionId, true);
		if (config.HasValue)
		{
			FunctionCondition value = config.Value;
			int openConditionId = value.OpenConditionId;
			if (openConditionId != 0)
			{
				return LevelGeneralCommons.GetConditionGroupHintText(openConditionId);
			}
		}
		return null;
	}

	public bool IsOpen(EFunctionType functionId)
	{
		return IsOpen((int)functionId);
	}

	public bool IsOpen(int functionId)
	{
		if (functionId == 0)
		{
			return true;
		}
		if (FunctionMap.TryGetValue(functionId, out FunctionInstance value))
		{
			return value.GetIsOpen();
		}
		return false;
	}

	public bool IsLimit(int functionId)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		FunctionInstance valueOrDefault = FunctionMap.GetValueOrDefault(functionId);
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId != 0 && valueOrDefault != null)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				InstanceDungeon valueOrDefault2 = config.GetValueOrDefault();
				obj = valueOrDefault2.FuncLimit();
			}
			int[] array = (int[])obj;
			if (array != null)
			{
				int[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == functionId)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsShow(int functionId)
	{
		if (FunctionMap.TryGetValue(functionId, out FunctionInstance value))
		{
			return value.GetIsShow();
		}
		return false;
	}

	public bool IsLockByBehaviorTree(int functionId)
	{
		if (functionId == 0)
		{
			return false;
		}
		if (FunctionMap.TryGetValue(functionId, out FunctionInstance value))
		{
			return value.GetIsLockByBehaviorTree();
		}
		return false;
	}

	public FunctionInstance? GetFunctionInstance(int functionId)
	{
		FunctionMap.TryGetValue(functionId, out FunctionInstance value);
		return value;
	}

	public int[] GetShowFunctionIdList()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		List<FunctionMenu> list2 = ConfigCommon.ToList<FunctionMenu>(FunctionConfig.Instance.GetAllFunctionList());
		if (list2 != null)
		{
			list2.Sort((FunctionMenu aConfig, FunctionMenu bConfig) =>
			{
				int num = aConfig.SortIndex - bConfig.SortIndex;
				return (num == 0) ? (aConfig.FunctionId - bConfig.FunctionId) : num;
			});
			foreach (FunctionMenu item in list2)
			{
				FunctionMenu current = item;
				if (current.FunctionId != 10086 && FunctionMap.TryGetValue(current.FunctionId, out FunctionInstance value))
				{
					ExCheckConditionMap.TryGetValue((EFunctionType)current.FunctionId, out Func<bool> value2);
					bool flag = value2?.Invoke() ?? true;
					if (value.GetIsOpen() & flag)
					{
						list.Add(current.FunctionId);
					}
				}
			}
		}
		return list.ToArray();
	}

	public ERedDotName? GetFunctionItemRedDotName(int functionId)
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			return null;
		}
		return functionId switch
		{
			10001 => (ERedDotName?)ERedDotName.FunctionRole, 
			10003 => ERedDotName.FunctionCalabash, 
			10011 => ERedDotName.FunctionFriend, 
			10009 => ERedDotName.FunctionGacha, 
			10022 => ERedDotName.FunctionTutorial, 
			10023 => ERedDotName.FunctionAdventure, 
			10029 => ERedDotName.InfluenceReputation, 
			10041 => ERedDotName.RoleHandBook, 
			10013 => ERedDotName.Achievement, 
			10040 => ERedDotName.BattlePass, 
			10002 => ERedDotName.FunctionInventory, 
			10053 => ERedDotName.ActivityEntrance, 
			10010 => ERedDotName.FunctionPayShop, 
			10004 => ERedDotName.FunctionViewQuestBtn, 
			10028 => ERedDotName.CustomerService, 
			10026 => ERedDotName.FunctionPhantomExploreSet, 
			10072 => ERedDotName.FunctionMailBind, 
			10058 => ERedDotName.FunctionKuroStreet, 
			10015 => ERedDotName.FunctionMap, 
			10095 => ERedDotName.ActivityDirectTrainProEntry, 
			10086 => ERedDotName.Introduction, 
			10130 => ERedDotName.FunctionPhoneMsg, 
			10133 => ERedDotName.FunctionWeatherCentral, 
			10098 => ERedDotName.FunctionMotorDevelop, 
			10171 => ERedDotName.FunctionMechaDevelop, 
			10172 => ERedDotName.FunctionVehicle, 
			10161 => ERedDotName.FunctionChronicle, 
			10175 => ERedDotName.FunctionMainLineProgress, 
			10131 => ERedDotName.Infrastructure, 
			10150 => ERedDotName.VillageInfr, 
			10140 => ERedDotName.FeedbackReward, 
			10156 => ERedDotName.SheriffMap, 
			_ => null, 
		};
	}

	public bool RedDotFunctionPhantomCondition()
	{
		return false;
	}

	public static FunctionModel GetOrCreateInstance()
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
		_Instance = new FunctionModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FunctionModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
