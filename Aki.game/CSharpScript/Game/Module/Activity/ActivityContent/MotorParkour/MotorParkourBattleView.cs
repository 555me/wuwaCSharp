using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourBattleView : UiTickViewBase
{
	private class EComponents
	{
		public const int ItemMap = 0;

		public const int ItemMissionPanel = 1;

		public const int ItemRankPanel = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorParkourBattleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorParkourBattleView motorParkourBattleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorParkourBattleView.LevelData = motorParkourBattleView.OpenParam as MotorParkourLevelData;
					List<UniTask> list = new List<UniTask>();
					motorParkourBattleView.MapItem = new MotorParkourMapItem(motorParkourBattleView.LevelData);
					list.Add(motorParkourBattleView.MapItem.CreateThenShowByActorAsync(((UActorComponent)motorParkourBattleView.GetItem(0)).GetOwner()));
					motorParkourBattleView.MissionPanel = new MissionPanel();
					motorParkourBattleView.MissionPanel.OpenParam = EBattleUiChild.Mission;
					list.Add(motorParkourBattleView.MissionPanel.CreateThenShowByResourceIdAsync("UiItem_Mission", motorParkourBattleView.GetItem(1)));
					motorParkourBattleView.RankPanel = new MotorParkourRankPanel();
					motorParkourBattleView.RankPanel.SetUiActive(visibility: false);
					list.Add(motorParkourBattleView.RankPanel.CreateByActorAsync(((UActorComponent)motorParkourBattleView.GetItem(2)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.DriveMotorcycle, new List<EBattleUiChild> { EBattleUiChild.Mission }, bVisible: false);
				BaseBehaviorTree baseBehaviorTree = InstanceDungeonModel.Instance.GetInstanceDungeonInfo()?.Tree;
				if (baseBehaviorTree != null)
				{
					baseBehaviorTree.SetTrack(value: false);
					baseBehaviorTree.SetTrack(value: true);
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

	private MotorParkourLevelData LevelData;

	private MotorParkourMapItem MapItem;

	private MissionPanel MissionPanel;

	private MotorParkourRankPanel RankPanel;

	public MotorParkourBattleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, float>(EEventName.MotorParkourFinishLap, OnMotorParkourFinishLap);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, float>(EEventName.MotorParkourFinishLap, OnMotorParkourFinishLap);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float delta)
	{
		MissionPanel.OnTickBattleChildViewPanel(delta);
		MapItem.UpdatePlayerPosition();
	}

	protected override void OnBeforeDestroy()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.DriveMotorcycle, new List<EBattleUiChild> { EBattleUiChild.Mission }, bVisible: true);
		MissionPanel.Reset();
	}

	private void OnMotorParkourFinishLap(int lap, float time)
	{
		List<MotorParkourRankData> lapRankList = LevelData.GetLapRankList(lap, time);
		RankPanel.RefreshRankList(lapRankList);
	}
}
