using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMapView(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseMapView trapDefenseMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						trapDefenseMapView.MiniMap.CreateThenShowByActorAsync(((UActorComponent)trapDefenseMapView.GetItem(1)).GetOwner()),
						trapDefenseMapView.CampsiteHpPanel.CreateThenShowByActorAsync(((UActorComponent)trapDefenseMapView.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	public TrapDefenseMiniMapPanel MiniMap = new TrapDefenseMiniMapPanel();

	public TrapDefenseCampsiteHpPanel CampsiteHpPanel = new TrapDefenseCampsiteHpPanel();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshWaveTips();
		RefreshHpPanel();
	}

	protected override void OnBeforeShow()
	{
		CampsiteHpPanel.ShowBattleChildViewPanel();
	}

	protected override void OnAfterHide()
	{
		CampsiteHpPanel.HideBattleChildViewPanel();
	}

	protected override void OnBeforeDestroy()
	{
		MiniMap.Reset();
		CampsiteHpPanel.Reset();
	}

	private void RefreshWaveTips()
	{
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		TrapDefenseLevelData curInstToLevelData = instance.GetCurInstToLevelData();
		IReadOnlyList<TrapDefenseWave> trapDefenseWavesByLevelId = TrapDefenseConfig.Instance.GetTrapDefenseWavesByLevelId(curInstToLevelData.Id);
		long behaviorTreeVarToNumber = instance.BattleData.GetBehaviorTreeVarToNumber((ETrapDefenseSystemVarType)3);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "TowerDefense_Map_Progress_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { behaviorTreeVarToNumber, trapDefenseWavesByLevelId.Count }));
	}

	private void RefreshHpPanel()
	{
		FKSC_MiniMapContext[] entityPositions = KuroSimpleCombatController.Instance.GetEntityPositions();
		int trapDefenseWarningDistance = TrapDefenseConfig.Instance.GetTrapDefenseWarningDistance();
		bool warningItemActive = false;
		if (entityPositions != null && entityPositions.Length != 0)
		{
			FKSC_MiniMapContext[] array = entityPositions;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Distance <= (float)trapDefenseWarningDistance)
				{
					warningItemActive = true;
					break;
				}
			}
		}
		CampsiteHpPanel.SetWarningItemActive(warningItemActive);
		CampsiteHpPanel.SetLightItemActive(isActive: false);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
