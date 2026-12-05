using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.PhoneMessage.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class GamepadTopPanel : BattleVisibleChildView
{
	private enum EChildType
	{
		HomeButton,
		TipsBgItem,
		HomeButtonRedDotItem,
		ActivityRedDotItem,
		AdventureRedDotItem,
		GachaRedDotItem,
		BattlePassRedDotItem,
		HomeButtonTexture,
		DirectTrainProItem,
		PhoneMsgButtonItem,
		EntitySequenceButtonRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GamepadTopPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GamepadTopPanel gamepadTopPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					gamepadTopPanel.PhoneMsgButton = new GamepadPhoneMessageButton();
					UniTask val = gamepadTopPanel.PhoneMsgButton.CreateThenShowByActorAsync(((UActorComponent)gamepadTopPanel.GetItem(9)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__8>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EInputControllerType, string> IconTypeSprite = new Dictionary<EInputControllerType, string>
	{
		{
			(EInputControllerType)0,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)1,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)3,
			"T_IconPcBtn_PsCai_UI"
		},
		{
			(EInputControllerType)4,
			"T_IconPcBtn_PsCai_UI"
		},
		{
			(EInputControllerType)2,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)5,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)6,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)7,
			"T_IconPcBtn_Xbox17_UI"
		},
		{
			(EInputControllerType)8,
			"T_IconPcBtn_Xbox17_UI"
		}
	};

	private LevelSequencePlayer? UiLevelSequence;

	private LevelSequencePlayer? LevelSequencePlayer;

	private LevelSequencePlayer? HomeBtnLevelSequence;

	private GamepadPhoneMessageButton? PhoneMsgButton;

	protected override void OnRegisterComponent()
	{
		int num = 11;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedHomeButton));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		InitChildType(EBattleUiChild.HomeButton);
		AddEvents();
		BindRedDot();
		if (RoleTowerModel.Instance.IsInRoleTowerDungeon())
		{
			SetVisible(8, bVisible: false);
		}
		UiLevelSequence = new LevelSequencePlayer(RootItem);
		HomeBtnLevelSequence = new LevelSequencePlayer(TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(0)).RootUIComp));
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__8))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		base.Reset();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		PhoneMsgButton?.Destroy();
		PhoneMsgButton = null;
		RemoveEvents();
		RemoveRedDot();
	}

	private void BindRedDot()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			GetItem(1).SetUIActive(false);
			return;
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BattleViewMenu, GetItem(2), OnLeftRedDotItemRefresh);
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityEntrance, GetItem(3), OnLeftRedDotItemRefresh);
		if (FunctionModel.Instance.IsOpen(10023))
		{
			RedDotController.Instance.BindRedDot(ERedDotName.AdventureBattleButton, GetItem(4), OnLeftRedDotItemRefresh);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BattleViewGachaButton, GetItem(5), OnLeftRedDotItemRefresh);
		RedDotController.Instance.BindRedDot(ERedDotName.BattlePass, GetItem(6), OnLeftRedDotItemRefresh);
		RedDotController.Instance.BindRedDot(ERedDotName.ActivityDirectTrainProEntry, GetItem(8), OnLeftRedDotItemRefresh);
		if (FunctionModel.Instance.IsOpen(10130))
		{
			RedDotController.Instance.BindRedDot(ERedDotName.FunctionPhoneMsg, GetItem(9), OnLeftRedDotItemRefresh);
		}
	}

	private void RemoveRedDot()
	{
		if (!GameModeController.Instance.IsInInstance())
		{
			RedDotController.Instance.UnBindRedDot(ERedDotName.BattleViewMenu);
			RedDotController.Instance.UnBindRedDot(ERedDotName.ActivityEntrance);
			if (FunctionModel.Instance.IsOpen(10023))
			{
				RedDotController.Instance.UnBindRedDot(ERedDotName.AdventureBattleButton);
			}
			RedDotController.Instance.UnBindRedDot(ERedDotName.BattleViewGachaButton);
			RedDotController.Instance.UnBindRedDot(ERedDotName.BattlePass);
			RedDotController.Instance.UnBindRedDot(ERedDotName.ActivityDirectTrainProEntry);
		}
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, InputControllerChange);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add(EEventName.OnPhoneTipsClose, (Action)OnPhoneTipsClose);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnPhoneTipsClose, (Action)OnPhoneTipsClose);
	}

	protected override void OnShowBattleChildView()
	{
		RefreshTipsBg();
		RefreshTipsHomeButtonSprite();
		OnShowButtons();
		UiLevelSequence?.PlayLevelSequenceByName("BtnShow");
	}

	protected override void OnHideBattleChildView()
	{
		OnHideButtons();
		UiLevelSequence?.PlayLevelSequenceByName("BtnHide");
	}

	private void OnLeftRedDotItemRefresh(bool toState, int _)
	{
		if (toState)
		{
			HomeBtnLevelSequence?.PlayLevelSequenceByName("BtnShow");
			GetItem(1).SetUIActive(true);
		}
	}

	private void RefreshTipsBg()
	{
		bool uIActive = GetItem(3).bIsUIActive || GetItem(4).bIsUIActive || GetItem(5).bIsUIActive || GetItem(6).bIsUIActive || GetItem(8).bIsUIActive || GetItem(9).bIsUIActive;
		GetItem(1).SetUIActive(uIActive);
	}

	private void RefreshTipsHomeButtonSprite()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(IconTypeSprite[Info.Instance.InputControllerType]);
		SetTextureByPath(resourcePath, GetTexture(7));
	}

	private void OnShowButtons()
	{
		bool flag = !PhoneMsgModel.Instance.IsAllPhoneMsgRead();
		bool flag2 = PhoneMsgModel.Instance.IsHasUnReceivedMsg() | flag;
		bool flag3 = GameModeController.Instance.IsInInstance();
		if ((FunctionModel.Instance.IsOpen(10130) & flag2) && !flag3)
		{
			PhoneMsgButton?.OnShowGamepadTopPanel();
		}
		else
		{
			GetItem(9).SetUIActive(false);
		}
	}

	private void OnHideButtons()
	{
		if (FunctionModel.Instance.IsOpen(10130))
		{
			PhoneMsgButton?.OnHideGamepadTopPanel();
		}
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		if (Info.Instance.IsInGamepad())
		{
			SetVisible(5, bVisible: true);
			RefreshTipsHomeButtonSprite();
		}
		else
		{
			SetVisible(5, bVisible: false);
		}
	}

	public void RefreshRoleTowerVisible()
	{
		SetVisible(8, !RoleTowerModel.Instance.IsInRoleTowerDungeon());
	}

	private void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if ((functionType == EFunctionType.AdventureGuide) & isOpen)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.AdventureBattleButton, GetItem(4));
		}
		if ((functionType == EFunctionType.PhoneMsg) & isOpen)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.FunctionPhoneMsg, GetItem(9));
		}
	}

	private void OnClickedHomeButton()
	{
		if (GameModeController.Instance.IsInInstance())
		{
			InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton();
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.FunctionView);
		}
	}

	private void OnPhoneTipsClose()
	{
		LevelSequencePlayer?.StopSequenceByKey("Phone");
		LevelSequencePlayer?.PlayLevelSequenceByName("Phone");
	}

	public UUIItem? GetPanelItem(string item)
	{
		if (!(item == "PhoneMsgButton"))
		{
			if (item == "EntitySequenceButtonRoot")
			{
				return GetItem(10);
			}
			return null;
		}
		return GetItem(9);
	}

	public IPhoneMessageButtonImplement? GetPhoneMsgButton()
	{
		return PhoneMsgButton;
	}
}
