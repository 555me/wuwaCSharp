using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleResonancePanelHandle(string type) : SpecialPanelHandleBase(type)
{
	private const int MAX_NUM = 6;

	public string GroupName = "";

	private TsUiNavigationBehaviorListener? DefaultListener;

	private readonly List<TsUiNavigationBehaviorListener> LockListInternal = new List<TsUiNavigationBehaviorListener>();

	private bool SortLockListDirty;

	private readonly List<TsUiNavigationBehaviorListener> UnLockListInternal = new List<TsUiNavigationBehaviorListener>();

	private bool SortUnLockListDirty;

	private IReadOnlyList<TsUiNavigationBehaviorListener> LockList
	{
		get
		{
			if (SortLockListDirty)
			{
				SortLockListDirty = false;
				LockListInternal.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Unknown result type (might be due to invalid IL or missing references)
					int num = (((UnrealObject)aListener).IsValid() ? ((ULGUIBehaviour)aListener).RootUIComp.Get().GetFlattenHierarchyIndex() : 0);
					int value = (((UnrealObject)bListener).IsValid() ? ((ULGUIBehaviour)bListener).RootUIComp.Get().GetFlattenHierarchyIndex() : 0);
					return num.CompareTo(value);
				});
			}
			return LockListInternal;
		}
	}

	private IReadOnlyList<TsUiNavigationBehaviorListener> UnLockList
	{
		get
		{
			if (SortUnLockListDirty)
			{
				SortUnLockListDirty = false;
				UnLockListInternal.Sort((TsUiNavigationBehaviorListener aListener, TsUiNavigationBehaviorListener bListener) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0011: Unknown result type (might be due to invalid IL or missing references)
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0030: Unknown result type (might be due to invalid IL or missing references)
					int num = (((UnrealObject)aListener).IsValid() ? ((ULGUIBehaviour)aListener).RootUIComp.Get().GetFlattenHierarchyIndex() : 0);
					int value = (((UnrealObject)bListener).IsValid() ? ((ULGUIBehaviour)bListener).RootUIComp.Get().GetFlattenHierarchyIndex() : 0);
					return num.CompareTo(value);
				});
			}
			return UnLockListInternal;
		}
	}

	protected override List<TsUiNavigationBehaviorListener> OnGetSuitableNavigationListenerList(bool isDefault)
	{
		if (DefaultListener != null)
		{
			if (DefaultListener.IsCanFocus())
			{
				return new List<TsUiNavigationBehaviorListener> { DefaultListener };
			}
			int num = 6 - LockList.Count;
			int num2 = 0;
			for (int i = 0; i < LockList.Count; i++)
			{
				if (LockList[i] == DefaultListener)
				{
					num2 = i;
					break;
				}
			}
			return new List<TsUiNavigationBehaviorListener> { UnLockList[num + num2] };
		}
		return new List<TsUiNavigationBehaviorListener>();
	}

	public void SetToggleSelectByGroupName(string groupName)
	{
		NavigationGroup navigationGroup = GetNavigationGroup(groupName);
		if (navigationGroup == null)
		{
			return;
		}
		GroupName = groupName;
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((behaviorComponent is UUIExtendToggle) ? behaviorComponent : null);
			if (val != null)
			{
				val.bToggleOnSelect = true;
			}
		}
	}

	public void ResetToggleSelect()
	{
		NavigationGroup navigationGroup = GetNavigationGroup(GroupName);
		if (navigationGroup == null)
		{
			return;
		}
		GroupName = "";
		foreach (TsUiNavigationBehaviorListener listener in navigationGroup.ListenerList)
		{
			ULGUIBehaviour behaviorComponent = listener.GetBehaviorComponent();
			UUIExtendToggle val = (UUIExtendToggle)(object)((behaviorComponent is UUIExtendToggle) ? behaviorComponent : null);
			if (val != null)
			{
				val.bToggleOnSelect = false;
			}
		}
	}

	public void SetDefaultNavigationListener(TsUiNavigationBehaviorListener? listener)
	{
		DefaultListener = listener;
	}

	public void AddLockNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		LockListInternal.Add(listener);
		SortLockListDirty = true;
	}

	public void AddUnLockNavigationListener(TsUiNavigationBehaviorListener listener)
	{
		UnLockListInternal.Add(listener);
		SortUnLockListDirty = true;
	}
}
