using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class InteractQteView(UiViewInfo viewInfo) : PanelQteView(viewInfo)
{
	private enum EPadChildType
	{
		AnimItem,
		BtnClick
	}

	private enum EDesktopChildType
	{
		AnimItem,
		KeyItemContainer,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public InteractQteView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			InteractQteView interactQteView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (!interactQteView.IsMobile)
					{
						UUIItem item = interactQteView.GetItem(2);
						if (item != null)
						{
							interactQteView.KeyItem = new CombineKeyItem();
							UniTask val = interactQteView.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
								return;
							}
							goto IL_0097;
						}
					}
					goto IL_00ae;
				}
				val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0097;
				IL_00ae:
				interactQteView.IsQteStart = false;
				goto end_IL_000e;
				IL_0097:
				val2.GetResult();
				interactQteView.KeyItem.RefreshAction("QTE交互");
				goto IL_00ae;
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

	private CombineKeyItem? KeyItem;

	private TimerHandle? DelayTimer;

	private UUIItem? AnimItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private Number LoopDuration = Number.op_Implicit(0);

	private const int STOP_ANIM_TIME = 500;

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (IsMobile)
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIItem));
			num2++;
			span[num2] = (1, typeof(UUIButtonComponent));
			ComponentRegisterInfos = list;
		}
		else
		{
			int num2 = 3;
			List<(int, Type)> list2 = new List<(int, Type)>(num2);
			CollectionsMarshal.SetCount(list2, num2);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = (0, typeof(UUIItem));
			num++;
			span[num] = (1, typeof(UUIItem));
			num++;
			span[num] = (2, typeof(UUIItem));
			ComponentRegisterInfos = list2;
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (IsMobile)
		{
			AnimItem = GetItem(0);
			GetButton(1).OnPointDownCallBack.Bind((Action)OnPress);
		}
		else
		{
			AnimItem = GetItem(0);
			GetItem(1).SetUIActive(false);
		}
		LevelSequencePlayer = new LevelSequencePlayer(AnimItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
		InitQteData();
		UUIItem? animItem = AnimItem;
		if (animItem != null)
		{
			animItem.SetUIActive(false);
		}
		UiViewSequence.AddSequenceFinishEvent("Start", OnViewSequenceEndEvent);
	}

	protected override void OnBeforeDestroyImplement()
	{
		LevelSequencePlayer?.Clear();
	}

	private void OnViewSequenceEndEvent(string name)
	{
		if (!IsQteEnd)
		{
			UUIItem? animItem = AnimItem;
			if (animItem != null)
			{
				animItem.SetUIActive(true);
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!(sequenceName == "Start") || IsQteEnd)
		{
			return;
		}
		LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
		if (LoopDuration > Number.op_Implicit(0))
		{
			SetPlayRate("Loop", 1f / Number.op_Implicit(LoopDuration));
		}
		int handleId = (int)(OpenParam ?? ((object)0));
		PanelQteModel.Instance.ResetLeftTime(handleId);
		if (!IsMobile)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			KeyItem?.Show();
		}
		IsQteStart = true;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.InteractQteView);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (IsMobile)
		{
			((FScriptDelegate)GetButton(1).OnPointDownCallBack).Unbind();
		}
		StopDelayTimer();
	}

	protected override void RefreshVisible()
	{
	}

	private void StopDelayTimer()
	{
		if (DelayTimer != null)
		{
			TimerSystem.Instance.Remove(DelayTimer);
			DelayTimer = null;
		}
	}

	private void InitQteData()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)(OpenParam ?? ((object)0));
		if (PanelQteModel.Instance.IsInQte != true)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)17, "界面打开时qte已经结束了", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.InteractQteView);
			return;
		}
		PanelQteContext context = PanelQteModel.Instance.GetContext();
		if (num != context.QteHandleId)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)17, "qte handleId 不匹配", default(ReadOnlySpan<(string, object)>));
			UiManager.Instance.CloseView(EUiViewName.InteractQteView);
		}
		else
		{
			LoopDuration = Number.op_Implicit(context.Config.Duration);
			IsQteStart = false;
		}
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.BindAction("QTE交互", OnInputCallback);
		}
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		if (!IsMobile)
		{
			InputDistributeController.Instance.UnBindAction("QTE交互", OnInputCallback);
		}
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification identification)
	{
		if (!IsQteEnd && IsQteStart && actionType == InputDistributeDefine.EActionType.Press)
		{
			OnInput();
		}
	}

	private void OnPress()
	{
		if (!IsQteEnd && IsQteStart)
		{
			OnInput();
		}
	}

	private void OnInput()
	{
		int handleId = (int)(OpenParam ?? ((object)0));
		PanelQteModel.Instance.SetQteResult(handleId, success: true);
		PanelQteController.Instance.StopQte(handleId);
	}

	protected override void HandleQteEnd()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		if (DelayTimer == null)
		{
			if (!IsMobile)
			{
				GetItem(1).SetUIActive(false);
			}
			LevelSequencePlayer?.StopCurrentSequence();
			if (PanelQteModel.Instance.IsQteSuccess())
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Success");
			}
			else
			{
				LevelSequencePlayer?.PlayLevelSequenceByName("Fail");
			}
			DelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				DelayTimer = null;
				UiManager.Instance.CloseView(EUiViewName.InteractQteView);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void SetPlayRate(string sequenceName, float playRate)
	{
		AActor owner = ((UActorComponent)AnimItem).GetOwner();
		AActor obj = ((owner is AUIBaseActor) ? owner : null);
		if (obj == null)
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = ((AUIBaseActor)obj).GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null)
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).SetPlayRate(playRate);
			}
		}
	}
}
