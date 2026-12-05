using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Qte;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonQteSelectOptionItem : UiPanelBase
{
	private enum EChildType
	{
		MainItem,
		RaycastItem,
		OptionText,
		OffsetItem,
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonQteSelectOptionItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonQteSelectOptionItem commonQteSelectOptionItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009b;
				}
				if (!Info.Instance.IsInTouch())
				{
					commonQteSelectOptionItem.KeyItem = new InputMultiKeyItem();
					UUIItem item = commonQteSelectOptionItem.GetItem(4);
					if (item != null)
					{
						UniTask val2 = commonQteSelectOptionItem.KeyItem.CreateByActorAsync(((UActorComponent)item).GetOwner());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_009b;
					}
				}
				goto end_IL_000e;
				IL_009b:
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

	private int Index = -1;

	private string QteAction = "";

	private bool HasBindAction;

	private CommonQteSelectOptionContext? CommonQteContext;

	private LevelSequencePlayer? LevelSequencePlayer;

	private SCommonQteButton? UiConfig;

	private CommonQteSelectOptionPanel? ParentItem;

	private UUIExtendToggle? ToggleMain;

	private InputMultiKeyItem? KeyItem;

	public void Init(int index, SCommonQteButton config, CommonQteSelectOptionPanel parent)
	{
		Index = index;
		UiConfig = config;
		ParentItem = parent;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		if (!Info.Instance.IsInTouch())
		{
			ComponentRegisterInfos.Add((4, typeof(UUIItem)));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ToggleMain = GetExtendToggle(0);
		UUIExtendToggle? toggleMain = ToggleMain;
		if (toggleMain != null)
		{
			toggleMain.OnPointDownCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
			{
				OnPress();
			}));
		}
		if (KeyItem != null)
		{
			KeyItem?.Hide();
		}
		else
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceEndEvent);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		UnbindAction();
		UUIExtendToggle? toggleMain = ToggleMain;
		if (toggleMain != null)
		{
			((FScriptDelegate)toggleMain.OnPointDownCallBack).Unbind();
		}
		LevelSequencePlayer?.Clear();
		CommonQteContext = null;
		UiConfig = null;
		QteAction = "";
		ParentItem = null;
	}

	public void SetQteContext(CommonQteContextBase context)
	{
		if (!(context is CommonQteSelectOptionContext commonQteContext))
		{
			return;
		}
		CommonQteContext = commonQteContext;
		string action = context.GetAction(Index);
		if (!string.IsNullOrEmpty(action))
		{
			QteAction = action;
			if (!Info.Instance.IsInTouch())
			{
				InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
				{
					ActionOrAxisName = action
				};
				KeyItem?.RefreshByActionOrAxis(actionOrAxisKeyItem);
			}
		}
		if (!string.IsNullOrEmpty(UiConfig?.TextId))
		{
			UUIText text = GetText(2);
			LguiUtil.Instance.SetLocalTextNew(text, UiConfig.TextId);
		}
	}

	public void PlayQteStart()
	{
		OnSequenceEndEvent("Start");
		BindAction();
		SetUiActive(visibility: true);
	}

	public void PlayQteEnd()
	{
		KeyItem?.Hide();
		LevelSequencePlayer?.StopCurrentSequence();
		CommonQteSelectOptionContext? commonQteContext = CommonQteContext;
		if (commonQteContext != null && commonQteContext.IsSuccess() && CommonQteContext?.SelectOption == Index)
		{
			OnSequenceEndEvent("Success");
		}
		else
		{
			OnSequenceEndEvent("Fail");
		}
		UnbindAction();
	}

	private void OnSequenceEndEvent(string sequenceName)
	{
		switch (sequenceName)
		{
		case "Start":
			LevelSequencePlayer?.PlayLevelSequenceByName("Loop");
			if (!Info.Instance.IsInTouch())
			{
				KeyItem?.Show();
			}
			break;
		case "Success":
		case "Fail":
			ParentItem?.OnOptionItemPlayEnded(this);
			break;
		}
	}

	private void BindAction()
	{
		if (HasBindAction)
		{
			return;
		}
		HasBindAction = true;
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.BindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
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
		if (!Info.Instance.IsInTouch())
		{
			InputDistributeController.Instance.UnBindActionIgnoreLimit(QteAction, OnInputCallback);
			if (QteAction == "幻象1")
			{
				InputDistributeController.Instance.UnBindActionIgnoreLimit("通用交互", OnInputInteract);
			}
		}
	}

	private void OnInputCallback(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		CommonQteSelectOptionPanel? parentItem = ParentItem;
		if (parentItem != null && parentItem.IsValidInput())
		{
			OnInput(actionType);
		}
	}

	private void OnInputInteract(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (!Info.Instance.IsInGamepad())
		{
			return;
		}
		SkillButtonUiModel instance = SkillButtonUiModel.Instance;
		if (instance != null && instance.GamepadData?.SwitchInteractData.IsSwitchInteractOpen == true)
		{
			SkillButtonUiModel instance2 = SkillButtonUiModel.Instance;
			if (instance2 != null && instance2.GamepadData?.SwitchInteractData.State == EGamepadSwitchInteractState.Explore && QteAction == "幻象1")
			{
				OnInputCallback(actionName, actionType, inputIdentification);
			}
		}
	}

	public void OnPress()
	{
		CommonQteSelectOptionPanel? parentItem = ParentItem;
		if (parentItem != null && parentItem.IsValidInput())
		{
			OnInput(InputDistributeDefine.EActionType.Press);
		}
	}

	private void OnInput(InputDistributeDefine.EActionType actionType)
	{
		if (CommonQteContext != null && CommonQteContext.IsActive() && CommonQteContext.IsPending() && actionType == InputDistributeDefine.EActionType.Press)
		{
			CommonQteContext.SelectOption = Index;
			CommonQteContext.Response();
		}
	}

	public void OnQtePause()
	{
		UnbindAction();
	}

	public void OnQteResume()
	{
		BindAction();
	}

	public void RefreshUiOffset()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		SCommonQteButton uiConfig = UiConfig;
		if ((UnrealScriptStructProxy)(object)uiConfig != (UnrealScriptStructProxy)null)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAnchorAlign(uiConfig.AnchorHAlign, uiConfig.AnchorVAlign);
			}
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetAnchorOffset(uiConfig.AnchorOffset);
			}
		}
	}

	public void SetAnchorOffsetX(float offset)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetAnchorOffsetX(offset);
		}
	}
}
