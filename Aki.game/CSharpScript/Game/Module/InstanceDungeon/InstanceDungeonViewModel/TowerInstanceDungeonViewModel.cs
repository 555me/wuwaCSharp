using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonComponentModel;
using CSharpScript.Game.Module.TowerDefence;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;

public class TowerInstanceDungeonViewModel : InstanceDungeonViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnRequestServerData_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerInstanceDungeonViewModel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerInstanceDungeonViewModel towerInstanceDungeonViewModel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(towerInstanceDungeonViewModel.EntranceId);
					TowerDefenseController instance = TowerDefenseController.Instance;
					TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
					UniTask val = instance.RequestSelfRankData(value.ActivityId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnRequestServerData_003Ed__13>(ref val2, ref this);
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

	public override RankTimeItemModelBase? RankItemModel { get; set; } = new TowerDefenseRankTimeModel();

	protected override Dictionary<int, List<int>> GetInstanceByTitleMap()
	{
		Dictionary<int, int>? sortedByTitleEntranceInstanceIdList = TowerDefenseModel.Instance.GetSortedByTitleEntranceInstanceIdList();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, int> item in sortedByTitleEntranceInstanceIdList)
		{
			item.Deconstruct(out var key, out var value);
			int num = key;
			int key2 = value;
			if (!dictionary.TryGetValue(key2, out var value2))
			{
				value2 = (dictionary[key2] = new List<int>());
			}
			List<int> list2 = dictionary[key2];
			value = 1 + list2.Count;
			List<int> list3 = new List<int>(value);
			CollectionsMarshal.SetCount(list3, value);
			Span<int> span = CollectionsMarshal.AsSpan(list3);
			key = 0;
			Span<int> span2 = CollectionsMarshal.AsSpan(list2);
			span2.CopyTo(span.Slice(key, span2.Length));
			key += span2.Length;
			span[key] = num;
			dictionary[key2] = list3;
		}
		return dictionary;
	}

	protected override void OnSortInstanceArray(List<int> instanceArray)
	{
		instanceArray.Sort((int aInstanceId, int bInstanceId) =>
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(aInstanceId);
			Nullable towerDefenseInstanceByInstance2 = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(bInstanceId);
			if (towerDefenseInstanceByInstance.HasValue && towerDefenseInstanceByInstance2.HasValue)
			{
				TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
				int difficulty = value.Difficulty;
				value = towerDefenseInstanceByInstance2.Value;
				return difficulty - value.Difficulty;
			}
			return 0;
		});
	}

	protected override string OnGetInstanceItemTextureBg(int instanceId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		if (towerDefenseInstanceByInstance.HasValue)
		{
			TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
			if (value.IsDifficult)
			{
				return "T_TogHoldDeathmatch";
			}
		}
		return "T_TogListNor";
	}

	protected override TableTextArgNew? OnGetUnlockConditionTextId(int instanceId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int[] unlockCondition = InstanceDungeonConfig.Instance.GetUnlockCondition(instanceId);
		Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(unlockCondition[2]);
		ParsedTowerDefenseMsg phantomMessageCache = TowerDefenseModel.Instance.PhantomMessageCache;
		TowerDefenceInstance value = towerDefenseConfigById.Value;
		if (!phantomMessageCache.IsStageUnLocked(value.InstanceId))
		{
			string text = TowerDefenseController.Instance.BuildInstanceCountDownTextParam(instanceId);
			if (text != null)
			{
				return new TableTextArgNew("OnlineGymnasium_LevelRst", new _003C_003Ez__ReadOnlySingleElementList<object>(text));
			}
			return null;
		}
		return new TableTextArgNew("OnlineGymnasium_LevelRst");
	}

	protected override bool OnIsFinishInstance(int instanceId)
	{
		return TowerDefenseController.Instance.CheckInstancePassedByInstanceId(instanceId);
	}

	protected override string OnGetInstanceDetectItemIcon(int instanceId)
	{
		return "";
	}

	protected override InstanceDungeonEntranceViewSelectData? OnGetDefaultSelectData()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (TowerDefenseController.Instance.CheckInUiFlow())
		{
			int suitableInstanceId = TowerDefenseController.Instance.GetSuitableInstanceId();
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(suitableInstanceId);
			if (config.HasValue)
			{
				InstanceDungeonEntranceViewSelectData instanceDungeonEntranceViewSelectData = new InstanceDungeonEntranceViewSelectData
				{
					InstanceId = suitableInstanceId
				};
				InstanceDungeon value = config.Value;
				instanceDungeonEntranceViewSelectData.SeriesId = value.Title;
				return instanceDungeonEntranceViewSelectData;
			}
		}
		return null;
	}

	protected override bool OnCheckNeedOnTimer(int instanceId)
	{
		if (TowerDefenseController.Instance.CheckInUiFlow())
		{
			return !TowerDefenseController.Instance.CheckIsInstanceUnlock(instanceId);
		}
		return false;
	}

	protected override void OnTimerRefreshFunction(float delta)
	{
		View.RefreshTowerDefenseInstance();
	}

	[AsyncStateMachine(typeof(_003COnRequestServerData_003Ed__13))]
	protected override UniTask OnRequestServerData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnRequestServerData_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnRequestServerData_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override bool OnCheckInstanceHasRedDot(int instanceId)
	{
		return TowerDefenseModel.Instance.CheckTowerDefenseInstanceHasRedDot(instanceId);
	}
}
