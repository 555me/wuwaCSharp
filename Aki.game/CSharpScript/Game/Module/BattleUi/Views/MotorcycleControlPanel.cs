using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.SkillButtonUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleControlPanel : MotorcycleControlPanelBase
{
	private enum EChildType
	{
		LayoutItem,
		Item1,
		Item2,
		Item3
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewAllKeyItems_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlPanel _003C_003E4__this;

		private Awaiter<(InputMultiKeyItemGroup, InputMultiKeyItemGroup, InputMultiKeyItemGroup)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlPanel motorcycleControlPanel = _003C_003E4__this;
			try
			{
				Awaiter<(InputMultiKeyItemGroup, InputMultiKeyItemGroup, InputMultiKeyItemGroup)> val;
				if (num != 0)
				{
					val = UniTask.WhenAll<InputMultiKeyItemGroup, InputMultiKeyItemGroup, InputMultiKeyItemGroup>(motorcycleControlPanel.NewKeyItem(((UActorComponent)motorcycleControlPanel.GetItem(1)).GetOwner(), 0), motorcycleControlPanel.NewKeyItem(((UActorComponent)motorcycleControlPanel.GetItem(2)).GetOwner(), 1), motorcycleControlPanel.NewKeyItem(((UActorComponent)motorcycleControlPanel.GetItem(3)).GetOwner(), 2)).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(InputMultiKeyItemGroup, InputMultiKeyItemGroup, InputMultiKeyItemGroup)>, _003CNewAllKeyItems_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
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
	private struct _003CNewKeyItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<InputMultiKeyItemGroup> _003C_003Et__builder;

		public AActor rootActor;

		public MotorcycleControlPanel _003C_003E4__this;

		private InputMultiKeyItemGroup _003CkeyItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlPanel motorcycleControlPanel = _003C_003E4__this;
			InputMultiKeyItemGroup result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyItem_003E5__2 = new InputMultiKeyItemGroup();
					UniTask val = _003CkeyItem_003E5__2.CreateByActorAsync(rootActor);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeyItem_003Ed__7>(ref val2, ref this);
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
				motorcycleControlPanel.KeyItemList.Add(_003CkeyItem_003E5__2);
				result = _003CkeyItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleControlPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleControlPanel motorcycleControlPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleControlPanel.InitChildType(EBattleUiChild.Ignore);
					UniTask val = motorcycleControlPanel.NewAllKeyItems();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				motorcycleControlPanel.RefreshAllKeyItems();
				motorcycleControlPanel.SetVisible(1, BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.SkillButton));
				motorcycleControlPanel.AddEvents();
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

	private readonly List<InputMultiKeyItemGroup> KeyItemList = new List<InputMultiKeyItemGroup>();

	private bool IsMotorInAir;

	private bool IsCanonState;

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

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewAllKeyItems_003Ed__6))]
	public UniTask NewAllKeyItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewAllKeyItems_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewAllKeyItems_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeyItem_003Ed__7))]
	private UniTask<InputMultiKeyItemGroup> NewKeyItem(AActor rootActor, int inputIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeyItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<InputMultiKeyItemGroup>.Create();
		obj._003C_003E4__this = this;
		obj.rootActor = rootActor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeyItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshAllKeyItems()
	{
		RefreshDrift();
		RefreshBulletJump();
		RefreshGetOff();
	}

	private void RefreshDrift()
	{
		RefreshKeyItem(0, ESkillButtonType.跳跃, "载具漂移", "HotKeyText_MotorDrift_Name");
	}

	private void RefreshBulletJump()
	{
		RefreshKeyItem(1, ESkillButtonType.技能1, "载具子弹跳", null, "载具子弹跳1", "HotKeyText_MotorJump_Name");
	}

	private void RefreshGetOff()
	{
		RefreshKeyItem(2, ESkillButtonType.大招, "载具退场技和下车", "HotKeyText_MotorOff_Name");
	}

	private void RefreshKeyItem(int index, ESkillButtonType buttonType, string actionName, string? descId = null, string? actionName2 = null, string? descId2 = null)
	{
		InputMultiKeyItemGroup inputMultiKeyItemGroup = KeyItemList[index];
		InputActionOrAxisKeyItemGroup inputActionOrAxisKeyItemGroup = new InputActionOrAxisKeyItemGroup
		{
			SingleActionOrAxisKeyItem = new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = actionName,
				DescriptionId = descId,
				Index = 0
			},
			DoubleActionOrAxisKeyItem = ((!string.IsNullOrEmpty(actionName2)) ? new InputActionOrAxisKeyItem
			{
				ActionOrAxisName = actionName2,
				DescriptionId = descId2,
				Index = 0
			} : null),
			LinkString = "/"
		};
		inputMultiKeyItemGroup.Refresh(inputActionOrAxisKeyItemGroup);
		RefreshKeyItemVisibleByButtonType(buttonType, index);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		foreach (InputMultiKeyItemGroup keyItem in KeyItemList)
		{
			keyItem.Destroy();
		}
		KeyItemList.Clear();
		RemoveEvents();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.BattleUiMotorcycleBulletJumpChanged, (Action)OnMotorcycleBulletJumpChanged);
		EventSystem.Instance.Add<ESkillButtonRefreshReason>(EEventName.OnSkillButtonDataRefresh, OnSkillButtonDataRefresh);
		EventSystem.Instance.Add<ESkillButtonType, int>(EEventName.OnSkillButtonEnableRefresh, OnSkillButtonEnableRefresh);
		EventSystem.Instance.Add<ESkillButtonType>(EEventName.OnSkillButtonCdRefresh, OnSkillButtonCdRefresh);
		EventSystem.Instance.Add(EEventName.OnSkillButtonPanelVisibleChange, (Action)OnSkillButtonPanelVisibleChange);
		EventSystem.Instance.Add<int, bool>(EEventName.BattleUiMotorcycleFlyTagChanged, OnMotorFlyStateChanged);
		EventSystem.Instance.Add<int, bool>(EEventName.BattleUiMotorcycleCannonTagChanged, OnMotorCannonTagChanged);
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleBulletJumpChanged, (Action)OnMotorcycleBulletJumpChanged);
		EventSystem.Instance.Remove(EEventName.OnSkillButtonDataRefresh, (Delegate)new Action<ESkillButtonRefreshReason>(OnSkillButtonDataRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonEnableRefresh, (Delegate)new Action<ESkillButtonType, int>(OnSkillButtonEnableRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonCdRefresh, (Delegate)new Action<ESkillButtonType>(OnSkillButtonCdRefresh));
		EventSystem.Instance.Remove(EEventName.OnSkillButtonPanelVisibleChange, (Action)OnSkillButtonPanelVisibleChange);
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleFlyTagChanged, (Delegate)new Action<int, bool>(OnMotorFlyStateChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiMotorcycleCannonTagChanged, (Delegate)new Action<int, bool>(OnMotorCannonTagChanged));
	}

	private void OnMotorcycleBulletJumpChanged()
	{
		RefreshAllKeyItems();
	}

	private void OnSkillButtonDataRefresh(ESkillButtonRefreshReason eSkillButtonRefreshReason)
	{
		RefreshAllKeyItems();
	}

	private void OnSkillButtonEnableRefresh(ESkillButtonType buttonType, int extendCoolDown)
	{
		RefreshKeyItemByButtonType(buttonType);
	}

	private void OnSkillButtonCdRefresh(ESkillButtonType buttonType)
	{
		RefreshKeyItemByButtonType(buttonType);
	}

	private void OnSkillButtonPanelVisibleChange()
	{
		SetVisible(1, BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.SkillButton));
	}

	private void OnMotorFlyStateChanged(int tagId, bool tagExists)
	{
		if (tagId == GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中"])
		{
			IsMotorInAir = tagExists;
			RefreshKeyItemByButtonType(ESkillButtonType.跳跃);
		}
	}

	private void OnMotorCannonTagChanged(int tagId, bool tagExists)
	{
		if (tagId == GameplayTagDefine.EGameplayTagId["载具.摩托.浮游炮.自动开启"])
		{
			IsCanonState = tagExists;
			RefreshKeyItemByButtonType(ESkillButtonType.技能1);
		}
	}

	private void RefreshKeyItemByButtonType(ESkillButtonType buttonType)
	{
		switch (buttonType)
		{
		case ESkillButtonType.跳跃:
			RefreshKeyItemVisibleByButtonType(buttonType, 0);
			break;
		case ESkillButtonType.技能1:
			RefreshKeyItemVisibleByButtonType(buttonType, 1);
			break;
		case ESkillButtonType.大招:
			RefreshKeyItemVisibleByButtonType(buttonType, 2);
			break;
		}
	}

	private void RefreshKeyItemVisibleByButtonType(ESkillButtonType buttonType, int index)
	{
		bool active = BattleUiModel.Instance.MotorcycleData.IsShowBulletJumpLeftClick && (buttonType != ESkillButtonType.跳跃 || !IsMotorInAir) && (buttonType != ESkillButtonType.技能1 || !IsCanonState) && (SkillButtonUiModel.Instance.GetSkillButtonDataByButton(buttonType)?.IsEnable() ?? false);
		KeyItemList[index].SetActive(active);
	}
}
