using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class MoonChasingBusinessModel : ModelBase
{
	private readonly Dictionary<int, DelegationData> DelegationDataMap = new Dictionary<int, DelegationData>();

	private readonly Dictionary<int, EditTeamData> EditTeamDataMap = new Dictionary<int, EditTeamData>();

	private DelegationResultData DelegationResultDataInternal;

	private readonly List<int> UnlockRoleIdList = new List<int>();

	private bool IsInDelegateInternal;

	private static MoonChasingBusinessModel? _Instance;

	public bool IsInDelegate => IsInDelegateInternal;

	public static MoonChasingBusinessModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EntrustRole> configList = ConfigEntrustRoleAll.GetConfigList(true);
		if (configList != null)
		{
			for (int i = 0; i < configList.Count; i++)
			{
				EntrustRole val = configList[i];
				EditTeamData value = new EditTeamData(val.Id, val.Type, val.UnLockCondition);
				EditTeamDataMap[val.Id] = value;
			}
		}
		return true;
	}

	public void SetAllDelegationData(IReadOnlyList<EntrustInfo> dataList)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			SetDelegationData(dataList[i]);
		}
	}

	public void SetDelegationData(EntrustInfo data)
	{
		DelegationData value = new DelegationData(data.EntrustId, data.HistoryLevel, data.IsVisiable);
		DelegationDataMap[data.EntrustId] = value;
	}

	public void ReplaceDelegationData(int oldId, EntrustInfo newData)
	{
		if (oldId == newData.EntrustId)
		{
			EventSystem.Instance.Emit(EEventName.RefreshDelegate, p1: false);
			return;
		}
		DelegationDataMap.Remove(oldId);
		SetDelegationData(newData);
		EventSystem.Instance.Emit(EEventName.RefreshDelegate, p1: true);
	}

	public void ConditionUnlockDelegationData(EntrustInfo data)
	{
		SetDelegationData(data);
	}

	public DelegationData? GetDelegationData(int id)
	{
		if (!DelegationDataMap.TryGetValue(id, out DelegationData value))
		{
			return null;
		}
		return value;
	}

	public List<DelegationData> GetDelegationDataList()
	{
		List<DelegationData> list = new List<DelegationData>();
		foreach (DelegationData value in DelegationDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort((DelegationData aData, DelegationData bData) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			if (aData.IsVisible != bData.IsVisible)
			{
				if (!aData.IsVisible)
				{
					return 1;
				}
				return -1;
			}
			TrackMoonEntrust valueOrDefault = ConfigTrackMoonEntrustById.GetConfig(aData.Id, true).GetValueOrDefault();
			TrackMoonEntrust valueOrDefault2 = ConfigTrackMoonEntrustById.GetConfig(bData.Id, true).GetValueOrDefault();
			if (valueOrDefault.Star != valueOrDefault2.Star)
			{
				if (valueOrDefault.Star >= valueOrDefault2.Star)
				{
					return 1;
				}
				return -1;
			}
			if (aData.BestEvaluateLevel != bData.BestEvaluateLevel)
			{
				if (aData.BestEvaluateLevel >= bData.BestEvaluateLevel)
				{
					return 1;
				}
				return -1;
			}
			return (aData.Id >= bData.Id) ? 1 : (-1);
		});
		return list;
	}

	public void SetAllEditTeamData(IReadOnlyList<EntrustRoleInfo> dataList)
	{
		foreach (EditTeamData value in EditTeamDataMap.Values)
		{
			value.IsOwn = false;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			SetEditTeamData(dataList[i]);
		}
	}

	public void SetEditTeamData(EntrustRoleInfo data)
	{
		RoleProperSettle roleAttr = data.RoleAttr;
		if (roleAttr != null && EditTeamDataMap.TryGetValue(roleAttr.RoleId, out EditTeamData value))
		{
			value.IsOwn = true;
			value.SetCharacterDataList(roleAttr);
		}
	}

	public EditTeamData DeepCopyEditTeamData(EditTeamData editTeamData)
	{
		EditTeamData editTeamData2 = new EditTeamData(editTeamData.Id, editTeamData.Type, editTeamData.UnLockCondition);
		editTeamData2.SetCharacterDataByEditTeamData(editTeamData);
		return editTeamData2;
	}

	public void ConditionUnlockEditTeamData(EntrustRoleInfo data)
	{
		SetEditTeamData(data);
		RoleProperSettle roleAttr = data.RoleAttr;
		if (roleAttr != null)
		{
			UnlockRoleIdList.Add(roleAttr.RoleId);
			MoonChasingModel.Instance.SaveRoleIdUnlockFlag(roleAttr.RoleId);
		}
		EventSystem.Instance.Emit(EEventName.ConditionUnlockRole);
	}

	public int? PopUnlockRoleId()
	{
		if (UnlockRoleIdList.Count == 0)
		{
			return null;
		}
		int value = UnlockRoleIdList[0];
		UnlockRoleIdList.RemoveAt(0);
		return value;
	}

	public bool IsUnlockRoleIdEmpty()
	{
		return UnlockRoleIdList.Count == 0;
	}

	public List<EditTeamData> GetHelpEditTeamDataList(bool withMainRole = false)
	{
		List<EditTeamData> list = new List<EditTeamData>();
		foreach (EditTeamData value in EditTeamDataMap.Values)
		{
			if (CheckTypeCanUse(value.Type) && (value.Type == 0 || withMainRole))
			{
				list.Add(value);
			}
		}
		list.Sort(SortHelpTeamData);
		return list;
	}

	public List<EditTeamData> GetUnlockHelpEditTeamDataList(bool withMainRole = false)
	{
		List<EditTeamData> list = new List<EditTeamData>();
		foreach (EditTeamData value in EditTeamDataMap.Values)
		{
			if (CheckTypeCanUse(value.Type) && (value.Type == 0 || withMainRole) && value.IsOwn)
			{
				list.Add(value);
			}
		}
		list.Sort(SortHelpTeamData);
		return list;
	}

	private int SortHelpTeamData(EditTeamData aData, EditTeamData bData)
	{
		if (aData.IsOwn != bData.IsOwn)
		{
			if (!aData.IsOwn)
			{
				return 1;
			}
			return -1;
		}
		if (aData.Level != bData.Level)
		{
			if (aData.Level <= bData.Level)
			{
				return 1;
			}
			return -1;
		}
		int allCharacterValue = aData.GetAllCharacterValue();
		int allCharacterValue2 = bData.GetAllCharacterValue();
		if (allCharacterValue != allCharacterValue2)
		{
			if (allCharacterValue <= allCharacterValue2)
			{
				return 1;
			}
			return -1;
		}
		bool flag = aData.GetTeamDataUnLockState() == EEditTeamDataUnLockState.TaskUnFinish;
		bool flag2 = bData.GetTeamDataUnLockState() == EEditTeamDataUnLockState.TaskUnFinish;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		if (aData.Id >= bData.Id)
		{
			return 1;
		}
		return -1;
	}

	public int GetPlayerRoleId()
	{
		foreach (EditTeamData value in EditTeamDataMap.Values)
		{
			if (CheckTypeCanUse(value.Type) && value.Type != 0)
			{
				return value.Id;
			}
		}
		return 0;
	}

	private bool CheckTypeCanUse(int type)
	{
		PlayerInfoModel instance = PlayerInfoModel.Instance;
		if (type == 1 && instance.GetPlayerGender() != EPlayerGender.Male)
		{
			return false;
		}
		if (type == 2 && instance.GetPlayerGender() != EPlayerGender.Female)
		{
			return false;
		}
		return true;
	}

	public List<EditTeamData> GetOwnEditTeamDataList()
	{
		List<EditTeamData> list = new List<EditTeamData>();
		foreach (EditTeamData value in EditTeamDataMap.Values)
		{
			if (CheckTypeCanUse(value.Type) && value.IsOwn)
			{
				list.Add(value);
			}
		}
		list.Sort((EditTeamData aData, EditTeamData bData) =>
		{
			if (aData.Level != bData.Level)
			{
				if (aData.Level <= bData.Level)
				{
					return 1;
				}
				return -1;
			}
			int allCharacterValue = aData.GetAllCharacterValue();
			int allCharacterValue2 = bData.GetAllCharacterValue();
			if (allCharacterValue != allCharacterValue2)
			{
				if (allCharacterValue <= allCharacterValue2)
				{
					return 1;
				}
				return -1;
			}
			return (aData.Id >= bData.Id) ? 1 : (-1);
		});
		return list;
	}

	public EditTeamData GetEditTeamDataById(int roleId)
	{
		return EditTeamDataMap[roleId];
	}

	public void SetResultData(DelegationResultData resultData)
	{
		DelegationResultDataInternal = resultData;
		EventSystem.Instance.Emit(EEventName.SetDelegationResultData);
	}

	public DelegationResultData GetResultData()
	{
		return DelegationResultDataInternal;
	}

	private List<CharacterData> CreateCharacterList(bool useScoreName)
	{
		List<CharacterData> list = new List<CharacterData>();
		for (int i = 1; i <= 3; i++)
		{
			CharacterData characterData = new CharacterData(i);
			characterData.SetUseScoreName(useScoreName);
			list.Add(characterData);
		}
		return list;
	}

	public List<CharacterData> GetCharacterValueListByRoleIds(IEnumerable<int> roleIds, bool useScoreName)
	{
		List<CharacterData> list = CreateCharacterList(useScoreName);
		foreach (int roleId in roleIds)
		{
			if (EditTeamDataMap.TryGetValue(roleId, out EditTeamData value))
			{
				List<CharacterData> characterDataList = value.GetCharacterDataList();
				for (int i = 0; i < 3; i++)
				{
					CharacterData characterData = list[i];
					characterData.SetCurrentValue(characterData.CurrentValue + characterDataList[i].CurrentValue);
				}
			}
		}
		return list;
	}

	public IInvestData GetInvestData(int invest)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust valueOrDefault = ConfigTrackMoonEntrustById.GetConfig(GetResultData().EntrustId, true).GetValueOrDefault();
		float num;
		if (valueOrDefault.IdeaSuccRatioLength >= 2)
		{
			DicIntInt valueOrDefault2 = valueOrDefault.IdeaSuccRatio(0).GetValueOrDefault();
			DicIntInt valueOrDefault3 = valueOrDefault.IdeaSuccRatio(1).GetValueOrDefault();
			int key = valueOrDefault2.Key;
			int value = valueOrDefault2.Value;
			int key2 = valueOrDefault3.Key;
			int value2 = valueOrDefault3.Value;
			num = ((invest < key2) ? (((float)(value2 - value) / (float)(key2 - key) * (float)invest + (float)value) / 10f) : ((float)value2 / 10f));
		}
		else
		{
			num = 0f;
		}
		float num2 = ((valueOrDefault.IdeaSuccMulLength >= 1) ? ((float)valueOrDefault.IdeaSuccMul(0) / 1000f) : 0f);
		float num3 = ((valueOrDefault.IdeaSuccMulLength >= 2) ? ((float)valueOrDefault.IdeaSuccMul(1) / 1000f) : 1f);
		float num4 = num2 * (float)invest / (num3 + (float)invest);
		return new InvestData
		{
			SuccessProbability = (int)num,
			Ratio = (int)((num4 + 1f) * 100f)
		};
	}

	public Popularity GetCurrentPopularityConfig()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		int popularityValue = MoonChasingModel.Instance.GetPopularityValue();
		return GetPopularityConfigByValue(popularityValue);
	}

	public Nullable GetLastPopularityConfig()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = null;
		IReadOnlyList<Popularity> configList = ConfigPopularityAll.GetConfigList(true);
		int popularityValue = MoonChasingModel.Instance.GetPopularityValue();
		if (configList != null)
		{
			for (int i = 0; i < configList.Count; i++)
			{
				Popularity value = configList[i];
				if (value.PopularityValue > popularityValue)
				{
					break;
				}
				result = value;
			}
		}
		return result;
	}

	public Popularity GetPopularityConfigByValue(int value)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Popularity> configList = ConfigPopularityAll.GetConfigList(true);
		if (configList == null || configList.Count == 0)
		{
			return default;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			Popularity result = configList[i];
			if (result.PopularityValue > value)
			{
				return result;
			}
		}
		return configList[configList.Count - 1];
	}

	public void SetIsInDelegate(bool value)
	{
		IsInDelegateInternal = value;
		if (!value)
		{
			EventSystem.Instance.Emit(EEventName.ConditionUnlockRole);
		}
	}

	public static MoonChasingBusinessModel GetOrCreateInstance()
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
		_Instance = new MoonChasingBusinessModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingBusinessModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
