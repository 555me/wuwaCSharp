using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BeginnerCarnivalChoseRoleView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BeginnerCarnivalChoseRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BeginnerCarnivalChoseRoleView beginnerCarnivalChoseRoleView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					beginnerCarnivalChoseRoleView.CurSelectedItem = new SmallItemGrid();
					UniTask val = beginnerCarnivalChoseRoleView.CurSelectedItem.CreateThenShowByActorAsync(((UActorComponent)beginnerCarnivalChoseRoleView.GetItem(3)).GetOwner());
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
				beginnerCarnivalChoseRoleView.SelectionScrollView = new GenericScrollViewNew<RoleSelectItem, int>(beginnerCarnivalChoseRoleView.GetScrollViewWithScrollbar(2), beginnerCarnivalChoseRoleView.CreateSelectionItem);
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

	private int RoleId;

	private GenericScrollViewNew<RoleSelectItem, int>? SelectionScrollView;

	private SmallItemGrid? CurSelectedItem;

	public BeginnerCarnivalChoseRoleView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickConfirmBtn)) };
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

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Nullable newbieCarnivalParam = BeginnerCarnivalConfig.Instance.GetNewbieCarnivalParam(BeginnerCarnivalController.Instance.ActivityId);
		List<int> list;
		if (newbieCarnivalParam.HasValue)
		{
			NewbieCarnivalParam value = newbieCarnivalParam.Value;
			list = new List<int>(value.GetRolesArray());
		}
		else
		{
			list = new List<int>();
		}
		List<int> list2 = list;
		SelectionScrollView?.RefreshByData(list2, () =>
		{
			int choseRoleId = BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().ChoseRoleId;
			int val = list2.IndexOf(choseRoleId);
			GenericLayout<RoleSelectItem, int>? genericLayout = SelectionScrollView.GetGenericLayout();
			int num = Math.Max(val, 0);
			genericLayout.SelectGridProxy(num);
			OnItemSelect(list2[num]);
			RoleId = list2[num];
		});
		BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().SetChoseRoleViewEnter();
	}

	private void OnClickConfirmBtn()
	{
		if (RoleId != BeginnerCarnivalController.Instance.GetBeginnerCarnivalData().ChoseRoleId)
		{
			BeginnerCarnivalController.Instance.NewbieCarnivalSwitchRoleRequest(RoleId);
		}
		CloseMe();
	}

	private RoleSelectItem CreateSelectionItem()
	{
		return new RoleSelectItem
		{
			ToggleCallBack = SelectItemByIndex,
			CanToggleChange = CanToggleChange
		};
	}

	private void SelectItemByIndex(int gridIndex, int roleId)
	{
		SelectionScrollView?.GetGenericLayout()?.SelectGridProxy(gridIndex);
		OnItemSelect(roleId);
		RoleId = roleId;
	}

	private bool CanToggleChange(int gridIndex)
	{
		return gridIndex != SelectionScrollView?.GetGenericLayout()?.GetSelectedGridIndex();
	}

	private void OnItemSelect(int roleId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleId).Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(4), value.Name);
		CharacterSmallItemGrid parameters = new CharacterSmallItemGrid
		{
			Data = null,
			ItemConfigId = roleId
		};
		CurSelectedItem?.Apply(parameters);
	}
}
