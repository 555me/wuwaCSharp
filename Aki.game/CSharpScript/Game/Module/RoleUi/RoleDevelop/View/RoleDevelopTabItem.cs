using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopTabItem : SyncGridProxyAbstract<RoleDevelopTabItemCellData>
{
	private enum EComponentType
	{
		Toggle,
		RoleTexture,
		DevelopTagItem,
		EmptyTexture,
		TitleText,
		NameText,
		AddButton,
		ChangeButton
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDevelopTagItemAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopTagItem item;

		public RoleDevelopTabItem _003C_003E4__this;

		public ERoleDevelopHotRoleTag roleTagType;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopTabItem roleDevelopTabItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = item.CreateByActorAsync(((UActorComponent)roleDevelopTabItem.GetItem(2)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadDevelopTagItemAsync_003Ed__14>(ref val2, ref this);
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
				item.RefreshByData(roleTagType);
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

	private int TypeId;

	private UUIExtendToggle? Toggle;

	private Action<int, UUIExtendToggle>? ToggleFunc;

	private Func<int, bool>? OnCanToggleClicked;

	private RoleDevelopTagItem? DevelopTagItem;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		num++;
		span2[num] = (6, new Action(OnAddButtonClick));
		num++;
		span2[num] = (7, new Action(OnChangeButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
	}

	public void BindOnToggleFunc(Action<int, UUIExtendToggle> toggleFunc)
	{
		ToggleFunc = toggleFunc;
	}

	public void BindCanToggleExecuteChange(Func<int, bool> toggle)
	{
		OnCanToggleClicked = toggle;
	}

	private bool CanToggleExecuteChange()
	{
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked(TypeId);
		}
		return true;
	}

	public override void Refresh(RoleDevelopTabItemCellData data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TypeId = data.TypeId;
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		RefreshView();
	}

	private void RefreshView()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		bool flag = devTargetRoleId > 0;
		((UUIItem)GetTexture(1)).SetUIActive(flag);
		((UUIItem)GetTexture(3)).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "RoleProject_Target");
		if (flag)
		{
			RoleDevelopData roleDevelopData = RoleDevelopModel.Instance.GetRoleDevelopData(devTargetRoleId);
			GetText(5).SetText(roleDevelopData.GetDevelopRoleData().GetName(), true);
			RefreshDevelopTagItem(roleDevelopData.GetHotRoleTag());
			SetRoleIcon(roleDevelopData.GetDevelopRoleData().GetRoleIconPath(), GetTexture(1), devTargetRoleId);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "RoleProject_NoneTarget");
			RefreshDevelopTagItem(ERoleDevelopHotRoleTag.None);
		}
	}

	private void RefreshDevelopTagItem(ERoleDevelopHotRoleTag roleTagType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(LoadDevelopTagItemAsync(DevelopTagItem = new RoleDevelopTagItem(), roleTagType));
	}

	[AsyncStateMachine(typeof(_003CLoadDevelopTagItemAsync_003Ed__14))]
	private UniTask LoadDevelopTagItemAsync(RoleDevelopTagItem item, ERoleDevelopHotRoleTag roleTagType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDevelopTagItemAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.item = item;
		obj.roleTagType = roleTagType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDevelopTagItemAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetSelectToggle(EToggleState state = (EToggleState)1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, false, false, true);
		ToggleFunc(TypeId, Toggle);
	}

	public UUIItem? GetButtonItem()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		Nullable val = ((extendToggle != null) ? new Nullable(((ULGUIBehaviour)extendToggle).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunc(TypeId, Toggle);
		}
	}

	private void OnAddButtonClick()
	{
		RoleController.OpenRoleDevelopSelectTargetView(ERoleDevelopUpdateTargetSource.Detection);
	}

	private void OnChangeButtonClick()
	{
		RoleController.OpenRoleDevelopSelectTargetView(ERoleDevelopUpdateTargetSource.Detection, RoleDevelopModel.Instance.DevTargetRoleId);
	}
}
