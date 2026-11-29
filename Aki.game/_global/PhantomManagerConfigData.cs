using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class PhantomManagerConfigData
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoApplyOpera_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IPhantomManagerApplySettingDetailInfo applyData;

		private int[] _003CdiscardList_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0199;
					}
					_003CdiscardList_003E5__2 = new int[applyData.DiscardList.Count];
					for (int i = 0; i < applyData.DiscardList.Count; i++)
					{
						_003CdiscardList_003E5__2[i] = applyData.DiscardList[i].GetUniqueId();
					}
					int[] array = new int[applyData.LockList.Count];
					for (int j = 0; j < applyData.LockList.Count; j++)
					{
						array[j] = applyData.LockList[j].GetUniqueId();
					}
					if (array.Length == 0)
					{
						goto IL_012d;
					}
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(array, (PhantomBatchOper)0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoApplyOpera_003Ed__25>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					goto IL_012d;
				}
				result = false;
				goto end_IL_0007;
				IL_0199:
				if (val.GetResult())
				{
					goto IL_01a6;
				}
				result = false;
				goto end_IL_0007;
				IL_01a6:
				result = true;
				goto end_IL_0007;
				IL_012d:
				if (_003CdiscardList_003E5__2.Length != 0)
				{
					val = InventoryController.Instance.PhantomFuncValueBatchRequest(_003CdiscardList_003E5__2, (PhantomBatchOper)1).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoApplyOpera_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_0199;
				}
				goto IL_01a6;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdiscardList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdiscardList_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResetAllFetterOpen_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool needResetConfig;

		public PhantomManagerConfigData _003C_003E4__this;

		private List<int> _003CfetterIdList_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManagerConfigData phantomManagerConfigData = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				if (num != 1)
				{
					_003CfetterIdList_003E5__2 = new List<int>();
					IEnumerator<PhantomFetterGroup> enumerator = PhantomBattleConfig.Instance.GetPhantomFetterGroupList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomFetterGroup current = enumerator.Current;
							_003CfetterIdList_003E5__2.Add(current.Id);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					if (needResetConfig)
					{
						val = PhantomBattleController.Instance.RequestPhBaPlanSaveUsePlan(isReset: true, new HashSet<int>()).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetAllFetterOpen_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_00dc;
					}
					List<int> fetterIdList = new List<int>(phantomManagerConfigData.IsUsingMap.Keys);
					val = PhantomBattleController.Instance.RequestPhBaPlanSetPlanStatus(fetterIdList, isOpen: false).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetAllFetterOpen_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				phantomManagerConfigData.DoLogReport(_003CfetterIdList_003E5__2);
				result2 = result;
				goto end_IL_000e;
				IL_00dc:
				bool result3 = val.GetResult();
				phantomManagerConfigData.DoLogReport(_003CfetterIdList_003E5__2);
				result2 = result3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfetterIdList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfetterIdList_003E5__2 = null;
			_003C_003Et__builder.SetResult(result2);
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

	protected readonly Dictionary<int, PhantomManagerConfigFetterData> FetterMap = new Dictionary<int, PhantomManagerConfigFetterData>();

	public Dictionary<int, bool> IsUsingMap = new Dictionary<int, bool>();

	public string SelfPhantomConfigCode = string.Empty;

	public bool PhantomSelfConfigNeedUpdate;

	public bool DownFiveStarSwitch;

	public HashSet<EConfirmBoxConfigId> ConfirmBoxLoginSet = new HashSet<EConfirmBoxConfigId>();

	public EPhantomManagerEditCloseState ConfigViewEditCloseSelect;

	public EPhantomManagerEditCloseState ConfigViewShareUpdateSelect;

	public long LastSharedCheckTime;

	protected readonly Dictionary<int, Dictionary<int, HashSet<int>>> RecommendAllDiscardMap = new Dictionary<int, Dictionary<int, HashSet<int>>>();

	public void UpdateFetterMap(IEnumerable<PhBaOneSuitPlan> fetterData)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaOneSuitPlan fetterDatum in fetterData)
		{
			int suitId = fetterDatum.SuitId;
			hashSet.Add(suitId);
			if (!FetterMap.ContainsKey(suitId))
			{
				FetterMap[suitId] = new PhantomManagerConfigFetterData(suitId);
			}
			UpdateFetterUsing(suitId, fetterDatum.IsOpen);
			FetterMap[suitId].UpdateMainPropMap((IEnumerable<PhBaOneCostPlan>)fetterDatum.OneCostList);
		}
		foreach (KeyValuePair<int, PhantomManagerConfigFetterData> item in FetterMap)
		{
			if (!hashSet.Contains(item.Key))
			{
				UpdateFetterUsing(item.Key, isOpen: false);
				item.Value.UpdateMainPropMap(new List<PhBaOneCostPlan>());
			}
		}
	}

	public void CacheShareFetterMap(IEnumerable<PhBaOneSuitPlan> fetterData)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (PhBaOneSuitPlan fetterDatum in fetterData)
		{
			int suitId = fetterDatum.SuitId;
			hashSet.Add(suitId);
			if (!FetterMap.ContainsKey(suitId))
			{
				FetterMap[suitId] = new PhantomManagerConfigFetterData(suitId);
			}
			FetterMap[suitId].CacheSharePropMap((IEnumerable<PhBaOneCostPlan>)fetterDatum.OneCostList);
		}
		foreach (KeyValuePair<int, PhantomManagerConfigFetterData> item in FetterMap)
		{
			if (!hashSet.Contains(item.Key))
			{
				item.Value.CacheSharePropMap(new List<PhBaOneCostPlan>());
			}
		}
	}

	public void UpdateFetterUsing(int fetterId, bool isOpen)
	{
		IsUsingMap[fetterId] = isOpen;
	}

	public bool CheckHasInited()
	{
		return FetterMap.Count > 0;
	}

	public EPhantomManagerConfigState GetPropCurrentState(IPhantomManagerConfigNewSettingDetailInfo data)
	{
		if (!FetterMap.TryGetValue(data.FetterId, out PhantomManagerConfigFetterData value))
		{
			return EPhantomManagerConfigState.Default;
		}
		return value.GetPropCurrentState(data);
	}

	public void SetPropCurrentState(IPhantomManagerConfigNewSettingDetailInfo data, EPhantomManagerConfigState state, bool isCache)
	{
		if (!FetterMap.ContainsKey(data.FetterId))
		{
			FetterMap[data.FetterId] = new PhantomManagerConfigFetterData(data.FetterId);
		}
		FetterMap[data.FetterId].SetPropState(data, state, isCache);
	}

	public void DoCacheDataUpdate(bool apply)
	{
		foreach (KeyValuePair<int, PhantomManagerConfigFetterData> item in FetterMap)
		{
			item.Value.DoCacheDataUpdate(apply);
		}
	}

	public PhBaOneAllSuitPlan? GetCacheStateProto()
	{
		PhBaOneAllSuitPlan val = PhBaOneAllSuitPlan.Create();
		bool flag = false;
		foreach (KeyValuePair<int, PhantomManagerConfigFetterData> item3 in FetterMap)
		{
			(bool, PhBaOneSuitPlan) cacheProtoData = item3.Value.GetCacheProtoData();
			bool item = cacheProtoData.Item1;
			PhBaOneSuitPlan item2 = cacheProtoData.Item2;
			flag |= item;
			if (item2.OneCostList.Count != 0)
			{
				val.SuitPlanList.Add(item2);
			}
		}
		if (!flag)
		{
			return null;
		}
		return val;
	}

	public void ResetFetterConfig(int fetterId)
	{
		if (FetterMap.TryGetValue(fetterId, out PhantomManagerConfigFetterData value))
		{
			value.ResetFetterConfig();
		}
	}

	public bool CheckEditFetterConfigRecommendDirty(int fetterId)
	{
		if (!FetterMap.ContainsKey(fetterId))
		{
			FetterMap[fetterId] = new PhantomManagerConfigFetterData(fetterId);
		}
		return FetterMap[fetterId].GetEditFetterConfigRecommendDirty();
	}

	public bool SetFetterConfigRecommend(int fetterId)
	{
		if (!FetterMap.ContainsKey(fetterId))
		{
			FetterMap[fetterId] = new PhantomManagerConfigFetterData(fetterId);
		}
		return FetterMap[fetterId].SetFetterConfigRecommend();
	}

	public bool GetFetterConfigIsOpen(int fetterId)
	{
		bool value;
		return IsUsingMap.TryGetValue(fetterId, out value) & value;
	}

	[AsyncStateMachine(typeof(_003CResetAllFetterOpen_003Ed__22))]
	public UniTask<bool> ResetAllFetterOpen(bool needResetConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetAllFetterOpen_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.needResetConfig = needResetConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetAllFetterOpen_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool CheckDirty()
	{
		bool flag = false;
		foreach (KeyValuePair<int, PhantomManagerConfigFetterData> item in FetterMap)
		{
			flag |= item.Value.GetCacheProtoData().Item1;
		}
		return flag;
	}

	public IPhantomManagerApplySettingDetailInfo GetPhantomPlanMatchApplyData()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		PhantomManagerApplySettingDetailInfo phantomManagerApplySettingDetailInfo = new PhantomManagerApplySettingDetailInfo();
		foreach (PhantomItemData phantomItemData in InventoryModel.Instance.GetPhantomItemDataList())
		{
			int uniqueId = phantomItemData.GetUniqueId();
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			bool flag = DownFiveStarSwitch && phantomBattleData.GetQuality() < 5;
			PhantomFetterGroup value = phantomItemData.GetFetterGroupConfig().Value;
			int id = value.Id;
			if (!(!phantomBattleData.GetVisionNoCultivated() | flag) && IsUsingMap.TryGetValue(id, out var value2) && value2)
			{
				int id2 = phantomBattleData.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType)[0].Id;
				PhantomManagerConfigNewSettingDetailInfo data = new PhantomManagerConfigNewSettingDetailInfo
				{
					FetterId = id,
					Cost = phantomBattleData.GetCost(),
					MainPropId = id2,
					IsEdit = true
				};
				EPhantomManagerConfigState propCurrentState = GetPropCurrentState(data);
				if (propCurrentState == EPhantomManagerConfigState.Discard && !phantomItemData.GetIsDeprecated())
				{
					phantomManagerApplySettingDetailInfo.DiscardList.Add(phantomItemData);
				}
				else if (propCurrentState == EPhantomManagerConfigState.Lock && !phantomItemData.GetIsLock())
				{
					phantomManagerApplySettingDetailInfo.LockList.Add(phantomItemData);
				}
			}
		}
		return phantomManagerApplySettingDetailInfo;
	}

	[AsyncStateMachine(typeof(_003CDoApplyOpera_003Ed__25))]
	public UniTask<bool> DoApplyOpera(IPhantomManagerApplySettingDetailInfo applyData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoApplyOpera_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.applyData = applyData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoApplyOpera_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public List<PhantomItemData> GetPhantomSmartDiscardUserPlan()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData phantomItemData in InventoryModel.Instance.GetPhantomItemDataList())
		{
			if (phantomItemData.GetIsLock())
			{
				continue;
			}
			int uniqueId = phantomItemData.GetUniqueId();
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomFetterGroup value = phantomItemData.GetFetterGroupConfig().Value;
			int id = value.Id;
			if (IsUsingMap.TryGetValue(id, out var value2) && value2 && IsPhantomSmartPlanDataValid(phantomBattleData))
			{
				int id2 = phantomBattleData.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType)[0].Id;
				PhantomManagerConfigNewSettingDetailInfo data = new PhantomManagerConfigNewSettingDetailInfo
				{
					FetterId = id,
					Cost = phantomBattleData.GetCost(),
					MainPropId = id2,
					IsEdit = true
				};
				if (GetPropCurrentState(data) == EPhantomManagerConfigState.Discard && !phantomItemData.GetIsDeprecated())
				{
					list.Add(phantomItemData);
				}
			}
		}
		return list;
	}

	public List<PhantomItemData> GetPhantomSmartDiscardRecommendPlan()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomItemData> list = new List<PhantomItemData>();
		if (RecommendAllDiscardMap.Count == 0)
		{
			foreach (PhantomManagePlanV2 item in PhantomBattleConfig.Instance.GetPhantomManagerPlanAll())
			{
				PhantomManagePlanV2 current = item;
				if (current.DiscardGroupLength != 0)
				{
					if (!RecommendAllDiscardMap.ContainsKey(current.FetterId))
					{
						RecommendAllDiscardMap[current.FetterId] = new Dictionary<int, HashSet<int>>();
					}
					RecommendAllDiscardMap[current.FetterId][current.Cost] = new HashSet<int>(current.GetDiscardGroupBytes().ToArray());
				}
			}
		}
		foreach (PhantomItemData phantomItemData in InventoryModel.Instance.GetPhantomItemDataList())
		{
			if (phantomItemData.GetIsLock())
			{
				continue;
			}
			int uniqueId = phantomItemData.GetUniqueId();
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
			PhantomFetterGroup value = phantomItemData.GetFetterGroupConfig().Value;
			int id = value.Id;
			if (!IsPhantomSmartPlanDataValid(phantomBattleData))
			{
				continue;
			}
			int cost = phantomBattleData.GetCost();
			if (RecommendAllDiscardMap.TryGetValue(id, out Dictionary<int, HashSet<int>> value2) && value2.TryGetValue(cost, out var value3))
			{
				int id2 = phantomBattleData.GetMainPropShowAttributeList(CommonComponentDefine.EAttributeType.PhantomType)[0].Id;
				if (value3.Contains(id2))
				{
					list.Add(phantomItemData);
				}
			}
		}
		return list;
	}

	public void DoLogReport(List<int> fetterList, bool isRecommendAll = false)
	{
		foreach (int fetter in fetterList)
		{
			PhantomDiscardLockPlanReport phantomDiscardLockPlanReport = new PhantomDiscardLockPlanReport();
			FetterMap.TryGetValue(fetter, out PhantomManagerConfigFetterData value);
			phantomDiscardLockPlanReport.i_suit_id = fetter;
			phantomDiscardLockPlanReport.i_success = (GetFetterConfigIsOpen(fetter) ? 1 : 0);
			phantomDiscardLockPlanReport.i_type = ((value != null && !value.GetEditFetterConfigRecommendDirty()) ? 1 : 0);
			phantomDiscardLockPlanReport.i_if_finish = (isRecommendAll ? 1 : 0);
			if (value != null)
			{
				phantomDiscardLockPlanReport.o_setting_plan = value.GetLogReport();
			}
			LogReportController.Instance.LogReport(phantomDiscardLockPlanReport);
		}
	}

	private bool IsPhantomSmartPlanDataValid(PhantomBattleData phantomBattleData)
	{
		if (!phantomBattleData.GetVisionNoCultivated())
		{
			return false;
		}
		if (phantomBattleData.GetIsDeprecated())
		{
			return false;
		}
		if (PhantomBattleController.Instance.CheckIsEquip(phantomBattleData.GetUniqueId()))
		{
			return false;
		}
		return true;
	}
}
