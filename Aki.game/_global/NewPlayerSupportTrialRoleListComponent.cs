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

public class NewPlayerSupportTrialRoleListComponent : UiPanelBase
{
	private static class EComponentType
	{
		public const int RoleItem1 = 0;

		public const int RoleItem2 = 1;

		public const int RoleItem3 = 2;

		public const int RoleItem4 = 3;

		public const int RoleItem5 = 4;

		public const int RoleItem6 = 5;

		public const int RoleItem7 = 6;

		public const int RoleItem8 = 7;

		public const int RoleItem9 = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRoleItem_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrialRoleGroupData trialRoleData;

		public NewPlayerSupportTrialRoleListComponent _003C_003E4__this;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewPlayerSupportTrialRoleListComponent newPlayerSupportTrialRoleListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					NewPlayerSupportTrialRoleListItem newPlayerSupportTrialRoleListItem = new NewPlayerSupportTrialRoleListItem(trialRoleData);
					newPlayerSupportTrialRoleListItem.SetSelectCallback(newPlayerSupportTrialRoleListComponent.OnSelectRoleItem);
					newPlayerSupportTrialRoleListItem.SetCanSelectCallback(newPlayerSupportTrialRoleListComponent.CanSelectRoleItem);
					newPlayerSupportTrialRoleListComponent.RoleItemList.Add(newPlayerSupportTrialRoleListItem);
					UniTask val = newPlayerSupportTrialRoleListItem.CreateThenShowByResourceIdAsync("TogRoleTrial", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRoleItem_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewPlayerSupportTrialRoleListComponent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewPlayerSupportTrialRoleListComponent newPlayerSupportTrialRoleListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int[] array = new int[9] { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
					List<TrialRoleGroupData> list = newPlayerSupportTrialRoleListComponent.ViewModel.GetTrialRoleList() ?? new List<TrialRoleGroupData>();
					int num2 = 0;
					List<UniTask> list2 = new List<UniTask>();
					int[] array2 = array;
					foreach (int name in array2)
					{
						UUIItem item = newPlayerSupportTrialRoleListComponent.GetItem(name);
						if (item != null)
						{
							if (num2 >= list.Count)
							{
								break;
							}
							TrialRoleGroupData trialRoleData = list[num2];
							list2.Add(newPlayerSupportTrialRoleListComponent.CreateRoleItem(item, trialRoleData));
							num2++;
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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
				EventSystem.Instance.Emit(EEventName.OnGroupTrialRoleRedDotUpdate);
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

	private readonly List<NewPlayerSupportTrialRoleListItem> RoleItemList = new List<NewPlayerSupportTrialRoleListItem>();

	private NewPlayerSupportTrialRoleListItem? CurSelectRoleItem;

	private Action<int>? SelectRoleItemCallback;

	private Func<bool>? CanSelectRoleItemCallback;

	private NewPlayerSupportTrialRoleViewModel? ViewModel;

	public NewPlayerSupportTrialRoleListComponent(NewPlayerSupportTrialRoleViewModel viewModel)
	{
		ViewModel = viewModel;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateRoleItem_003Ed__9))]
	private UniTask CreateRoleItem(UUIItem parent, TrialRoleGroupData trialRoleData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRoleItem_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj.trialRoleData = trialRoleData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRoleItem_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnSelectRoleItem(NewPlayerSupportTrialRoleListItem roleItem, int groupId)
	{
		if (CurSelectRoleItem != null)
		{
			CurSelectRoleItem.SetSelected(selected: false);
		}
		roleItem.SetSelected(selected: true);
		CurSelectRoleItem = roleItem;
		SelectRoleItemCallback?.Invoke(groupId);
		EventSystem.Instance.Emit(EEventName.OnGroupTrialRoleRedDotUpdate);
	}

	private bool CanSelectRoleItem()
	{
		if (CanSelectRoleItemCallback != null)
		{
			return CanSelectRoleItemCallback();
		}
		return true;
	}

	public void RefreshDefaultSelected(int? selectedGroupId = null)
	{
		TrialRoleGroupData trialRoleGroupData = ViewModel.CurUseTrialRoleGroupData();
		int? groupId = selectedGroupId ?? trialRoleGroupData?.TrialRoleGroupId;
		List<TrialRoleGroupData> list = ViewModel.GetTrialRoleList() ?? new List<TrialRoleGroupData>();
		int num = -1;
		if (groupId.HasValue)
		{
			num = list.FindIndex((TrialRoleGroupData data) => data.TrialRoleGroupId == groupId.Value);
		}
		if (num < 0)
		{
			num = list.FindIndex((TrialRoleGroupData data) => data.IsUnlocked());
		}
		if (num < 0)
		{
			num = 0;
		}
		((RoleItemList != null && num >= 0 && num < RoleItemList.Count) ? RoleItemList[num] : null)?.SelectItem();
	}

	public void SetSelectRoleItemCallback(Action<int> callback)
	{
		SelectRoleItemCallback = callback;
	}

	public void SetCanSelectRoleItemCallback(Func<bool> callback)
	{
		CanSelectRoleItemCallback = callback;
	}
}
