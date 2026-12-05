using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Item;

public class TuningStandGridNumItem : TuningStandGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandGridNumItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TuningStandGridNumItem tuningStandGridNumItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					tuningStandGridNumItem.LineLeft = new TuningStandGridLine();
					tuningStandGridNumItem.LineRight = new TuningStandGridLine();
					tuningStandGridNumItem.LineTop = new TuningStandGridLine();
					tuningStandGridNumItem.LineBottom = new TuningStandGridLine();
					list.Add(tuningStandGridNumItem.LineLeft.CreateByActorAsync(((UActorComponent)tuningStandGridNumItem.GetItem(10)).GetOwner()));
					list.Add(tuningStandGridNumItem.LineRight.CreateByActorAsync(((UActorComponent)tuningStandGridNumItem.GetItem(11)).GetOwner()));
					list.Add(tuningStandGridNumItem.LineTop.CreateByActorAsync(((UActorComponent)tuningStandGridNumItem.GetItem(12)).GetOwner()));
					list.Add(tuningStandGridNumItem.LineBottom.CreateByActorAsync(((UActorComponent)tuningStandGridNumItem.GetItem(13)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				tuningStandGridNumItem.LineLeft.SetUiActive(visibility: true);
				tuningStandGridNumItem.LineRight.SetUiActive(visibility: true);
				tuningStandGridNumItem.LineTop.SetUiActive(visibility: true);
				tuningStandGridNumItem.LineBottom.SetUiActive(visibility: true);
				tuningStandGridNumItem.LineLeft.Refresh(isVisible: false);
				tuningStandGridNumItem.LineRight.Refresh(isVisible: false);
				tuningStandGridNumItem.LineTop.Refresh(isVisible: false);
				tuningStandGridNumItem.LineBottom.Refresh(isVisible: false);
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

	private LongPressButtonItem? LongPress;

	protected LevelSequencePlayer? SequencePlayer;

	private TuningStandGridLine? LineLeft;

	private TuningStandGridLine? LineRight;

	private TuningStandGridLine? LineTop;

	private TuningStandGridLine? LineBottom;

	public TuningStandGridNumItem(TuningGridData data)
		: base(data)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIExtendToggle)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		InitLongPress();
		GetItem(4).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		InitGrid();
	}

	protected override void OnBeforeDestroy()
	{
		LineLeft = null;
		LineRight = null;
		LineTop = null;
		LineBottom = null;
	}

	protected override void InitGrid()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (TuningStandDefine.gridSpriteMap.TryGetValue(GridType.Value, out string[] value))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value[0]);
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(value[2]);
			SetSpriteByPath(resourcePath2, GetSprite(3), setSize: false);
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(value[1]);
			SetSpriteByPath(resourcePath3, GetSprite(6), setSize: false);
			OnRefreshGrid();
		}
	}

	protected override void OnResetGrid()
	{
		ResetLine();
		OnRefreshGrid();
	}

	public override void OnRefreshGrid()
	{
		EGridBelongType state = Data.GetCurGridState().State;
		RefreshLine();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(state == EGridBelongType.Empty);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(state == EGridBelongType.Type1);
		}
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(state == EGridBelongType.Type2);
		}
	}

	protected override void OnToggleHover()
	{
		switch (TuningStandModel.Instance.OnHover(Data))
		{
		case EGridCheckReturnState.Error:
		{
			UUIItem? item = GetItem(8);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			TuningStandModel.Instance.TryStartBubbleFlow((ETuningStandBubbleTriggerType)2);
			break;
		}
		case EGridCheckReturnState.Valid:
			OnRefreshGrid();
			break;
		}
	}

	protected override void OnToggleUnHover()
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnTogglePress()
	{
		TuningStandModel.Instance.OnPress(Data);
	}

	protected override void OnToggleRelease()
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TuningStandModel.Instance.OnRelease(Data);
	}

	protected override void OnToggleCancel()
	{
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TuningStandModel.Instance.OnRelease(Data);
	}

	protected void InitLongPress()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		LongPress = new LongPressButtonItem(null, LongPressButtonItem.ELongPressConfigId.LongPressOne);
		LongPress.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetExtendToggle(9)), null, OnTogglePress, OnToggleRelease, OnToggleCancel);
		GetExtendToggle(9).OnHover.Add((Action)OnToggleHover);
		GetExtendToggle(9).OnUnHover.Add((Action)OnToggleUnHover);
	}

	public override void PlayInAnim(float dist)
	{
		SequencePlayer?.PlayOrReplaySequenceByName("In", blockClick: true, dist / 10f + 1f);
	}

	private void RefreshLine()
	{
		ETuningStandPrevDirect prevDirection = GetPrevDirection();
		LineLeft.Refresh(prevDirection == ETuningStandPrevDirect.Left, Data.GetCurGridState().State);
		LineRight.Refresh(prevDirection == ETuningStandPrevDirect.Right, Data.GetCurGridState().State);
		LineTop.Refresh(prevDirection == ETuningStandPrevDirect.Top, Data.GetCurGridState().State);
		LineBottom.Refresh(prevDirection == ETuningStandPrevDirect.Bottom, Data.GetCurGridState().State);
	}

	private void ResetLine()
	{
		LineLeft.HideLine();
		LineRight.HideLine();
		LineTop.HideLine();
		LineBottom.HideLine();
	}

	public override void OnLinkMiss(bool isEnd)
	{
		if (isEnd)
		{
			SequencePlayer?.PlayOrReplaySequenceByName("Loop");
			return;
		}
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Loop"))
		{
			SequencePlayer?.StopSequenceByKey("Loop", needEvent: false, toLastFrame: true);
		}
	}

	public override void StartRevolving()
	{
		LineLeft.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineRight.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineTop.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineBottom.Refresh(isVisible: false, Data.GetCurGridState().State);
	}
}
