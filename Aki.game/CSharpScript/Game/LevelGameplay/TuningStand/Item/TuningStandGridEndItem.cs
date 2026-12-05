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

public class TuningStandGridEndItem : TuningStandGridBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TuningStandGridEndItem _003C_003E4__this;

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
			TuningStandGridEndItem tuningStandGridEndItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					tuningStandGridEndItem.LineLeft = new TuningStandGridLine();
					tuningStandGridEndItem.LineRight = new TuningStandGridLine();
					tuningStandGridEndItem.LineTop = new TuningStandGridLine();
					tuningStandGridEndItem.LineBottom = new TuningStandGridLine();
					list.Add(tuningStandGridEndItem.LineLeft.CreateByActorAsync(((UActorComponent)tuningStandGridEndItem.GetItem(10)).GetOwner()));
					list.Add(tuningStandGridEndItem.LineRight.CreateByActorAsync(((UActorComponent)tuningStandGridEndItem.GetItem(11)).GetOwner()));
					list.Add(tuningStandGridEndItem.LineTop.CreateByActorAsync(((UActorComponent)tuningStandGridEndItem.GetItem(12)).GetOwner()));
					list.Add(tuningStandGridEndItem.LineBottom.CreateByActorAsync(((UActorComponent)tuningStandGridEndItem.GetItem(13)).GetOwner()));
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
				tuningStandGridEndItem.LineLeft.SetUiActive(visibility: true);
				tuningStandGridEndItem.LineRight.SetUiActive(visibility: true);
				tuningStandGridEndItem.LineTop.SetUiActive(visibility: true);
				tuningStandGridEndItem.LineBottom.SetUiActive(visibility: true);
				tuningStandGridEndItem.LineLeft.Refresh(isVisible: false);
				tuningStandGridEndItem.LineRight.Refresh(isVisible: false);
				tuningStandGridEndItem.LineTop.Refresh(isVisible: false);
				tuningStandGridEndItem.LineBottom.Refresh(isVisible: false);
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

	public TuningStandGridEndItem(TuningGridData data)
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
			(4, typeof(UUISprite)),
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
		GetItem(5).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		InitLongPress();
		InitGrid();
	}

	protected override void OnBeforeDestroy()
	{
		LineLeft = null;
		LineRight = null;
		LineTop = null;
		LineBottom = null;
	}

	protected override void OnResetGrid()
	{
		ResetLine();
		StopAllAnim();
		RefreshLine();
	}

	protected override void InitGrid()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Invalid comparison between Unknown and I4
		if (TuningStandDefine.gridSpriteMap.TryGetValue(GridType.Value, out string[] value))
		{
			CurSelected = false;
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(value[0]);
			SetSpriteByPath(resourcePath, GetSprite(1), setSize: false);
			SetSpriteByPath(resourcePath, GetSprite(3), setSize: false);
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(value[2]);
			SetSpriteByPath(resourcePath2, GetSprite(4), setSize: false);
			string resourcePath3 = UiResourceConfig.Instance.GetResourcePath(value[1]);
			SetSpriteByPath(resourcePath3, GetSprite(6), setSize: false);
			ETuningStandGridType gridType = Data.GridType;
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive((int)gridType == 2);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive((int)gridType == 4);
			}
			OnRefreshGrid();
		}
	}

	public override void OnRefreshGrid()
	{
		EGridBelongType state = Data.GetCurGridState().State;
		RefreshLine();
		if (state == EGridBelongType.Empty)
		{
			if (CurSelected)
			{
				CurSelected = false;
				StopAllAnim();
				SequencePlayer?.PlayLevelSequenceByName("Move");
			}
		}
		else if (!CurSelected)
		{
			CurSelected = true;
			StopAllAnim();
			SequencePlayer?.PlayLevelSequenceByName("Select");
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

	private void StopAllAnim()
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Move"))
		{
			SequencePlayer.StopSequenceByKey("Move");
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Select"))
		{
			SequencePlayer.StopSequenceByKey("Select");
		}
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

	public override void StartRevolving()
	{
		LineLeft.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineRight.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineTop.Refresh(isVisible: false, Data.GetCurGridState().State);
		LineBottom.Refresh(isVisible: false, Data.GetCurGridState().State);
	}
}
