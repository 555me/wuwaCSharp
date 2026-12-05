using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiNavigation.Enum;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public abstract class NavigationSelectableBase(ULGUIBehaviour selectable, string type, List<string> paramList)
{
	protected bool IsInteractive = true;

	protected ULGUIBehaviour? Selectable = selectable;

	protected TsUiNavigationBehaviorListener? Listener;

	protected SpecialPanelHandleBase? PanelHandle;

	protected ENavigationSelectableDefine Type = (ENavigationSelectableDefine)Enum.Parse(typeof(ENavigationSelectableDefine), type);

	protected List<string>? ParamList = paramList;

	public void Init()
	{
		OnInit();
	}

	public void Start()
	{
		OnStart();
	}

	public void Clear()
	{
		OnClear();
	}

	public bool CanFocus()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInteractive)
		{
			return false;
		}
		if (Selectable == null || !((UnrealObject)Selectable).IsValid())
		{
			return false;
		}
		return Selectable.RootUIComp.Get().IsUIActiveInHierarchy();
	}

	public bool CanFocusInScrollOrLayout()
	{
		return OnCanFocusInScrollOrLayout();
	}

	public bool IsActive()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInteractive)
		{
			return false;
		}
		if (Selectable == null || !((UnrealObject)Selectable).IsValid())
		{
			return false;
		}
		return Selectable.RootUIComp.Get().IsUIActiveInHierarchy();
	}

	public void SetIsInteractive(bool value)
	{
		IsInteractive = value;
	}

	public ULGUIBehaviour GetSelectable()
	{
		return Selectable;
	}

	public void SetListener(TsUiNavigationBehaviorListener listener)
	{
		Listener = listener;
	}

	public void SetPanelHandle(SpecialPanelHandleBase panelHandle)
	{
		PanelHandle = panelHandle;
	}

	public string GetTipsTextId()
	{
		return OnGetTipsTextId();
	}

	public bool CheckFindNavigationBefore()
	{
		if (UiLayer.Instance.IsInMask())
		{
			return false;
		}
		return OnCheckFindNavigationBefore();
	}

	public bool CheckFindOpposite()
	{
		if (!Listener.IsCanFocus())
		{
			return false;
		}
		return OnCheckFindOpposite();
	}

	public bool CheckFindNavigationAfter(TsUiNavigationBehaviorListener? findListener)
	{
		return OnCheckFindNavigationAfter(findListener);
	}

	public bool HandlePointerEnter(ULGUIPointerEventData eventData)
	{
		if (!IsAllowNavigationByGroup())
		{
			return false;
		}
		if (!IsAllowNavigationBySelfParam(eventData))
		{
			return false;
		}
		if (!IsAllowCrossNavigationGroup())
		{
			return false;
		}
		return OnHandlePointerEnter(eventData);
	}

	public bool HandlePointerSelect(ULGUIPointerEventData eventData)
	{
		if (!IsAllowCrossNavigationGroup())
		{
			return false;
		}
		return OnHandlePointerSelect(eventData);
	}

	public bool IsIgnoreScrollOrLayoutCheckInSwitchGroup()
	{
		return OnIsIgnoreScrollOrLayoutCheck();
	}

	public UUISelectableComponent? FindLoopScrollViewNavigationComponent(FVector direction, UINavigationWrapMode wrapMode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return OnFindLoopScrollViewNavigationComponent(direction, wrapMode);
	}

	public UUISelectableComponent? FindMultiTemplateScrollViewNavigationComponent(FVector direction, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, ELGUINavigationDirection directionType, float navigateTolerance, float navigateToleranceReverse)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		(UUISelectableComponent, bool, int) tuple = OnFindMultiTemplateScrollViewNavigationComponent(direction, wrapMode, priorityMode, navigateTolerance, navigateToleranceReverse);
		var (val, _, _) = tuple;
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)val).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
		}
		TsUiNavigationBehaviorListener targetListener = obj as TsUiNavigationBehaviorListener;
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = Listener.PanelConfig?.HandleAfterFindOpposite(directionType, Listener, targetListener, tuple.Item2);
		if (tuple.Item3 != -1 && tsUiNavigationBehaviorListener == null)
		{
			FindMultiTemplateNavigationListener findMultiTemplateNavigationListener = new FindMultiTemplateNavigationListener();
			findMultiTemplateNavigationListener.PanelConfig = Listener.PanelConfig;
			findMultiTemplateNavigationListener.AddParam(new object[2] { Listener, tuple.Item3 });
			Listener.PanelConfig?.SetFindNavigationAction(findMultiTemplateNavigationListener);
			UiNavigationNewController.Instance.MarkViewHandleRefreshNavigationDirty();
		}
		return tsUiNavigationBehaviorListener?.GetSelectableComponent();
	}

	public void MultiTemplateScrollViewScrollToIndex(int findIndex, bool bScrollToTop)
	{
		UUIScrollViewWithScrollbarComponent? scrollView = Listener.ScrollProxy.ScrollView;
		((UUIMultiTemplateScrollViewComponent)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null)).TryScrollToGridIndex(findIndex, bScrollToTop);
	}

	public void NotifyFocusListener(bool isSameListener)
	{
		OnNotifyFocusListener(isSameListener);
	}

	protected bool IsAllowNavigationByGroup()
	{
		if (string.IsNullOrEmpty(Listener.GroupName))
		{
			return false;
		}
		NavigationGroup navigationGroup = Listener.PanelConfig.GetNavigationGroup(Listener.GroupName);
		if (navigationGroup == null)
		{
			return false;
		}
		if (navigationGroup.GroupType != 0)
		{
			return false;
		}
		return true;
	}

	protected virtual string OnGetTipsTextId()
	{
		string result = default;
		if (!Listener.HotKeyTipsTextIdMap.TryGetValue(EHotKeyNameStateType.Normal, ref result))
		{
			return string.Empty;
		}
		return result;
	}

	protected virtual bool OnCheckFindNavigationBefore()
	{
		return true;
	}

	protected virtual bool OnCheckFindOpposite()
	{
		return true;
	}

	protected virtual bool OnCheckFindNavigationAfter(TsUiNavigationBehaviorListener? findListener)
	{
		return true;
	}

	protected virtual bool IsAllowNavigationBySelfParam(ULGUIPointerEventData eventData)
	{
		return true;
	}

	protected virtual bool OnCanFocusInScrollOrLayout()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInteractive)
		{
			return false;
		}
		if (!Selectable.RootUIComp.Get().IsUIActiveInHierarchy())
		{
			return false;
		}
		return true;
	}

	protected virtual bool OnHandlePointerEnter(ULGUIPointerEventData eventData)
	{
		return true;
	}

	protected virtual bool OnIsIgnoreScrollOrLayoutCheck()
	{
		return false;
	}

	protected virtual UUISelectableComponent? OnFindLoopScrollViewNavigationComponent(FVector direction, UINavigationWrapMode wrapMode)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		UUISelectableComponent val = null;
		if (Listener.HasLoopScrollView())
		{
			int num = 0;
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = Listener;
			while (num < 20)
			{
				val = Listener.ScrollProxy.ScrollView.FindNavigationComponent(tsUiNavigationBehaviorListener.GetSelectableComponent(), direction, wrapMode, false);
				if (val == null)
				{
					break;
				}
				object obj;
				if (val == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)val).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null);
				}
				tsUiNavigationBehaviorListener = obj as TsUiNavigationBehaviorListener;
				num++;
				if (tsUiNavigationBehaviorListener != null && tsUiNavigationBehaviorListener.IsCanFocus())
				{
					break;
				}
			}
		}
		return val;
	}

	protected virtual (UUISelectableComponent?, bool, int) OnFindMultiTemplateScrollViewNavigationComponent(FVector direction, UINavigationWrapMode wrapMode, UINavigationPriorityMode priorityMode, float navigateTolerance, float navigateToleranceReverse)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		UUISelectableComponent item = null;
		int item2 = -1;
		if (!Listener.HasMultiTemplateScrollView())
		{
			return (item, true, item2);
		}
		UUIScrollViewWithScrollbarComponent? scrollView = Listener.ScrollProxy.ScrollView;
		UUIMultiTemplateScrollViewComponent val = (UUIMultiTemplateScrollViewComponent)(object)((scrollView is UUIMultiTemplateScrollViewComponent) ? scrollView : null);
		item2 = val.FindNavigationIndex(Listener.GetSelectableComponent(), direction, wrapMode, priorityMode, navigateTolerance, navigateToleranceReverse);
		if (item2 == -1)
		{
			return (item, true, item2);
		}
		item = (val.IsInDisplayRange(item2, true) ? val.GetNavigationComponentByGridIndex(item2) : null);
		int gridIndexByChildComponent = val.GetGridIndexByChildComponent(Listener.GetSelectableComponent());
		bool multiTemplateScrollPositiveFind = Listener.ScrollProxy.GetMultiTemplateScrollPositiveFind(direction, gridIndexByChildComponent, item2);
		NavigationGroup navigationGroup = Listener.GetNavigationGroup();
		if (!multiTemplateScrollPositiveFind && !Listener.ScrollProxy.IsNeedReturnBestPick(direction, navigationGroup))
		{
			Listener.ScrollProxy.SetScrollProgress(direction.X < 0f || direction.Z > 0f);
			return (null, multiTemplateScrollPositiveFind, -1);
		}
		Listener.ScrollProxy.TryMultiTemplateScrollToGridIndex(gridIndexByChildComponent, item2);
		if (Listener.ScrollProxy.IsNeedSlideToEdge(gridIndexByChildComponent, item2, multiTemplateScrollPositiveFind, navigationGroup))
		{
			Listener.ScrollProxy.SetScrollProgress(direction.X > 0f || direction.Z < 0f);
		}
		return (item, multiTemplateScrollPositiveFind, item2);
	}

	private bool IsAllowCrossNavigationGroup()
	{
		if (Listener.PanelConfig == null)
		{
			return false;
		}
		if (UiNavigationGlobalData.IsAllowCrossNavigationGroup)
		{
			return true;
		}
		TsUiNavigationBehaviorListener focusListener = Listener.PanelConfig.GetFocusListener();
		if (focusListener == null)
		{
			return true;
		}
		NavigationGroup navigationGroup = Listener.PanelConfig.GetNavigationGroup(focusListener.GroupName);
		if (navigationGroup == null)
		{
			return false;
		}
		if (navigationGroup.GroupName != Listener.GroupName)
		{
			return false;
		}
		if (navigationGroup.AllowNavigationInSelfDynamic)
		{
			return true;
		}
		if (Listener.ScrollViewActor == null && focusListener.ScrollViewActor == null && Listener.LayoutActor == null && focusListener.LayoutActor == null)
		{
			return false;
		}
		if (Listener.ScrollViewActor != focusListener.ScrollViewActor)
		{
			return false;
		}
		if (Listener.LayoutActor != focusListener.LayoutActor)
		{
			return false;
		}
		return true;
	}

	protected virtual void OnNotifyFocusListener(bool isSameListener)
	{
	}

	protected abstract bool OnHandlePointerSelect(ULGUIPointerEventData eventData);

	protected virtual void OnInit()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnClear()
	{
	}

	public new ENavigationSelectableDefine GetType()
	{
		return Type;
	}
}
