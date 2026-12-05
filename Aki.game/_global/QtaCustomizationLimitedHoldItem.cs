using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.Module.QuickTimeAction.Context;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QtaCustomizationLimitedHoldItem : QtaItemBase
{
	private class EChildType
	{
		public const int PnlBgBar = 0;

		public const int BgItem = 1;

		public const int Arrow1 = 2;

		public const int Arrow2 = 3;

		public const int PnlArrow = 4;

		public const int AniIn = 5;

		public const int AniToYellow = 6;

		public const int AniToBlue = 7;

		public const int AniSuccessOut = 8;

		public const int AniNormalOut = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QtaCustomizationLimitedHoldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QtaCustomizationLimitedHoldItem qtaCustomizationLimitedHoldItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0098;
				}
				UUIItem item = qtaCustomizationLimitedHoldItem.GetItem(1);
				if (item != null)
				{
					qtaCustomizationLimitedHoldItem.BgBarLogic = new QtaCustomizationLimitedHoldItemBar();
					qtaCustomizationLimitedHoldItem.BgBarLogic.SkipDestroyActor = true;
					UniTask val2 = qtaCustomizationLimitedHoldItem.BgBarLogic.CreateByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0098;
				}
				goto end_IL_000e;
				IL_0098:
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
	private struct _003COnHideAsyncImplementImplement_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QtaCustomizationLimitedHoldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QtaCustomizationLimitedHoldItem qtaCustomizationLimitedHoldItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bool flag = qtaCustomizationLimitedHoldItem.QtaContext != null && (qtaCustomizationLimitedHoldItem.QtaContext.IsSuccess() || qtaCustomizationLimitedHoldItem.QtaContext.IsPendingSuccess());
					UniTask val = qtaCustomizationLimitedHoldItem.TweenAnimPlayer.PlayTweenAnimAsync(flag ? 8 : 9);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__11>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnShowAsyncImplementImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QtaCustomizationLimitedHoldItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QtaCustomizationLimitedHoldItem qtaCustomizationLimitedHoldItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = qtaCustomizationLimitedHoldItem.TweenAnimPlayer.PlayTweenAnimAsync(5);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__10>(ref val2, ref this);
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

	private List<string> QtaActions = new List<string>();

	private bool HasBindAction;

	private QtaCustomizationContext? QtaContext;

	private QtaCustomizationLimitedHoldItemBar? BgBarLogic;

	private FRotator TmpRotation = new FRotator();

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		for (int i = 5; i <= 9; i++)
		{
			InitTweenAnim(i);
		}
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (!IsQtaEnd)
		{
			QtaCustomizationContext? qtaContext = QtaContext;
			if (qtaContext != null && qtaContext.IsActive())
			{
				QtaController.Instance.StopQta(QtaContext.HandleId);
			}
		}
		UnbindAction();
		QtaContext = null;
		QtaHandle = -1;
		QtaActions.Clear();
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__10))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__11))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetQtaContext(QtaContextBase context)
	{
		if (context is QtaCustomizationContext qtaContext)
		{
			QtaHandle = context.HandleId;
			QtaContext = qtaContext;
			QtaActions = context.GetActions() ?? new List<string>();
			bool valid = ((QtaCustomizationLimitedHoldLogic)QtaContext.QtaCustomizationLogic).IsWithinRange();
			BgBarLogic?.SetValid(valid);
			RefreshValidState(valid, isStart: true);
			SetQtaActive(context);
		}
	}

	protected override void OnPlayQtaStart()
	{
		if (IsQtaActive && !IsQtaEnd && !IsQtaPause && QtaContext != null)
		{
			IsQtaPlayStart = true;
			SetUiActive(visibility: true);
			SetSelfActive(active: true);
			SetActive(visibility: true);
			BindAction();
			if (QtaContext.QtaCustomizationLogic is QtaCustomizationLimitedHoldLogic qtaCustomizationLimitedHoldLogic)
			{
				BgBarLogic?.SetBgParam(qtaCustomizationLimitedHoldLogic.GetBgValue());
				BgBarLogic?.SetBgPercent(qtaCustomizationLimitedHoldLogic.GetBgProgress());
			}
			QtaContext.UpdateTime(0f);
			QtaController.Instance.SetExpiredTimer(QtaContext);
			OnTick(0f);
		}
	}

	private void RefreshValidState(bool valid, bool isStart = false)
	{
		if (isStart)
		{
			GetItem(2).SetUIActive(valid);
			GetItem(3).SetUIActive(!valid);
		}
		else
		{
			TweenAnimPlayer.StopTweenAnim((!valid) ? 6 : 7);
			TweenAnimPlayer.PlayTweenAnim(valid ? 6 : 7);
		}
	}

	private void SetSelfActive(bool active)
	{
		if (active)
		{
			if (!IsQtaEnd)
			{
				IsQtaStart = true;
				CanInteractive = true;
			}
		}
		else
		{
			Destroy();
		}
	}

	protected override void RefreshOnBattleUiVisibleChanged()
	{
		QtaCustomizationContext? qtaContext = QtaContext;
		if (qtaContext != null && qtaContext.Source == EQtaSource.Battle)
		{
			bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.PanelQta);
			SetActive(childVisible);
		}
	}

	private void BindAction()
	{
		if (HasBindAction)
		{
			return;
		}
		HasBindAction = true;
		if (IsMobile)
		{
			return;
		}
		foreach (string qtaAction in QtaActions)
		{
			InputDistributeController.Instance.BindActionIgnoreLimit(qtaAction, OnInputCallback);
			if (qtaAction == "幻象1")
			{
				InputDistributeController.Instance.BindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
	}

	private void UnbindAction()
	{
		if (!HasBindAction)
		{
			return;
		}
		HasBindAction = false;
		if (IsMobile)
		{
			return;
		}
		foreach (string qtaAction in QtaActions)
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(qtaAction, OnInputCallback);
			if (qtaAction == "幻象1")
			{
				InputDistributeController.Instance.UnBindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		if (IsValidInput())
		{
			OnInput(actionType);
		}
	}

	private void OnInputInteract(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification _)
	{
		if (Info.Instance.IsInGamepad())
		{
			GamepadSwitchInteractData gamepadSwitchInteractData = SkillButtonUiModel.Instance?.GamepadData?.SwitchInteractData;
			if (gamepadSwitchInteractData == null || !gamepadSwitchInteractData.IsSwitchInteractOpen || gamepadSwitchInteractData.State != EGamepadSwitchInteractState.Explore || !QtaActions.Contains("幻象1"))
			{
				return;
			}
		}
		OnInputCallback(actionName, actionType, _);
	}

	private void OnInput(InputDistributeDefine.EActionType actionType)
	{
		if (QtaContext != null && QtaContext.IsActive() && QtaContext.IsPending())
		{
			QtaContext.QtaResponse(actionType == InputDistributeDefine.EActionType.Press);
		}
	}

	public override void OnQtaMoment(EQtaMomentName qtaMoment)
	{
		switch (qtaMoment)
		{
		case EQtaMomentName.EnterValidRange:
			RefreshValidState(valid: true);
			break;
		case EQtaMomentName.ExitValidRange:
			RefreshValidState(valid: false);
			break;
		}
		BgBarLogic?.SetValid(qtaMoment == EQtaMomentName.EnterValidRange);
	}

	protected override void HandleQtaEnd()
	{
		if (!IsQtaEnd)
		{
			IsQtaEnd = true;
			UnbindAction();
			ClearTickTimer();
			SetSelfActive(active: false);
		}
	}

	protected override void OnQtaPause()
	{
		UnbindAction();
		if (QtaContext != null)
		{
			QtaController.Instance.PauseQta(QtaContext.HandleId);
		}
	}

	protected override void OnQtaResume()
	{
		if (IsQtaPlayStart)
		{
			BindAction();
		}
		if (!IsQtaPlayStart)
		{
			PlayQtaStart();
		}
		if (QtaContext != null)
		{
			QtaController.Instance.ResumeQta(QtaContext.HandleId);
		}
	}

	protected override void OnTick(float delta)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			HandleQtaEnd();
		}
		else
		{
			if (!IsQtaStart || IsQtaEnd || IsQtaPause)
			{
				return;
			}
			if (QtaContext == null || QtaContext.IsInvalid())
			{
				HandleQtaEnd();
				return;
			}
			QtaContext.UpdateTime(delta);
			if (!QtaContext.IsInvalid())
			{
				TmpRotation.Yaw = QtaContext.GetProgress() * 360f;
				UUIItem? item = GetItem(4);
				if (item != null)
				{
					item.SetUIRelativeRotation(ref TmpRotation);
				}
				BgBarLogic?.SetBgPercent(QtaContext.QtaCustomizationLogic?.GetBgProgress() ?? 0f);
			}
		}
	}

	public QtaCustomizationLimitedHoldItem()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
