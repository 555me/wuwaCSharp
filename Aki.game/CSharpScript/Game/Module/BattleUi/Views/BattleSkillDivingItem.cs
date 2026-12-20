using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillDivingItem : UiPanelBase
{
	private enum EChildType
	{
		UpNode,
		UpKeyItem,
		DownNode,
		DownKeyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCustomItem_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleSkillDivingItem _003C_003E4__this;

		public EChildType nodeIndex;

		public EChildType keyItemIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillDivingItem battleSkillDivingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BattleSkillDivingCustomItem battleSkillDivingCustomItem = new BattleSkillDivingCustomItem();
					battleSkillDivingItem.CustomItems.Add(battleSkillDivingCustomItem);
					battleSkillDivingCustomItem.Item = battleSkillDivingItem.GetItem((int)nodeIndex);
					UUIItem item = battleSkillDivingItem.GetItem((int)keyItemIndex);
					battleSkillDivingCustomItem.KeyItem = new InputMultiKeyItem();
					UniTask val = battleSkillDivingCustomItem.KeyItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCustomItem_003Ed__5>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleSkillDivingItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleSkillDivingItem battleSkillDivingItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						battleSkillDivingItem.InitCustomItem(EChildType.UpNode, EChildType.UpKeyItem),
						battleSkillDivingItem.InitCustomItem(EChildType.DownNode, EChildType.DownKeyItem)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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

	private List<BattleSkillDivingCustomItem> CustomItems = new List<BattleSkillDivingCustomItem>();

	private Dictionary<EGamepadCustomButtonType, int> ButtonTypeIndexMap = new Dictionary<EGamepadCustomButtonType, int>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitCustomItem_003Ed__5))]
	private UniTask InitCustomItem(EChildType nodeIndex, EChildType keyItemIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCustomItem_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nodeIndex = nodeIndex;
		obj.keyItemIndex = keyItemIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCustomItem_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ButtonTypeIndexMap.Add(EGamepadCustomButtonType.Rise, 0);
		ButtonTypeIndexMap.Add(EGamepadCustomButtonType.Fail, 1);
		EventSystem.Instance.Add<EGamepadCustomButtonType>(EEventName.OnGamepadCustomButtonEnableRefresh, OnGamepadCustomButtonEnableRefresh);
		EventSystem.Instance.Add<EGamepadCustomButtonType>(EEventName.OnGamepadCustomButtonVisibleRefresh, OnGamepadCustomButtonVisibleRefresh);
		EventSystem.Instance.Add<EOccupyLeftThumbstickType>(EEventName.OccupyLeftThumbstickChange, OnOccupyLeftThumbstickChange);
		RefreshAllItems();
		RefreshOccupyLeftThumbstick();
	}

	public void RefreshAllItems()
	{
		GamepadCustomButtonEntityData gamepadCustomButtonEntityData = SkillButtonUiModel.Instance.GetCurSkillButtonEntityData()?.GamepadCustomButtonEntityData;
		foreach (KeyValuePair<EGamepadCustomButtonType, int> item in ButtonTypeIndexMap)
		{
			EGamepadCustomButtonType key = item.Key;
			int value = item.Value;
			GamepadCustomButtonData buttonData = gamepadCustomButtonEntityData?.GetGamepadCustomButtonDataByButton(key);
			CustomItems[value].Refresh(buttonData);
		}
	}

	protected override void OnAfterShow()
	{
		SkillButtonUiModel.Instance.GamepadOccupyData.OccupyLeftThumbstickKey(EOccupyLeftThumbstickType.Diving);
	}

	protected override void OnAfterHide()
	{
		SkillButtonUiModel.Instance.GamepadOccupyData.ReleaseLeftThumbstickKey(EOccupyLeftThumbstickType.Diving);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnGamepadCustomButtonEnableRefresh, (Delegate)new Action<EGamepadCustomButtonType>(OnGamepadCustomButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnGamepadCustomButtonVisibleRefresh, (Delegate)new Action<EGamepadCustomButtonType>(OnGamepadCustomButtonVisibleRefresh));
		EventSystem.Instance.Remove(EEventName.OccupyLeftThumbstickChange, (Delegate)new Action<EOccupyLeftThumbstickType>(OnOccupyLeftThumbstickChange));
	}

	private void OnGamepadCustomButtonEnableRefresh(EGamepadCustomButtonType buttonType)
	{
		if (ButtonTypeIndexMap.TryGetValue(buttonType, out var value))
		{
			CustomItems[value].RefreshEnable();
		}
	}

	private void OnGamepadCustomButtonVisibleRefresh(EGamepadCustomButtonType buttonType)
	{
		if (ButtonTypeIndexMap.TryGetValue(buttonType, out var value))
		{
			CustomItems[value].RefreshVisible();
		}
	}

	private void OnOccupyLeftThumbstickChange(EOccupyLeftThumbstickType type)
	{
		RefreshOccupyLeftThumbstick();
	}

	private void RefreshOccupyLeftThumbstick()
	{
		if (ButtonTypeIndexMap.TryGetValue(EGamepadCustomButtonType.Fail, out var value))
		{
			bool extEnable = SkillButtonUiModel.Instance.GamepadOccupyData.GetOccupyLeftThumbstick() <= EOccupyLeftThumbstickType.Diving;
			CustomItems[value].SetExtEnable(extEnable);
		}
	}
}
