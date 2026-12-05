using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeEntranceViewModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeEntranceViewModel _003C_003E4__this;

		public int instanceId;

		private Awaiter<RogueInstExtraInfoResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeEntranceViewModel roguelikeEntranceViewModel = _003C_003E4__this;
			try
			{
				Awaiter<RogueInstExtraInfoResponse> val;
				if (num != 0)
				{
					roguelikeEntranceViewModel.InstanceId = instanceId;
					val = RoguelikeController.Instance.RoguelikeInstExtraInfoRequest().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RogueInstExtraInfoResponse>, _003CInitAsync_003Ed__1>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				RogueInstExtraInfoResponse result = val.GetResult();
				if (result == null)
				{
					Log.Instance.Error((ELogModule)217, (ELogAuthor)38, "RoguelikeInstExtraInfoRequest失败,RoguelikeEntranceView界面初始化失败", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					List<RogueHotEntryInfo> list = new List<RogueHotEntryInfo>();
					IEnumerator<RogueHotEntryInfo> enumerator = result.RogueInstExtraInfo.RogueHotEntryInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RogueHotEntryInfo current = enumerator.Current;
							if (current.InstId == roguelikeEntranceViewModel.InstanceId)
							{
								list.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (list.Count != 1)
					{
						Log.Instance.Error((ELogModule)217, (ELogAuthor)38, "RoguelikeInstExtraInfoRequest失败,不存在对应副本信息", new ReadOnlySpan<(string, object)>(("InstanceId", (object)roguelikeEntranceViewModel.InstanceId)));
					}
					else
					{
						roguelikeEntranceViewModel.InitFormation(list[0], (IReadOnlyList<int>)result.RogueInstExtraInfo.UnlockRoleIds);
						roguelikeEntranceViewModel.InitEntries(list[0]);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public int InstanceId;

	public Dictionary<int, RoguelikeEntriesGroupData> EntriesDataGroupMap = new Dictionary<int, RoguelikeEntriesGroupData>();

	public List<RoguelikeEntriesGroupData> EntriesDataGroupList = new List<RoguelikeEntriesGroupData>();

	public RoguelikeEntryData? CurrentSelectEntryData;

	private (int, int) EntriesGroupAvailableIndexRange = (0, 0);

	private int CurrentEntriesGroupIndexInternal = -1;

	public Action<bool, RoguelikeEntryData>? OnClickEntry;

	private HashSet<int> CurrentActiveOverviewId = new HashSet<int>();

	public List<int> FormationIdList = new List<int>();

	public List<int> VisibleRoleList = new List<int>();

	public List<int> ValidRoleList = new List<int>();

	public Dictionary<int, int> RoleId2ValidRoleId = new Dictionary<int, int>();

	public Dictionary<int, int> RoleTrialId2ValidRoleId = new Dictionary<int, int>();

	public int RoleShowLevel;

	public bool ShowNewUnlockRole;

	public int CurrentEntriesGroupIndex
	{
		get
		{
			return CurrentEntriesGroupIndexInternal;
		}
		set
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			if (!EntriesDataGroupList[value].IsUnlock)
			{
				RogueInst value2 = RoguelikeConfig.Instance.GetRogueInstConfig(InstanceId).Value;
				int id = EntriesDataGroupList[value].Id;
				string textId = null;
				for (int i = 0; i < value2.UnlockTipsLength; i++)
				{
					Nullable val = value2.UnlockTips(i);
					if (val.HasValue)
					{
						DicIntString value3 = val.Value;
						if (value3.Key == id)
						{
							value3 = val.Value;
							textId = value3.Value;
							break;
						}
					}
				}
				ScrollingTipsController.Instance.ShowTipsByTextId(textId);
			}
			else
			{
				CurrentEntriesGroupIndexInternal = value;
				UpdateCurrentActiveOverviewId();
				for (int j = 0; j < EntriesDataGroupList.Count; j++)
				{
					EntriesDataGroupList[j].IsActive = j <= value;
					EntriesDataGroupList[j].IsFocus = j == CurrentEntriesGroupIndexInternal;
				}
				Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoguelikeInstanceSelectGroupIndex);
				if (dictionary == null)
				{
					dictionary = new Dictionary<int, int>();
				}
				dictionary[InstanceId] = CurrentEntriesGroupIndex;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoguelikeInstanceSelectGroupIndex, dictionary);
			}
		}
	}

	public RoguelikeEntriesGroupData CurrentEntriesGroupData => EntriesDataGroupList[CurrentEntriesGroupIndex];

	public bool IsReduceMultiplierAvailable => CurrentEntriesGroupIndex > EntriesGroupAvailableIndexRange.Item1;

	public bool IsAddMultiplierAvailable => CurrentEntriesGroupIndex < EntriesGroupAvailableIndexRange.Item2;

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__1))]
	public UniTask InitAsync(int instanceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.instanceId = instanceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCurrentSelectEntryData(RoguelikeEntryData? entryData)
	{
		CurrentSelectEntryData = entryData;
	}

	private void InitEntries(RogueHotEntryInfo info)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<int> visibleHotEntryGroupIds = info.VisibleHotEntryGroupIds;
		RepeatedField<int> unlockHotEntryGroupIds = info.UnlockHotEntryGroupIds;
		RepeatedField<int> selectableHotEntryGroupIds = info.SelectableHotEntryGroupIds;
		int item = ((selectableHotEntryGroupIds.Count > 0) ? visibleHotEntryGroupIds.IndexOf(selectableHotEntryGroupIds[0]) : (-1));
		int item2;
		if (selectableHotEntryGroupIds.Count <= 0)
		{
			item2 = -1;
		}
		else
		{
			item2 = visibleHotEntryGroupIds.IndexOf(selectableHotEntryGroupIds[selectableHotEntryGroupIds.Count - 1]);
		}
		EntriesGroupAvailableIndexRange = (item, item2);
		Dictionary<int, int>? player = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoguelikeInstanceSelectGroupIndex);
		int? num = ((player != null && player.TryGetValue(InstanceId, out var value)) ? new int?(value) : ((int?)null));
		int num2 = EntriesGroupAvailableIndexRange.Item1;
		if (num.HasValue && num.Value >= EntriesGroupAvailableIndexRange.Item1 && num.Value <= EntriesGroupAvailableIndexRange.Item2 && unlockHotEntryGroupIds.Contains(visibleHotEntryGroupIds[num.Value]))
		{
			num2 = num.Value;
		}
		int num3 = -1;
		bool flag = false;
		CurrentEntriesGroupIndexInternal = num2;
		for (int i = 0; i < visibleHotEntryGroupIds.Count; i++)
		{
			int num4 = visibleHotEntryGroupIds[i];
			RoguelikeEntriesGroupData roguelikeEntriesGroupData = new RoguelikeEntriesGroupData();
			roguelikeEntriesGroupData.Index = i;
			roguelikeEntriesGroupData.Id = num4;
			roguelikeEntriesGroupData.IsUnlock = unlockHotEntryGroupIds.Contains(num4);
			roguelikeEntriesGroupData.IsActive = i <= num2;
			roguelikeEntriesGroupData.IsFocus = i == num2;
			Nullable rogueHotEntryGroupConfig = RoguelikeConfig.Instance.GetRogueHotEntryGroupConfig(num4);
			if (!rogueHotEntryGroupConfig.HasValue)
			{
				continue;
			}
			(IReadOnlyList<int>, ERoguelikeEntryType, List<RoguelikeEntryData>)[] array = new (IReadOnlyList<int>, ERoguelikeEntryType, List<RoguelikeEntryData>)[3];
			RogueHotEntryGroup value2 = rogueHotEntryGroupConfig.Value;
			array[0] = (value2.Group1(), ERoguelikeEntryType.Type1, roguelikeEntriesGroupData.GroupDataListRow1);
			value2 = rogueHotEntryGroupConfig.Value;
			array[1] = (value2.Group2(), ERoguelikeEntryType.Type2, roguelikeEntriesGroupData.GroupDataListRow2);
			value2 = rogueHotEntryGroupConfig.Value;
			array[2] = (value2.Group3(), ERoguelikeEntryType.Type3, roguelikeEntriesGroupData.GroupDataListRow3);
			(IReadOnlyList<int>, ERoguelikeEntryType, List<RoguelikeEntryData>)[] array2 = array;
			(IReadOnlyList<int>, ERoguelikeEntryType, List<RoguelikeEntryData>)[] array3;
			if (roguelikeEntriesGroupData.IsActive)
			{
				int num5 = 0;
				array3 = array2;
				for (int j = 0; j < array3.Length; j++)
				{
					IReadOnlyList<int> item3 = array3[j].Item1;
					if (item3.Count != 0)
					{
						int num6 = item3.Count - 1;
						if (num5 <= num6)
						{
							num5 = num6;
							num3 = item3[num6];
						}
					}
				}
			}
			else if (!flag)
			{
				array3 = array2;
				for (int j = 0; j < array3.Length; j++)
				{
					IReadOnlyList<int> item4 = array3[j].Item1;
					if (item4.Count != 0)
					{
						num3 = item4[0];
					}
				}
				flag = true;
			}
			array3 = array2;
			for (int j = 0; j < array3.Length; j++)
			{
				var (readOnlyList, type, list) = array3[j];
				foreach (int item5 in readOnlyList)
				{
					Nullable rogueHotEntryConfig = RoguelikeConfig.Instance.GetRogueHotEntryConfig(item5);
					if (rogueHotEntryConfig.HasValue)
					{
						RoguelikeEntryData roguelikeEntryData = new RoguelikeEntryData();
						roguelikeEntryData.Id = item5;
						roguelikeEntryData.GroupId = num4;
						roguelikeEntryData.Type = type;
						RogueHotEntry value3 = rogueHotEntryConfig.Value;
						roguelikeEntryData.OverviewId = value3.OverviewId;
						value3 = rogueHotEntryConfig.Value;
						roguelikeEntryData.OverviewParam = new List<int>(value3.OverviewShowParam());
						list.Add(roguelikeEntryData);
						if (item5 == num3)
						{
							CurrentSelectEntryData = roguelikeEntryData;
						}
					}
				}
			}
			EntriesDataGroupMap[num4] = roguelikeEntriesGroupData;
			EntriesDataGroupList.Add(roguelikeEntriesGroupData);
		}
		UpdateCurrentActiveOverviewId();
	}

	public bool GetEntryDataActiveState(RoguelikeEntryData entryData)
	{
		RoguelikeEntriesGroupData value;
		return (EntriesDataGroupMap.TryGetValue(entryData.GroupId, out value) ? value : null)?.IsActive ?? false;
	}

	public bool HasMultiAvailableEntriesGroup()
	{
		int num = 0;
		for (int i = EntriesGroupAvailableIndexRange.Item1; i <= EntriesGroupAvailableIndexRange.Item2; i++)
		{
			if (EntriesDataGroupList[i].IsUnlock)
			{
				if (num > 0)
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	private void UpdateCurrentActiveOverviewId()
	{
		CurrentActiveOverviewId.Clear();
		for (int i = 0; i <= CurrentEntriesGroupIndex; i++)
		{
			foreach (RoguelikeEntryData allEntryData in EntriesDataGroupList[i].GetAllEntryDataList())
			{
				CurrentActiveOverviewId.Add(allEntryData.OverviewId);
			}
		}
	}

	public bool GetOverviewIdActiveState(int overviewId)
	{
		return CurrentActiveOverviewId.Contains(overviewId);
	}

	public List<int> GetEntriesOverviewIdList()
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i <= EntriesGroupAvailableIndexRange.Item2; i++)
		{
			foreach (RoguelikeEntryData allEntryData in EntriesDataGroupList[i].GetAllEntryDataList())
			{
				hashSet.Add(allEntryData.OverviewId);
			}
		}
		List<int> list = new List<int>(hashSet);
		list.Sort((int a, int b) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			RogueHotEntryOverview value = RoguelikeConfig.Instance.GetRogueHotEntryOverviewConfig(a).Value;
			RogueHotEntryOverview value2 = RoguelikeConfig.Instance.GetRogueHotEntryOverviewConfig(b).Value;
			return value.SortId - value2.SortId;
		});
		return list;
	}

	public List<int> GetEntriesOverviewIdParam(int overviewId)
	{
		List<int> list = new List<int>();
		for (int i = 0; i <= CurrentEntriesGroupIndex; i++)
		{
			foreach (RoguelikeEntryData allEntryData in EntriesDataGroupList[i].GetAllEntryDataList())
			{
				if (overviewId != allEntryData.OverviewId)
				{
					continue;
				}
				if (list.Count == 0)
				{
					list = new List<int>(allEntryData.OverviewParam);
					continue;
				}
				for (int j = 0; j < list.Count && j < allEntryData.OverviewParam.Count; j++)
				{
					list[j] += allEntryData.OverviewParam[j];
				}
			}
		}
		return list;
	}

	public int GetEntriesOverviewIdCount(int overviewId)
	{
		int num = 0;
		for (int i = 0; i <= CurrentEntriesGroupIndex; i++)
		{
			foreach (RoguelikeEntryData allEntryData in EntriesDataGroupList[i].GetAllEntryDataList())
			{
				if (overviewId == allEntryData.OverviewId)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void InitFormation(RogueHotEntryInfo info, IReadOnlyList<int> validRoleList)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		VisibleRoleList = new List<int>((IEnumerable<int>)info.VisibleRoleIds);
		ValidRoleList = new List<int>();
		foreach (int validRole in validRoleList)
		{
			if (VisibleRoleList.Contains(validRole))
			{
				ValidRoleList.Add(validRole);
			}
		}
		RoleShowLevel = info.RoleShowLevel;
		foreach (int validRole2 in ValidRoleList)
		{
			Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(validRole2);
			if (!rogueCharacterConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)217, (ELogAuthor)38, "RoguelikeEntranceViewModel初始化失败,角色配置不存在", new ReadOnlySpan<(string, object)>(("RogueRoleId", (object)validRole2)));
				continue;
			}
			Dictionary<int, int> roleId2ValidRoleId = RoleId2ValidRoleId;
			RogueCharacter value = rogueCharacterConfig.Value;
			roleId2ValidRoleId[value.RoleId] = validRole2;
			Dictionary<int, int> roleTrialId2ValidRoleId = RoleTrialId2ValidRoleId;
			value = rogueCharacterConfig.Value;
			roleTrialId2ValidRoleId[value.TrialRoleId] = validRole2;
		}
		InitFormationIdList();
		ShowNewUnlockRole = HasNewUnlockRoleId();
	}

	private void InitFormationIdList()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		FormationIdList = new List<int>(new int[3]);
		List<int> player = LocalStorage.GetPlayer<List<int>>(ELocalStoragePlayerKey.RoguelikeFormationIdList);
		if (player == null)
		{
			return;
		}
		for (int i = 0; i < player.Count; i++)
		{
			int num = player[i];
			if (num == 0)
			{
				continue;
			}
			bool flag = RoleId2ValidRoleId.ContainsKey(num);
			bool flag2 = RoleTrialId2ValidRoleId.ContainsKey(num);
			if (!flag && !flag2)
			{
				player[i] = 0;
			}
			else if (RoleModel.Instance.IsMainRole(num))
			{
				if (num != RoleModel.Instance.GetCurSelectMainRoleId())
				{
					player[i] = 0;
				}
			}
			else
			{
				if (!flag2 || flag)
				{
					continue;
				}
				int id = RoleTrialId2ValidRoleId[num];
				Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(id);
				if (rogueCharacterConfig.HasValue)
				{
					RoleModel instance = RoleModel.Instance;
					RogueCharacter value = rogueCharacterConfig.Value;
					RoleInstance roleInstanceById = instance.GetRoleInstanceById(value.RoleId);
					if (roleInstanceById != null)
					{
						player[i] = roleInstanceById.GetRoleId();
					}
				}
			}
		}
		FormationIdList = new List<int>(player);
	}

	public void CacheRoleSelect()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoguelikeFormationIdList, FormationIdList);
	}

	public List<RoleDataBase> GetFormationRoleDataList()
	{
		HashSet<RoleDataBase> hashSet = new HashSet<RoleDataBase>();
		foreach (int validRole in ValidRoleList)
		{
			RoleDataBase roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(validRole);
			if (roguelikeRoleData != null && (!RoleModel.Instance.IsMainRole(roguelikeRoleData.GetRoleId()) || !roguelikeRoleData.IsTrialRole()))
			{
				hashSet.Add(roguelikeRoleData);
			}
		}
		return new List<RoleDataBase>(hashSet);
	}

	public List<TeamRoleSkillData> GetSupportCustomSkillShowData(int roleId)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		List<TeamRoleSkillData> list = new List<TeamRoleSkillData>();
		int num = (RoleId2ValidRoleId.TryGetValue(roleId, out var value) ? value : (RoleTrialId2ValidRoleId.TryGetValue(roleId, out var value2) ? value2 : 0));
		if (num == 0)
		{
			return new List<TeamRoleSkillData>();
		}
		Nullable val = RoguelikeConfig.Instance?.GetRogueCharacterConfig(num);
		if (!val.HasValue)
		{
			return new List<TeamRoleSkillData>();
		}
		RogueCharacter value3 = val.Value;
		foreach (int item in value3.SupportSkillListIter())
		{
			Nullable rogueSkillConfig = RoguelikeConfig.Instance.GetRogueSkillConfig(item);
			if (rogueSkillConfig.HasValue)
			{
				TeamRoleSkillData teamRoleSkillData = new TeamRoleSkillData();
				RogueSkill value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillName = value4.SkillName;
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillIcon = value4.Icon;
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillTypeText = ConfigMultiTextLang.GetLocalTextNew(value4.SkillTypeText, (string)null);
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillDesc = value4.SkillDesc;
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillDescNum = value4.SkillDescParam();
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillResume = value4.SkillResume;
				value4 = rogueSkillConfig.Value;
				teamRoleSkillData.SkillResumeNum = value4.SkillResumeParam();
				list.Add(teamRoleSkillData);
			}
		}
		return list;
	}

	public bool HasNewUnlockRoleId()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageSet serverStorageSet = (ServerStorageSet)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)36);
		foreach (int validRole in ValidRoleList)
		{
			Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(validRole);
			if (rogueCharacterConfig.HasValue)
			{
				RogueCharacter value = rogueCharacterConfig.Value;
				if (value.UnlockInst != 0 && !serverStorageSet.Has(validRole))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void CacheNewUnlockRoleId()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageSet serverStorageSet = (ServerStorageSet)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)36);
		foreach (int validRole in ValidRoleList)
		{
			Nullable rogueCharacterConfig = RoguelikeConfig.Instance.GetRogueCharacterConfig(validRole);
			if (rogueCharacterConfig.HasValue)
			{
				RogueCharacter value = rogueCharacterConfig.Value;
				if (value.UnlockInst != 0 && !serverStorageSet.Has(validRole))
				{
					serverStorageSet.Add(validRole);
				}
			}
		}
		ShowNewUnlockRole = false;
	}

	public (int, int)? GetNewUnlockEntriesGroupId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueInstConfig = RoguelikeConfig.Instance.GetRogueInstConfig(InstanceId);
		RogueInst value = rogueInstConfig.Value;
		if (value.FirstReadEntrys() != null)
		{
			value = rogueInstConfig.Value;
			if (value.FirstReadEntrysLength != 0)
			{
				ServerStorageMap serverStorageMap = (ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)37);
				int num = (serverStorageMap.Has(InstanceId) ? serverStorageMap.Get(InstanceId).GetValueOrDefault() : 0);
				if (num == 0)
				{
					value = rogueInstConfig.Value;
					int[] array = value.FirstReadEntrys();
					serverStorageMap.Set(InstanceId, array[1]);
					return (array[0], array[1]);
				}
				int num2 = -1;
				foreach (RoguelikeEntriesGroupData entriesDataGroup in EntriesDataGroupList)
				{
					if (entriesDataGroup.IsUnlock)
					{
						num2 = entriesDataGroup.Id;
					}
				}
				if (num2 == -1)
				{
					return null;
				}
				if (num == num2)
				{
					return null;
				}
				serverStorageMap.Set(InstanceId, num2);
				return (num, num2);
			}
		}
		return null;
	}
}
