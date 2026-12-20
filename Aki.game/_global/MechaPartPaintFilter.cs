using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaPartPaintFilter : UiPanelBase
{
	private enum EComponent
	{
		FilterToggle,
		SelectText,
		SortToggle,
		OptionScrollView,
		OptionItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowMaskButton_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaPartPaintFilter _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MechaPartPaintFilter mechaPartPaintFilter = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mechaPartPaintFilter.MaskButton != null)
					{
						goto IL_00a2;
					}
					mechaPartPaintFilter.MaskButton = new DynamicMaskButton();
					mechaPartPaintFilter.MaskButton.SetButtonFunction(mechaPartPaintFilter.OnClickMask);
					UniTask val = mechaPartPaintFilter.MaskButton.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowMaskButton_003Ed__24>(ref val2, ref this);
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
				goto IL_00a2;
				IL_00a2:
				if (mechaPartPaintFilter.IsDestroyOrDestroying || mechaPartPaintFilter.WaitToDestroy)
				{
					mechaPartPaintFilter.MaskButton?.Destroy();
					mechaPartPaintFilter.MaskButton = null;
				}
				else if (mechaPartPaintFilter.IsOptionVisible && mechaPartPaintFilter.MaskButton != null)
				{
					mechaPartPaintFilter.MaskButton.SetAttachChildItem(mechaPartPaintFilter.RootItem);
					mechaPartPaintFilter.MaskButton.SetActive(visibility: true);
				}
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

	private GenericScrollViewNew<MechaPartPaintFilterItem, MechaPartPaintFilterItemData>? OptionScrollView;

	private readonly List<MechaPartPaintFilterItemData> OptionDataList = new List<MechaPartPaintFilterItemData>();

	private readonly HashSet<int> SelectedTypeIds = new HashSet<int>();

	private Action<List<EMechaPartType>>? SelectionChangeCallback;

	private Action? UnsupportedCallback;

	private DynamicMaskButton? MaskButton;

	private bool IsOptionVisible;

	private int SingleSelectTypeId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIExtendToggle)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		Func<MechaPartPaintFilterItem> gridProxyCreateFunction = CreateOptionItem;
		UUIItem? item = GetItem(4);
		AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
		OptionScrollView = new GenericScrollViewNew<MechaPartPaintFilterItem, MechaPartPaintFilterItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnFilterToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
		IsOptionVisible = false;
		HideMaskButton();
		MaskButton?.Destroy();
		MaskButton = null;
		OptionScrollView = null;
		OptionDataList.Clear();
		SelectedTypeIds.Clear();
		SingleSelectTypeId = 0;
		SelectionChangeCallback = null;
		UnsupportedCallback = null;
	}

	public void SetSelectionChangeCallback(Action<List<EMechaPartType>> callback)
	{
		SelectionChangeCallback = callback;
	}

	public void SetUnsupportedCallback(Action callback)
	{
		UnsupportedCallback = callback;
	}

	public void RefreshByData(MechaPartRootViewModel viewModel, int singleSelectPartTypeId)
	{
		OptionDataList.Clear();
		OptionDataList.Add(new MechaPartPaintFilterItemData
		{
			PartTypeId = 0,
			Selectable = HasSelectablePartType(viewModel)
		});
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				OptionDataList.Add(new MechaPartPaintFilterItemData
				{
					PartTypeId = i,
					Selectable = viewModel.CanPaintPartType((EMechaPartType)i)
				});
			}
		}
		SetSingleSelectType(singleSelectPartTypeId);
		SetOptionListExpanded(isExpanded: false);
	}

	public void RefreshByData(Func<EMechaPartType, bool> canPaintPartType, int singleSelectPartTypeId)
	{
		OptionDataList.Clear();
		OptionDataList.Add(new MechaPartPaintFilterItemData
		{
			PartTypeId = 0,
			Selectable = HasSelectablePartType(canPaintPartType)
		});
		for (int i = 1; i <= 5; i++)
		{
			if (MechaSystemConfig.Instance.GetPartTypeConfig(i).HasValue)
			{
				OptionDataList.Add(new MechaPartPaintFilterItemData
				{
					PartTypeId = i,
					Selectable = canPaintPartType((EMechaPartType)i)
				});
			}
		}
		SetSingleSelectType(singleSelectPartTypeId);
		SetOptionListExpanded(isExpanded: false);
	}

	public void RefreshSelectable(MechaPartRootViewModel viewModel)
	{
		bool selectable = HasSelectablePartType(viewModel);
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			MechaPartPaintFilterItemData mechaPartPaintFilterItemData = OptionDataList[i];
			if (mechaPartPaintFilterItemData.PartTypeId == 0)
			{
				mechaPartPaintFilterItemData.Selectable = selectable;
				continue;
			}
			mechaPartPaintFilterItemData.Selectable = viewModel.CanPaintPartType((EMechaPartType)mechaPartPaintFilterItemData.PartTypeId);
			if (!mechaPartPaintFilterItemData.Selectable)
			{
				SelectedTypeIds.Remove(mechaPartPaintFilterItemData.PartTypeId);
				if (SingleSelectTypeId == mechaPartPaintFilterItemData.PartTypeId)
				{
					SingleSelectTypeId = 0;
				}
			}
		}
		RefreshOptionList();
	}

	public void SetSingleSelectType(int partTypeId)
	{
		SelectedTypeIds.Clear();
		SingleSelectTypeId = 0;
		if (IsSelectableOption(partTypeId))
		{
			SingleSelectTypeId = partTypeId;
			SelectedTypeIds.Add(partTypeId);
		}
		RefreshOptionList();
	}

	private bool IsSelectableOption(int partTypeId)
	{
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			if (OptionDataList[i].PartTypeId == partTypeId)
			{
				return OptionDataList[i].Selectable;
			}
		}
		return false;
	}

	public void SetOptionListExpanded(bool isExpanded)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(isExpanded ? 1 : 0), false, false, false);
		}
		RefreshOptionVisible(isExpanded);
	}

	private static bool HasSelectablePartType(MechaPartRootViewModel viewModel)
	{
		for (int i = 1; i <= 5; i++)
		{
			if (viewModel.CanPaintPartType((EMechaPartType)i))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasSelectablePartType(Func<EMechaPartType, bool> canPaintPartType)
	{
		for (int i = 1; i <= 5; i++)
		{
			if (canPaintPartType((EMechaPartType)i))
			{
				return true;
			}
		}
		return false;
	}

	private void OnFilterToggleStateChange(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		RefreshOptionVisible((int)state == 1);
	}

	private void RefreshOptionVisible(bool isVisible)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IsOptionVisible = isVisible;
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(3);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(isVisible);
			}
		}
		if (isVisible)
		{
			UniTaskExtensions.Forget(ShowMaskButton());
		}
		else
		{
			HideMaskButton();
		}
	}

	[AsyncStateMachine(typeof(_003CShowMaskButton_003Ed__24))]
	private UniTask ShowMaskButton()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowMaskButton_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowMaskButton_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideMaskButton()
	{
		if (MaskButton != null)
		{
			MaskButton.ResetItemParent();
			MaskButton.SetActive(visibility: false);
		}
	}

	private void OnClickMask()
	{
		SetOptionListExpanded(isExpanded: false);
	}

	private void OnOptionToggle(int partTypeId, bool isChecked)
	{
		if (partTypeId == 0)
		{
			SelectedTypeIds.Clear();
			if (isChecked)
			{
				for (int i = 0; i < OptionDataList.Count; i++)
				{
					MechaPartPaintFilterItemData mechaPartPaintFilterItemData = OptionDataList[i];
					if (mechaPartPaintFilterItemData.PartTypeId != 0 && mechaPartPaintFilterItemData.Selectable)
					{
						SelectedTypeIds.Add(mechaPartPaintFilterItemData.PartTypeId);
					}
				}
			}
			else if (SingleSelectTypeId != 0)
			{
				SelectedTypeIds.Add(SingleSelectTypeId);
			}
		}
		else if (isChecked)
		{
			SelectedTypeIds.Add(partTypeId);
		}
		else
		{
			if (SelectedTypeIds.Count <= 1)
			{
				RefreshOptionList();
				return;
			}
			SelectedTypeIds.Remove(partTypeId);
		}
		if (SelectedTypeIds.Count == 1)
		{
			foreach (int selectedTypeId in SelectedTypeIds)
			{
				SingleSelectTypeId = selectedTypeId;
			}
		}
		RefreshOptionList();
		List<EMechaPartType> list = new List<EMechaPartType>(SelectedTypeIds.Count);
		foreach (int selectedTypeId2 in SelectedTypeIds)
		{
			list.Add((EMechaPartType)selectedTypeId2);
		}
		SelectionChangeCallback?.Invoke(list);
	}

	private void RefreshOptionList()
	{
		MechaPartPaintFilterItemData selectAllOption = GetSelectAllOption();
		bool flag = SelectedTypeIds.Count > 1;
		bool flag2 = false;
		bool flag3 = true;
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			MechaPartPaintFilterItemData mechaPartPaintFilterItemData = OptionDataList[i];
			if (mechaPartPaintFilterItemData.PartTypeId != 0)
			{
				mechaPartPaintFilterItemData.IsSelected = SelectedTypeIds.Contains(mechaPartPaintFilterItemData.PartTypeId);
				mechaPartPaintFilterItemData.CanDeselect = !mechaPartPaintFilterItemData.IsSelected | flag;
				if (mechaPartPaintFilterItemData.Selectable)
				{
					flag2 = true;
					flag3 &= mechaPartPaintFilterItemData.IsSelected;
				}
			}
		}
		if (selectAllOption != null)
		{
			selectAllOption.IsSelected = flag2 & flag3;
			selectAllOption.CanDeselect = true;
		}
		OptionScrollView?.RefreshByData(OptionDataList);
	}

	private MechaPartPaintFilterItemData? GetSelectAllOption()
	{
		for (int i = 0; i < OptionDataList.Count; i++)
		{
			if (OptionDataList[i].PartTypeId == 0)
			{
				return OptionDataList[i];
			}
		}
		return null;
	}

	private MechaPartPaintFilterItem CreateOptionItem()
	{
		MechaPartPaintFilterItem mechaPartPaintFilterItem = new MechaPartPaintFilterItem();
		mechaPartPaintFilterItem.SetToggleCallback(OnOptionToggle);
		mechaPartPaintFilterItem.SetUnsupportedCallback(OnOptionUnsupported);
		return mechaPartPaintFilterItem;
	}

	private void OnOptionUnsupported()
	{
		UnsupportedCallback?.Invoke();
	}
}
