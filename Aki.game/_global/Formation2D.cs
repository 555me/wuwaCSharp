using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class Formation2D(UiViewInfo viewInfo) : FormationFlavorViewBase(viewInfo)
{
	private enum EChildType
	{
		TabComponent,
		TeamRoleContentItem,
		TeamRoleSlot1,
		TeamRoleSlot2,
		TeamRoleSlot3,
		ConfirmButton,
		ConfirmText,
		CloseButton,
		QuickSelectButton,
		LoadingItem,
		DisableClickMask,
		DragItem,
		DragRoleItem,
		TeamNameText,
		BtnPresetForm,
		BtnEditFormName,
		DescToggleItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAllSlotsAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Formation2D _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Formation2D CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = CS_0024_003C_003E8__locals5.Presenter.CreateAllAsync(new ISlotPresenterCreateConfig
					{
						GetItem = (int k) => CS_0024_003C_003E8__locals5.GetItem(k),
						SlotKeys = new int[3] { 2, 3, 4 },
						DragRoleItemKey = 12,
						OnAddRole = CS_0024_003C_003E8__locals5.OnAddRoleButtonClicked,
						ExchangeCallback = CS_0024_003C_003E8__locals5.ExchangeRoleCallBack,
						Provider = CS_0024_003C_003E8__locals5.Provider
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllSlotsAsync_003Ed__12>(ref val2, ref this);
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

	protected override SlotPresenter2D Presenter { get; } = new SlotPresenter2D();

	protected override FormationActionKeys FormationActionKeys { get; } = new FormationActionKeys
	{
		PresetForm = 14,
		EditFormName = 15
	};

	protected override FormationViewKeys Keys { get; } = new FormationViewKeys
	{
		Close = 7,
		Tab = 0,
		Confirm = 5,
		QuickSelect = 8,
		Loading = 9,
		ConfirmText = 6,
		DescToggleItem = 16
	};

	protected override void OnRegisterComponent()
	{
		int num = 17;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickConfirm));
		num++;
		span2[num] = (7, new Action(OnClickClose));
		num++;
		span2[num] = (8, new Action(OnClickQuickSelect));
		num++;
		span2[num] = (14, new Action(OnClickPresetForm));
		num++;
		span2[num] = (15, new Action(OnClickEditFormName));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003CCreateAllSlotsAsync_003Ed__12))]
	protected override UniTask CreateAllSlotsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllSlotsAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllSlotsAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("Formation2D");
	}

	protected override void OnAfterHide()
	{
		GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("Formation2D");
		base.OnAfterHide();
	}

	protected override void OnAddEventListener()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			EventSystem.Instance.Add(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing));
		}
	}

	protected override void OnRemoveEventListener()
	{
		if (EventSystem.Instance.Has(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing)))
		{
			EventSystem.Instance.Remove(EEventName.OnRefreshPlayerPing, (Delegate)new Action<int, ENetPingState>(OnRefreshPlayerPing));
		}
	}

	private void ExchangeRoleCallBack(int dropPosition, int fromPosition, int fromRoleId, int dropRoleId)
	{
		FormationModel instance = FormationModel.Instance;
		instance.SetEditingRoleId(EditFormationId, dropPosition, fromRoleId);
		instance.SetEditingRoleId(EditFormationId, fromPosition, dropRoleId);
		OnRefreshRoleView(new int[2] { dropPosition, fromPosition });
	}

	private void OnRefreshPlayerPing(int playerId, ENetPingState ping)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		foreach (FormationRoleSlot roleSlot in Presenter.RoleSlots)
		{
			if (roleSlot.GetPlayer() == playerId)
			{
				roleSlot.RefreshPing(ping);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		int num = int.Parse(configParams[0]);
		if (num != 0)
		{
			UUIItem val = Presenter.RoleSlots[num - 1]?.GetRootItem();
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)108, "[Formation2D] 聚焦引导 extraParam 项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
		return null;
	}
}
