using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WeaponListComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUpdateDataList_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WeaponListComponent _003C_003E4__this;

		public List<WeaponDataBase> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WeaponListComponent weaponListComponent = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					weaponListComponent.WeaponDataList = dataList;
					weaponListComponent.ScrollView.SetActive(dataList.Count > 1);
					UniTask val = weaponListComponent.ScrollView.RefreshByDataAsync(weaponListComponent.WeaponDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateDataList_003Ed__6>(ref val2, ref this);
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

	private List<WeaponDataBase>? WeaponDataList;

	private GenericScrollViewNew<WeaponItemSmallItemGrid, WeaponDataBase>? ScrollView;

	private Action? OnWeaponChangeCallBack;

	public void Init(UUIScrollViewWithScrollbarComponent scrollView)
	{
		ScrollView = new GenericScrollViewNew<WeaponItemSmallItemGrid, WeaponDataBase>(scrollView, InitWeaponItem);
	}

	protected WeaponItemSmallItemGrid InitWeaponItem()
	{
		WeaponItemSmallItemGrid weaponItemSmallItemGrid = new WeaponItemSmallItemGrid();
		weaponItemSmallItemGrid.BindOnExtendToggleStateChanged(OnToggleClick);
		weaponItemSmallItemGrid.BindOnCanExecuteChange(CanToggleExecuteChange);
		return weaponItemSmallItemGrid;
	}

	public void SetWeaponChangeCallBack(Action callBack)
	{
		OnWeaponChangeCallBack = callBack;
	}

	[AsyncStateMachine(typeof(_003CUpdateDataList_003Ed__6))]
	public UniTask UpdateDataList(List<WeaponDataBase> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateDataList_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateDataList_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetCurSelect(int selectedIndex)
	{
		if (WeaponDataList != null && selectedIndex >= 0 && selectedIndex < WeaponDataList.Count && selectedIndex != ScrollView.GetGenericLayout().GetSelectedGridIndex())
		{
			WeaponItemSmallItemGrid scrollItemByIndex = ScrollView.GetScrollItemByIndex(selectedIndex);
			if (scrollItemByIndex != null)
			{
				scrollItemByIndex?.SetSelected(bSelected: true);
				OnItemToggleCallBack(selectedIndex);
			}
		}
	}

	private bool CanToggleExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		return GetCurSelectedData() != data;
	}

	private void OnToggleClick(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)callbackParameter.State == 1 && callbackParameter.MediumItemGrid is WeaponItemSmallItemGrid weaponItemSmallItemGrid)
		{
			OnItemToggleCallBack(weaponItemSmallItemGrid.GridIndex);
		}
	}

	private void OnItemToggleCallBack(int index)
	{
		ScrollView.GetGenericLayout()?.DeselectCurrentGridProxy();
		ScrollView.GetGenericLayout()?.SelectGridProxy(index);
		OnWeaponChangeCallBack?.Invoke();
	}

	public WeaponDataBase? GetCurSelectedData()
	{
		int selectedGridIndex = ScrollView.GetGenericLayout().GetSelectedGridIndex();
		if (WeaponDataList == null || selectedGridIndex < 0 || selectedGridIndex >= WeaponDataList.Count)
		{
			return null;
		}
		return WeaponDataList[selectedGridIndex];
	}

	public void CancelSelect()
	{
		ScrollView.GetGenericLayout()?.DeselectCurrentGridProxy();
	}
}
