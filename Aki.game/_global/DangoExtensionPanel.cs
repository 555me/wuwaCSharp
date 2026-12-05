using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DangoExtensionPanel : UiPanelBase
{
	private enum EComponent
	{
		DangoNode = 26
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DangoExtensionPanel _003C_003E4__this;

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
			DangoExtensionPanel dangoExtensionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = dangoExtensionPanel.GetItem(26);
					dangoExtensionPanel.DangoItem = new DangoItem_Tmp_E();
					UniTask val = dangoExtensionPanel.DangoItem.CreateByResourceIdAsync("UiItem_TuanziRoleItem", item);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				dangoExtensionPanel.DangoItem.SetActive(visibility: true);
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

	private DangoItem_Tmp_E? DangoItem;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void AddEventListeners()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssDangoLevelUp, (Delegate)new Action<int, int>(OnAbyssDangoLevelUp));
		EventSystem.Instance.Add(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssDangoLevelUp, (Delegate)new Action<int, int>(OnAbyssDangoLevelUp));
		EventSystem.Instance.Remove(EEventName.OnAbyssRoleInfoUpdate, (Action)OnAbyssRoleInfoUpdate);
	}

	private void OnAbyssDangoLevelUp(int dangoId, int level)
	{
		DangoItem?.OnLevelUp(dangoId, level);
	}

	private void OnAbyssRoleInfoUpdate()
	{
		DangoItem?.OnDangoInfoUpdate();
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
		AddEventListeners();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListeners();
	}

	public void SetRelativeUiActive(bool active)
	{
		GetItem(26).SetUIActive(active);
	}

	public void Refresh(int index, int roleCfgId, int playerId)
	{
		DangoAbyssModel.Instance.RefreshOwnDataAfterChange(playerId);
		DangoItemData_Tmp dangoItemData_Tmp = new DangoItemData_Tmp();
		dangoItemData_Tmp.Index = index;
		dangoItemData_Tmp.IfSelf = playerId == PlayerInfoModel.Instance.GetId();
		AbyssDangoOwnerData roleOwnerData = DangoAbyssModel.Instance.GetRoleOwnerData(playerId, roleCfgId);
		dangoItemData_Tmp.DangoId = roleOwnerData?.DangoId ?? 0;
		dangoItemData_Tmp.RoleConfigId = roleCfgId;
		dangoItemData_Tmp.Level = roleOwnerData?.DangoLevel ?? 0;
		dangoItemData_Tmp.DangoEquipIds = roleOwnerData?.DangoEquipIds ?? new int[0];
		DangoItem.Refresh(dangoItemData_Tmp);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		UUIItem val = DangoItem?.GetRootItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
