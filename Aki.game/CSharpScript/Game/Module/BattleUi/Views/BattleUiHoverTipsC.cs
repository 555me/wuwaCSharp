using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleUiHoverTipsC : BattleChildView
{
	private enum EChildType
	{
		SpriteBg,
		ItemInfo
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleUiHoverTipsC _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiHoverTipsC battleUiHoverTipsC = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = battleUiHoverTipsC.GetItem(1);
					battleUiHoverTipsC.InfoItem = new BattleUiInfoItem();
					UniTask val = battleUiHoverTipsC.InfoItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__6>(ref val2, ref this);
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

	private bool Created;

	private TimerHandle? TimerHandle;

	private LevelSequencePlayer? LevelSequencePlayer;

	private IBattleUiHoverTipsC? Info;

	private BattleUiInfoItem? InfoItem;

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__6))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		}
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetAnchorVAlign((UIAnchorVerticalAlign)1);
		}
		UUIItem? rootItem3 = RootItem;
		if (rootItem3 != null)
		{
			rootItem3.SetAnchorOffsetX(0f);
		}
		UUIItem? rootItem4 = RootItem;
		if (rootItem4 != null)
		{
			rootItem4.SetAnchorOffsetY(0f);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				SetActive(visibility: false);
			}
		});
	}

	public void CreateAndShow(UUIItem parent, IBattleUiHoverTipsC info)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		string resourceId = "UiItem_HoverTipsC";
		if (Created)
		{
			UpdateInfo(info);
			SetActive(visibility: true);
			StartCountdown();
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(NewByResourceId(parent, resourceId), (Action)(() =>
		{
			Created = true;
			UpdateInfo(info);
			StartCountdown();
		})));
	}

	protected override void OnShowBattleChildView()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlaySequencePurely("Start");
	}

	public void UpdateInfo(IBattleUiHoverTipsC info)
	{
		Info = info;
		if (Created)
		{
			InfoItem?.Refresh(info);
		}
	}

	private void StartCountdown()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		int num = 8000;
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnTimerEnd, (float)num, (Stat)null, (string)null, true, 1f);
	}

	public void EndShow()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		LevelSequencePlayer?.StopCurrentSequence();
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	private void OnTimerEnd(float _ = 0f)
	{
		if (TimerHandle != null)
		{
			EndShow();
			EventSystem.Instance.Emit(EEventName.BattleUiToggleMoraleBuffInfo);
		}
	}

	protected override void OnBeforeDestroy()
	{
		OnTimerEnd();
	}
}
