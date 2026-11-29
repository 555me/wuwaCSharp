using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillLeftRouletteItem : UiPanelBase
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

		public BattleSkillLeftRouletteItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillLeftRouletteItem battleSkillLeftRouletteItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = battleSkillLeftRouletteItem.GetItem(0);
					battleSkillLeftRouletteItem.KeyItem = new InputMultiKeyItem();
					UniTask val = battleSkillLeftRouletteItem.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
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
				battleSkillLeftRouletteItem.RefreshKeyItem();
				battleSkillLeftRouletteItem.RefreshVisible();
				EventSystem.Instance.Add(EEventName.BattleUiRouletteKeyChanged, (Action)battleSkillLeftRouletteItem.OnRouletteKeyChanged);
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
	}

	private void OnRouletteKeyChanged()
	{
		RefreshKeyItem();
		RefreshVisible();
	}

	public void RefreshKeyItem()
	{
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (!(gamepadData.RouletteKey == EKey.Gamepad_LeftShoulder) && !string.IsNullOrEmpty(gamepadData.RouletteKey))
		{
			InputActionOrAxisKeyItem actionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = "幻象探索选择界面"
			};
			KeyItem.RefreshByActionOrAxis(actionOrAxisKeyItem);
		}
	}

	public void RefreshVisible()
	{
		if (IsDestroyOrDestroying)
		{
			return;
		}
		if (DangoAbyssModel.Instance.CheckIfInSmallWorldInstance())
		{
			SetActive(visibility: false);
			return;
		}
		if (!Info.Instance.IsInGamepad())
		{
			SetActive(visibility: false);
			return;
		}
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (gamepadData.GetIsPressCombineButton())
		{
			SetActive(visibility: false);
			return;
		}
		bool funcFlagEnable = LevelFuncFlagModel.Instance.GetFuncFlagEnable(ELevelFuncFlagId.ExploreSkillRoulette);
		bool active = (gamepadData.RouletteKey != EKey.Gamepad_LeftShoulder && gamepadData.RouletteKey != null) & funcFlagEnable;
		SetActive(active);
	}
}
