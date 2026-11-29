using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Overview;

public class KurotatoAttributePanel : UiPanelBase
{
	private enum EChildComp
	{
		ToggleTab,
		LoopScroll,
		AttributeItem,
		ButtonMore
	}

	protected LoopScrollView<AttributeItem, IAttributeListItem>? LoopScrollView;

	private EKurotatoPropertyType SelectedType = EKurotatoPropertyType.Main;

	private Dictionary<int, int>? SavePropertyMap;

	private readonly Dictionary<int, IKurotatoAttrPreviewDelta> PreviewMap = new Dictionary<int, IKurotatoAttrPreviewDelta>();

	private FOnKSCAllAttrChange? AttrListenDelegate;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		num++;
		span2[num] = (3, new Action(OnClickMore));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CreateAttrList();
		RefreshAttrList();
		RefreshToggle();
		EventSystem.Instance.Add<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnPlayerAttrChanged);
		AttrListenDelegate = DelegateUtils.ToManualReleaseDelegate<FOnKSCAllAttrChange>((Delegate)new Action<EKSC_AttrType, int, int>(OnKscAttrChanged));
		KurotatoModel.Instance.BattleData.AssignAllPlayerAttrListen(AttrListenDelegate);
	}

	public void HideAllChangeFx()
	{
		if (LoopScrollView != null)
		{
			int displayGridStartIndex = LoopScrollView.GetDisplayGridStartIndex();
			int displayGridEndIndex = LoopScrollView.GetDisplayGridEndIndex();
			for (int i = Math.Max(0, displayGridStartIndex); i <= displayGridEndIndex; i++)
			{
				LoopScrollView.UnsafeGetGridProxy(i)?.HideChangeFx();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnPlayerAttrChanged);
		if (AttrListenDelegate != null)
		{
			KurotatoModel.Instance.BattleData.RemoveAllPlayerAttrListen(AttrListenDelegate);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int, int>(OnKscAttrChanged));
			AttrListenDelegate = null;
		}
	}

	private void OnPlayerAttrChanged(IDictionary<int, int> propertyValues)
	{
		RefreshAttributeList();
	}

	private void OnKscAttrChanged(EKSC_AttrType attrType, int oldValue, int newValue)
	{
		RefreshAttributeList();
	}

	public void SetSavePropertyMap(Dictionary<int, int>? propertyMap)
	{
		SavePropertyMap = propertyMap;
		if (LoopScrollView != null)
		{
			RefreshAttrList();
		}
	}

	public void ShowPreview(IReadOnlyList<IKurotatoAttrPreviewDelta> deltas)
	{
		PreviewMap.Clear();
		foreach (IKurotatoAttrPreviewDelta delta in deltas)
		{
			PreviewMap[delta.PropertyId] = delta;
		}
		if (LoopScrollView != null)
		{
			RefreshAttrList();
		}
	}

	public void ClearPreview()
	{
		PreviewMap.Clear();
		if (LoopScrollView != null)
		{
			RefreshAttrList();
		}
	}

	public void RefreshAttributeList()
	{
		if (LoopScrollView == null)
		{
			return;
		}
		List<IAttributeListItem> list = BuildAttrList();
		int displayGridStartIndex = LoopScrollView.GetDisplayGridStartIndex();
		int displayGridEndIndex = LoopScrollView.GetDisplayGridEndIndex();
		for (int i = Math.Max(0, displayGridStartIndex); i <= displayGridEndIndex && i < list.Count; i++)
		{
			IAttributeListItem attributeListItem = LoopScrollView.TryGetCachedData(i);
			if (attributeListItem != null && attributeListItem.AttrId == list[i].AttrId && attributeListItem.Value != list[i].Value)
			{
				list[i].JustChanged = true;
			}
		}
		LoopScrollView.RefreshByData(list);
	}

	protected bool OnCheckBattleChildViewPanelShowCondition()
	{
		return false;
	}

	private void CreateAttrList()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		LoopScrollView = new LoopScrollView<AttributeItem, IAttributeListItem>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new AttributeItem());
	}

	private void RefreshToggle()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)(SelectedType != EKurotatoPropertyType.Main), false, false, false);
	}

	private void RefreshAttrList()
	{
		LoopScrollView.RefreshByData(BuildAttrList());
	}

	private List<IAttributeListItem> BuildAttrList()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		bool flag = SavePropertyMap != null;
		List<KurotatoProperty> list = new List<KurotatoProperty>();
		foreach (KurotatoProperty item in KurotatoConfig.Instance.GetAllProperty())
		{
			KurotatoProperty current = item;
			if (current.RoleType == (int)SelectedType)
			{
				list.Add(current);
			}
		}
		NoLinq.SortStable<KurotatoProperty>(list, (Comparison<KurotatoProperty>)((KurotatoProperty left, KurotatoProperty right) => left.Priority.CompareTo(right.Priority)));
		List<IAttributeListItem> list2 = new List<IAttributeListItem>(list.Count);
		foreach (KurotatoProperty item2 in list)
		{
			KurotatoProperty current2 = item2;
			bool flag2 = !flag && instance.IsPropertyLocked(current2.Id);
			list2.Add(new AttributeListItem
			{
				AttrId = current2.Id,
				Value = (SavePropertyMap?.GetValueOrDefault(current2.Id, 0) ?? instance.GetPropertyValue(current2.Id)),
				IsRecommend = false,
				BaseValue = current2.BasicValue,
				IsLocked = flag2,
				LockedValue = (flag2 ? instance.GetPropertyLockedValue(current2.Id) : 0),
				Preview = PreviewMap.GetValueOrDefault(current2.Id)
			});
		}
		return list2;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		SelectedType = (((int)state != 1) ? EKurotatoPropertyType.Main : EKurotatoPropertyType.Sub);
		RefreshAttrList();
	}

	private void OnClickMore()
	{
		UiManager.Instance.OpenView(EUiViewName.KurotatoAttributeDetailView);
	}
}
