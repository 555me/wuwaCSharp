using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BossPilingTopItem : BattleVisibleChildView
{
	private enum EChildType
	{
		BtnCollection,
		PnlMissionContent
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingTopItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingTopItem bossPilingTopItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (bossPilingTopItem.SeqEndState == 0 || (bossPilingTopItem.ParentLogic != null && bossPilingTopItem.ParentLogic.WaitToDestroy))
				{
					bossPilingTopItem.SeqEndState = 1;
					UniTask val2 = bossPilingTopItem.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BossPilingTopItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BossPilingTopItem bossPilingTopItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				bool flag = true;
				Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
				if (instanceDungeon.HasValue)
				{
					BossPilingModel instance = BossPilingModel.Instance;
					InstanceDungeon value = instanceDungeon.Value;
					flag = instance.GetLevelIdAndHalfByInstId(value.Id).Item2;
				}
				BattleUiControl.OffsetMissionAnchor(ConfigCommonParamById.GetFloatConfig(flag ? "OffsetMissionUiOnBossPiling" : "OffsetMissionUiOnBossPiling2").Value);
				if (bossPilingTopItem.SeqStartState == 0)
				{
					bossPilingTopItem.SeqStartState = 1;
					UniTask val2 = bossPilingTopItem.LevelSequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00f3;
				}
				goto end_IL_000e;
				IL_00f3:
				val.GetResult();
				end_IL_000e:;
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private int SeqStartState;

	private int SeqEndState = 1;

	public UiPanelBase? ParentLogic;

	private bool IsPendingLoaded;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickCollection));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitChildType(EBattleUiChild.BossPiling);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TryShow();
	}

	protected override void OnBeforeDestroy()
	{
		BattleUiControl.OffsetMissionAnchor(-1f);
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		RemoveEvent();
		base.OnBeforeDestroy();
	}

	public override void ShowBattleVisibleChildView(bool checkVisible = false)
	{
		if (!IsPendingLoaded)
		{
			base.ShowBattleVisibleChildView(checkVisible);
		}
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__9))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__10))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void TryShow()
	{
		if (!IsPendingLoaded)
		{
			if (GameModeModel.Instance.Loading)
			{
				IsPendingLoaded = true;
				EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
			}
			else
			{
				ShowInner();
			}
		}
	}

	private void RemoveEvent()
	{
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, OnWorldDoneAndCloseLoading))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		IsPendingLoaded = false;
		SeqStartState = 0;
		RemoveEvent();
		ShowInner();
	}

	private void ShowInner()
	{
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Default, EBattleUiChild.BossPiling, bVisible: true);
		ShowBattleVisibleChildView();
	}

	public void StartShow()
	{
		if (RootItem != null && !RootItem.bIsUIActive)
		{
			SeqStartState = 0;
		}
		TryShow();
	}

	public void EndShow()
	{
		SeqEndState = 0;
		SetVisible(0, bVisible: false);
	}

	private void OnClickCollection()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		if (instanceDungeon.HasValue && BossPilingModel.Instance.CheckIsBossPiling())
		{
			BossPilingModel instance = BossPilingModel.Instance;
			InstanceDungeon value = instanceDungeon.Value;
			int item = instance.GetLevelIdAndHalfByInstId(value.Id).Item1;
			BossPilingBuffViewInfo param = new BossPilingBuffViewInfo
			{
				LevelId = item,
				InGame = true
			};
			UiManager.Instance.OpenView(EUiViewName.BossPilingBuffView, param);
		}
	}
}
