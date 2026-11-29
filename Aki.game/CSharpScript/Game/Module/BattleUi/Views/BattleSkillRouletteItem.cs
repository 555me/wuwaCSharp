using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillRouletteItem : UiPanelBase
{
	private enum EChildType
	{
		KeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleSkillRouletteItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillRouletteItem battleSkillRouletteItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = battleSkillRouletteItem.GetItem(0);
					battleSkillRouletteItem.KeyItem = new InputMultiKeyItem();
					UniTask val = battleSkillRouletteItem.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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
				battleSkillRouletteItem.RefreshKeyItem();
				battleSkillRouletteItem.RefreshVisible();
				EventSystem.Instance.Add(EEventName.BattleUiRouletteKeyChanged, (Action)battleSkillRouletteItem.OnRouletteKeyChanged);
				EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, battleSkillRouletteItem.InputControllerChange);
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

	private InputMultiKeyItem? KeyItem;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiRouletteKeyChanged, (Action)OnRouletteKeyChanged);
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(InputControllerChange));
	}

	private void OnRouletteKeyChanged()
	{
		RefreshKeyItem();
		RefreshVisible();
	}

	private void InputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		RefreshKeyItem();
	}

	public void RefreshKeyItem()
	{
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (gamepadData.RouletteKey == EKey.Gamepad_LeftShoulder)
		{
			InputKeyItemData singleInputKeyItemData = new InputKeyItemData
			{
				KeyName = EKey.Gamepad_Right2D
			};
			KeyItem.RefreshByKeyList(singleInputKeyItemData);
		}
		else if (string.IsNullOrEmpty(gamepadData.RouletteKey) && !string.IsNullOrEmpty(gamepadData.RouletteSecondKey))
		{
			InputKeyItemData singleInputKeyItemData2 = new InputKeyItemData
			{
				KeyName = gamepadData.RouletteSecondKey
			};
			KeyItem.RefreshByKeyList(singleInputKeyItemData2);
		}
	}

	public void RefreshVisible()
	{
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (!gamepadData.GetIsPressCombineButton())
		{
			SetActive(visibility: false);
			return;
		}
		bool active = gamepadData.RouletteKey == EKey.Gamepad_LeftShoulder || (gamepadData.RouletteKey == null && gamepadData.RouletteSecondKey != null);
		SetActive(active);
	}
}
