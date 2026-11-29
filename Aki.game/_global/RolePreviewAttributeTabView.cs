using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RolePreviewAttributeTabView : UiTabViewBase
{
	private enum EPreviewAttributeViewNode
	{
		TextName,
		IconAttribute,
		TextAttribute,
		AttributeLayout,
		TextDescription,
		LayoutRoleTag,
		ItemRoleTag,
		ButtonRoleTag,
		IconAttributeBg
	}

	protected RoleViewAgent? RoleViewAgent;

	protected RoleDataBase? RoleInstance;

	private GenericLayoutNew<CSharpScript.Game.Module.RoleUi.RoleAttributeItem>? AttributeLayout;

	private GenericLayout<RoleTagSmallIconItem, int>? RoleTagLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIText)),
			(5, typeof(UUIHorizontalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(RoleTagClick)) };
	}

	protected override void OnStart()
	{
		RoleViewAgent = ExtraParams as RoleViewAgent;
		if (RoleViewAgent == null)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)59, "RoleViewAgent为空", new ReadOnlySpan<(string, object)>(("界面名称", (object)"RolePreviewAttributeTabView")));
			return;
		}
		AttributeLayout = new GenericLayoutNew<CSharpScript.Game.Module.RoleUi.RoleAttributeItem>((UUILayoutBase)(object)GetVerticalLayout(3), InitRoleAttributeItem);
		RoleTagLayout = new GenericLayout<RoleTagSmallIconItem, int>((UUILayoutBase)(object)GetHorizontalLayout(5), InitRoleTagItem);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RoleSystemChangeRole, OnRoleChange);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleSystemChangeRole, (Delegate)new Action<int>(OnRoleChange));
	}

	protected override void OnBeforeShow()
	{
		PlayMontageStart();
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		OnRefresh(curSelectRoleId);
	}

	protected override void OnBeforeDestroy()
	{
		RoleInstance = null;
		AttributeLayout?.ClearChildren();
		AttributeLayout = null;
	}

	private void OnRoleChange(int roleId)
	{
		PlayMontageStartWithReLoop();
		OnRefresh(roleId);
	}

	protected void PlayMontageStart()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
	}

	protected void PlayMontageStartWithReLoop()
	{
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform, reLoop: false, reLoopFromLoopToStart: true);
	}

	private void OnRefresh(int roleId)
	{
		RoleInstance = RoleModel.Instance.GetRoleDataById(roleId);
		if (RoleInstance != null)
		{
			UpdateName();
			UpdateAttributeInfo();
			UpdateAttributeLayout();
			UpdateDescription();
			UpdateRoleTag();
		}
	}

	private void UpdateAttributeInfo()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Nullable elementInfo = RoleInstance.GetElementInfo();
		if (elementInfo.HasValue)
		{
			ElementInfo value = elementInfo.Value;
			string icon = value.Icon;
			UUITexture? texture = GetTexture(1);
			RoleInfo roleConfig = RoleInstance.GetRoleConfig();
			SetElementIcon(icon, texture, roleConfig.ElementId);
			value = elementInfo.Value;
			string icon2 = value.Icon;
			SetSpriteByPath(icon2, GetSprite(8), setSize: false);
			ElementInfoConfig instance = ElementInfoConfig.Instance;
			value = elementInfo.Value;
			string elementInfoLocalName = instance.GetElementInfoLocalName(value.Name);
			GetText(2).SetText(elementInfoLocalName, true);
		}
	}

	private void UpdateName()
	{
		GetText(0).SetText(RoleInstance.GetName(), true);
	}

	private void UpdateAttributeLayout()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		Nullable favorRoleInfoConfig = RoleFavorConfig.Instance.GetFavorRoleInfoConfig(RoleInstance.GetRoleId());
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		string weaponTypeName = WeaponConfig.Instance.GetWeaponTypeName(roleConfig.WeaponType);
		AttributeInfo item = new AttributeInfo
		{
			Name = "Text_Weapon_Text",
			CurText = weaponTypeName
		};
		list.Add(item);
		if (favorRoleInfoConfig.HasValue)
		{
			FavorRoleInfo value = favorRoleInfoConfig.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Sex, (string)null);
			AttributeInfo item2 = new AttributeInfo
			{
				Name = "PrefabTextItem_3159729083_Text",
				CurText = localTextNew
			};
			list.Add(item2);
			value = favorRoleInfoConfig.Value;
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.Country, (string)null);
			AttributeInfo item3 = new AttributeInfo
			{
				Name = "PrefabTextItem_3969856612_Text",
				CurText = localTextNew2
			};
			list.Add(item3);
			value = favorRoleInfoConfig.Value;
			string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew(value.Influence, (string)null);
			AttributeInfo item4 = new AttributeInfo
			{
				Name = "PrefabTextItem_152395022_Text",
				CurText = localTextNew3
			};
			list.Add(item4);
		}
		string localTextNew4 = ConfigMultiTextLang.GetLocalTextNew(RoleFavorUtil.GetCurLanguageCvName(RoleInstance.GetRoleId()), (string)null);
		AttributeInfo item5 = new AttributeInfo
		{
			Name = "Text_CharacterVoice_Text",
			CurText = localTextNew4
		};
		list.Add(item5);
		bool flag = true;
		foreach (IAttributeInfo item6 in list)
		{
			item6.ShowArrow = false;
			item6.InnerShowBg = flag;
			flag = !flag;
		}
		AttributeLayout?.RebuildLayoutByDataNew(list);
	}

	private ILayoutItem<CSharpScript.Game.Module.RoleUi.RoleAttributeItem> InitRoleAttributeItem(object data, UUIItem uiItem, int index)
	{
		CSharpScript.Game.Module.RoleUi.RoleAttributeItem roleAttributeItem = new CSharpScript.Game.Module.RoleUi.RoleAttributeItem();
		roleAttributeItem.SetRootActor(((UActorComponent)uiItem).GetOwner());
		roleAttributeItem.Refresh((IAttributeInfo)data);
		return new LayoutItem<CSharpScript.Game.Module.RoleUi.RoleAttributeItem>
		{
			Key = index,
			Value = roleAttributeItem
		};
	}

	private void UpdateRoleTag()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(RoleInstance.GetRoleConfig());
		RoleTagLayout.RefreshByData(new List<int>(roleTagByRoleInfo));
	}

	private void UpdateDescription()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		GetText(4).ShowTextNew(roleConfig.Introduction);
	}

	private RoleTagSmallIconItem InitRoleTagItem()
	{
		return new RoleTagSmallIconItem();
	}

	protected void RoleTagClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = RoleInstance.GetRoleConfig();
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig);
		UiManager.Instance.OpenView(EUiViewName.RoleTagDetailView, roleTagByRoleInfo);
	}
}
