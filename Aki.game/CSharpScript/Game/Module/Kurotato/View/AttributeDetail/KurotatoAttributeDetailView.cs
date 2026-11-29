using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.AttributeDetail;

public class KurotatoAttributeDetailView : UiViewBase
{
	private enum EAttributeView
	{
		ItemCaption,
		AttributeContent,
		ItemAttribute
	}

	private PopupCaptionItem? CaptionItem;

	private GenericLayout<KurotatoRoleAttributeItem, IKurotatoRoleSkillInfo>? AttrLayout;

	private FOnKSCAllAttrChange? AttrListenDelegate;

	public KurotatoAttributeDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnBackButtonClick);
		CaptionItem.SetTitleLocalText("PrefabTextItem_1302715335_Text");
		CaptionItem.SetHelpCallBack(() =>
		{
			int helpIdAttrInfo = KurotatoConfig.Instance.GetHelpIdAttrInfo();
			HelpController.Instance.OpenHelpById(helpIdAttrInfo);
		});
		AttrLayout = new GenericLayout<KurotatoRoleAttributeItem, IKurotatoRoleSkillInfo>((UUILayoutBase)(object)GetVerticalLayout(1), InitAttrItem);
		RefreshAttrList();
		EventSystem.Instance.Emit(EEventName.AttributeComponentEvent, p1: true);
		EventSystem.Instance.Add<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnAttrChanged);
		AttrListenDelegate = DelegateUtils.ToManualReleaseDelegate<FOnKSCAllAttrChange>((Delegate)new Action<EKSC_AttrType, int, int>(OnKscAttrChanged));
		KurotatoModel.Instance.BattleData.AssignAllPlayerAttrListen(AttrListenDelegate);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<IDictionary<int, int>>(EEventName.KurotatoOnPropertyUpdate, OnAttrChanged);
		if (AttrListenDelegate != null)
		{
			KurotatoModel.Instance.BattleData.RemoveAllPlayerAttrListen(AttrListenDelegate);
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<EKSC_AttrType, int, int>(OnKscAttrChanged));
			AttrListenDelegate = null;
		}
		CaptionItem.Destroy();
		if (AttrLayout != null)
		{
			AttrLayout = null;
		}
	}

	private void OnAttrChanged(IDictionary<int, int> propertyValues)
	{
		RefreshAttrList();
	}

	private void OnKscAttrChanged(EKSC_AttrType attrType, int oldValue, int newValue)
	{
		RefreshAttrList();
	}

	private void RefreshAttrList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		KurotatoModel instance = KurotatoModel.Instance;
		IReadOnlyList<KurotatoProperty> allProperty = KurotatoConfig.Instance.GetAllProperty();
		List<KurotatoProperty> list = new List<KurotatoProperty>();
		for (int i = 0; i < allProperty.Count; i++)
		{
			KurotatoProperty val = allProperty[i];
			if (val.RoleType != 0)
			{
				list.Add(allProperty[i]);
			}
		}
		list.Sort((KurotatoProperty a, KurotatoProperty b) =>
		{
			if (a.RoleType != b.RoleType)
			{
				return a.RoleType - b.RoleType;
			}
			if (a.Priority == 0 && b.Priority == 0)
			{
				return a.Id - b.Id;
			}
			int num2 = a.Priority - b.Priority;
			return (num2 == 0) ? (a.Id - b.Id) : num2;
		});
		List<IKurotatoRoleSkillInfo> list2 = new List<IKurotatoRoleSkillInfo>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			KurotatoProperty val2 = list[num];
			bool flag = instance.IsPropertyLocked(val2.Id);
			list2.Add(new KurotatoRoleSkillInfo
			{
				AttrId = val2.Id,
				Value = instance.GetPropertyValue(val2.Id),
				IsRecommend = false,
				BaseValue = val2.BasicValue,
				IsLocked = flag,
				LockedValue = (flag ? instance.GetPropertyLockedValue(val2.Id) : 0)
			});
		}
		AttrLayout.RefreshByData(list2, null, playGridAnim: true);
	}

	private KurotatoRoleAttributeItem InitAttrItem()
	{
		return new KurotatoRoleAttributeItem();
	}

	private void OnBackButtonClick()
	{
		CloseMe();
	}
}
