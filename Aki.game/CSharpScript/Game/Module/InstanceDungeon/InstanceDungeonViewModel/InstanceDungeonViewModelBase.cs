using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonComponentModel;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public abstract class InstanceDungeonViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestServerData_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InstanceDungeonViewModelBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InstanceDungeonViewModelBase instanceDungeonViewModelBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = instanceDungeonViewModelBase.OnRequestServerData();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestServerData_003Ed__16>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	protected InstanceDungeonEntranceView View;

	public int EntranceId;

	public int[] InstanceIdList = Array.Empty<int>();

	public Dictionary<int, List<int>> InstanceByTitleMap = new Dictionary<int, List<int>>();

	private InstanceDungeonEntranceViewGetterData? GetterData;

	public virtual RankTimeItemModelBase? RankItemModel { get; set; }

	public InstanceDungeonViewModelBase()
	{
		EntranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
		InitInstanceData();
		InitGetterData();
	}

	private void InitInstanceData()
	{
		InstanceByTitleMap = GetInstanceByTitleMap();
		foreach (KeyValuePair<int, List<int>> item in InstanceByTitleMap)
		{
			item.Deconstruct(out var key, out var value);
			List<int> list = value;
			int[] instanceIdList = InstanceIdList;
			value = list;
			key = 0;
			int[] array = new int[instanceIdList.Length + value.Count];
			ReadOnlySpan<int> readOnlySpan = new ReadOnlySpan<int>(instanceIdList);
			readOnlySpan.CopyTo(new Span<int>(array).Slice(key, readOnlySpan.Length));
			key += readOnlySpan.Length;
			Span<int> span = CollectionsMarshal.AsSpan(value);
			span.CopyTo(new Span<int>(array).Slice(key, span.Length));
			key += span.Length;
			InstanceIdList = array;
		}
	}

	private void InitGetterData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntrance value = InstanceDungeonEntranceConfig.Instance.GetConfig(EntranceId).Value;
		EInstanceEntranceFlowType flowId = (EInstanceEntranceFlowType)value.FlowId;
		InstanceDungeonMapDefine.InstanceDungeonEntranceViewGetterDataMap.TryGetValue(flowId, out GetterData);
	}

	public void RegisterView(InstanceDungeonEntranceView view)
	{
		View = view;
	}

	public virtual UniTask OnBeforeStartAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual void OnBeforeHide()
	{
	}

	public virtual void OnBeforeDestroy()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestServerData_003Ed__16))]
	public UniTask RequestServerData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestServerData_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestServerData_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SortInstanceArray(List<int> instanceArray)
	{
		OnSortInstanceArray(instanceArray);
	}

	public virtual (InstanceDetectionDynamicData[], int) GetDiyInstanceDetectionDynamicData(int currentSeriesId, int currentInstanceId)
	{
		return (Array.Empty<InstanceDetectionDynamicData>(), 0);
	}

	public string GetInstanceItemTextureBg(int instanceId)
	{
		return OnGetInstanceItemTextureBg(instanceId);
	}

	public bool CheckInstanceUnlock(int instanceId)
	{
		return OnCheckInstanceUnlock(instanceId);
	}

	public TableTextArgNew? GetUnlockConditionTextId(int instanceId)
	{
		return OnGetUnlockConditionTextId(instanceId);
	}

	public bool IsFinishInstance(int instanceId)
	{
		return OnIsFinishInstance(instanceId);
	}

	public string GetInstanceDetectItemIcon(int instanceId)
	{
		return OnGetInstanceDetectItemIcon(instanceId);
	}

	public InstanceDungeonEntranceViewSelectData? GetDefaultSelectData()
	{
		return OnGetDefaultSelectData();
	}

	public bool CheckNeedOnTimer(int instanceId)
	{
		return OnCheckNeedOnTimer(instanceId);
	}

	public void TimerRefreshFunction(float delta)
	{
		OnTimerRefreshFunction(delta);
	}

	public bool CheckInstanceItemHasRedDot(int instanceId)
	{
		return OnCheckInstanceHasRedDot(instanceId);
	}

	protected virtual void OnSortInstanceArray(List<int> instanceArray)
	{
	}

	protected virtual string OnGetInstanceItemTextureBg(int instanceId)
	{
		return "T_TogListNor";
	}

	protected virtual Dictionary<int, List<int>> GetInstanceByTitleMap()
	{
		Dictionary<int, int>? sortedByTitleEntranceInstanceIdList = InstanceDungeonEntranceModel.Instance.GetSortedByTitleEntranceInstanceIdList(EntranceId);
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (var (item, key) in sortedByTitleEntranceInstanceIdList)
		{
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<int>());
			}
			value.Add(item);
		}
		return dictionary;
	}

	protected virtual bool OnCheckInstanceUnlock(int instanceId)
	{
		return InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instanceId);
	}

	protected virtual TableTextArgNew? OnGetUnlockConditionTextId(int instanceId)
	{
		string unlockConditionGroupHintText = InstanceDungeonConfig.Instance.GetUnlockConditionGroupHintText(instanceId);
		if (!string.IsNullOrEmpty(unlockConditionGroupHintText))
		{
			return new TableTextArgNew(unlockConditionGroupHintText);
		}
		return null;
	}

	protected virtual bool OnIsFinishInstance(int instanceId)
	{
		return ExchangeRewardModel.Instance.IsFinishInstance(instanceId);
	}

	protected virtual string OnGetInstanceDetectItemIcon(int instanceId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		return value.DifficultyIcon;
	}

	protected virtual InstanceDungeonEntranceViewSelectData? OnGetDefaultSelectData()
	{
		if (GetterData?.DefaultSelectDataGetter == null)
		{
			return null;
		}
		return GetterData.DefaultSelectDataGetter(InstanceByTitleMap) as InstanceDungeonEntranceViewSelectData;
	}

	protected virtual bool OnCheckNeedOnTimer(int instanceId)
	{
		return false;
	}

	protected virtual void OnTimerRefreshFunction(float delta)
	{
	}

	protected virtual bool OnCheckInstanceHasRedDot(int instanceId)
	{
		return false;
	}

	protected virtual UniTask OnRequestServerData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
