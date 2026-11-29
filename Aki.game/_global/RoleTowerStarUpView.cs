using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class RoleTowerStarUpView : UiViewBase
{
	private static class EChildType
	{
		public const int PnlLevelUp = 0;

		public const int TxtTitle = 1;

		public const int PnlLevelStar = 2;

		public const int UiItemStar = 3;

		public const int PnlRoleLeft = 4;

		public const int UiItemRoleAvatarTog = 5;

		public const int TexRolePix = 6;

		public const int TxtRoleName = 7;

		public const int PnlTag = 8;

		public const int TxtTagTitle = 9;

		public const int InfoItemScroll = 10;

		public const int UiItemInfoItem = 11;

		public const int PnlNextTarget = 12;

		public const int TxtNextTargetTitle = 13;

		public const int BtnConfirmB = 14;

		public const int CaptionItem = 15;

		public const int BgTag = 16;

		public const int TagSpr = 17;

		public const int TagText = 18;
	}

	private GenericLayout<RoleTowerPauseStarItem, bool>? StarLayout;

	private GenericScrollViewNew<RoleTowerInfoTextItem, RoleTowerPropBuffData>? InfoList;

	private GenericLayout<RoleTowerStarUpRoleAvatarItem, RoleTowerPropAvatarData>? RoleLayout;

	private UUIInturnAnimController? RoleListAnim;

	private UUIInturnAnimController? StarListAnim;

	private UUIInturnAnimController? InfoListAnim;

	private int CurSelectRoleId;

	public RoleTowerStarUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIHorizontalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIVerticalLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIScrollViewWithScrollbarComponent)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUIButtonComponent)),
			(15, typeof(UUIItem)),
			(16, typeof(UUISprite)),
			(17, typeof(UUISprite)),
			(18, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (14, new Action(OnClickConfirm)) };
	}

	protected override void OnStart()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		StarLayout = new GenericLayout<RoleTowerPauseStarItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new RoleTowerPauseStarItem());
		InfoList = new GenericScrollViewNew<RoleTowerInfoTextItem, RoleTowerPropBuffData>(GetScrollViewWithScrollbar(10), () => new RoleTowerInfoTextItem());
		UUIVerticalLayout verticalLayout = GetVerticalLayout(4);
		object obj;
		if (verticalLayout == null)
		{
			obj = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			obj = ((val != null) ? val.GetAttachUIChild(0) : null);
		}
		if (obj != null)
		{
			RoleLayout = new GenericLayout<RoleTowerStarUpRoleAvatarItem, RoleTowerPropAvatarData>((UUILayoutBase)(object)verticalLayout, CreateRoleAvatarItem);
		}
		UUIVerticalLayout? verticalLayout2 = GetVerticalLayout(4);
		object obj2;
		if (verticalLayout2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner = ((UActorComponent)verticalLayout2).GetOwner();
			obj2 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		RoleListAnim = (UUIInturnAnimController?)((obj2 is UUIInturnAnimController) ? obj2 : null);
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(2);
		object obj3;
		if (horizontalLayout == null)
		{
			obj3 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)horizontalLayout).GetOwner();
			obj3 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		StarListAnim = (UUIInturnAnimController?)((obj3 is UUIInturnAnimController) ? obj3 : null);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		object obj4;
		if (scrollViewWithScrollbar == null)
		{
			obj4 = null;
		}
		else
		{
			AUIBaseActor val2 = ((UUIScrollViewComponent)scrollViewWithScrollbar).Content.Get();
			obj4 = ((val2 != null) ? ((AActor)val2).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		}
		InfoListAnim = (UUIInturnAnimController?)((obj4 is UUIInturnAnimController) ? obj4 : null);
	}

	private RoleTowerStarUpRoleAvatarItem CreateRoleAvatarItem()
	{
		RoleTowerStarUpRoleAvatarItem roleTowerStarUpRoleAvatarItem = new RoleTowerStarUpRoleAvatarItem();
		roleTowerStarUpRoleAvatarItem.SetClickCallback(OnSwitchRole);
		return roleTowerStarUpRoleAvatarItem;
	}

	protected override void OnBeforeShow()
	{
		CurSelectRoleId = RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Main);
		RefreshRoleList();
		RefreshRole();
		RefreshStar();
		RefreshEffectList();
		RefreshNextTarget();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIInturnAnimController? roleListAnim = RoleListAnim;
		if (roleListAnim != null)
		{
			roleListAnim.Play("", -1, false);
		}
		UUIInturnAnimController? starListAnim = StarListAnim;
		if (starListAnim != null)
		{
			starListAnim.Play("", -1, false);
		}
	}

	private void RefreshRoleList()
	{
		List<RoleTowerPropAvatarData> list = new List<RoleTowerPropAvatarData>();
		ERoleTowerSlotType[] array = new ERoleTowerSlotType[3]
		{
			ERoleTowerSlotType.Main,
			ERoleTowerSlotType.Assist1,
			ERoleTowerSlotType.Assist2
		};
		foreach (ERoleTowerSlotType slot in array)
		{
			int slotRoleId = RoleTowerModel.Instance.GetSlotRoleId(slot);
			if (slotRoleId > 0)
			{
				list.Add(new RoleTowerPropAvatarData
				{
					RoleId = slotRoleId,
					Slot = slot,
					IsTrial = RoleTowerModel.Instance.GetSlotIsTrial(slot),
					IsSelected = (slotRoleId == CurSelectRoleId)
				});
			}
		}
		RoleLayout?.RefreshByData(list);
	}

	private void OnSwitchRole(int roleId)
	{
		if (roleId > 0 && roleId != CurSelectRoleId)
		{
			CurSelectRoleId = roleId;
			RefreshRoleList();
			RefreshRole();
			RefreshStar();
			RefreshEffectList();
		}
	}

	private void RefreshRole()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		int curSelectRoleId = CurSelectRoleId;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(curSelectRoleId);
		if (roleConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(7);
			RoleInfo value = roleConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
		}
		bool flag = curSelectRoleId == RoleTowerModel.Instance.GetSlotRoleId(ERoleTowerSlotType.Main);
		UUIText? text2 = GetText(9);
		if (text2 != null)
		{
			text2.ShowTextNew(flag ? "RoleTowerToken_MainCharacter" : "RoleTowerToken_ViceCharacter");
		}
		UUISprite sprite = GetSprite(16);
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		RefreshElement(roleConfig);
		RefreshRolePix(curSelectRoleId);
	}

	private void RefreshElement(Nullable role)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(17);
		UUIText text = GetText(18);
		Nullable val;
		if (!role.HasValue)
		{
			val = null;
		}
		else
		{
			ElementInfoConfig instance = ElementInfoConfig.Instance;
			RoleInfo value = role.Value;
			val = instance.GetElementInfo(value.ElementId);
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		ElementInfo value2;
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
			ElementInfoConfig instance2 = ElementInfoConfig.Instance;
			value2 = val2.Value;
			text.SetText(instance2.GetElementInfoLocalName(value2.Name), true);
			value2 = val2.Value;
			((UUIItem)text).SetColor(FColor.FromHex(value2.ElementColor));
		}
		if (sprite != null)
		{
			value2 = val2.Value;
			string spriteIcon = value2.SpriteIcon1;
			if (string.IsNullOrEmpty(spriteIcon))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(spriteIcon, sprite, setSize: false);
			value2 = val2.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value2.ElementColor));
		}
	}

	private void RefreshRolePix(int roleId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(6);
		if (texture != null)
		{
			Nullable roleTrialRoleConfigByRoleId = ActivityRoleTrialConfig.Instance.GetRoleTrialRoleConfigByRoleId(RoleTowerModel.ToSourceRoleId(roleId));
			object obj;
			if (!roleTrialRoleConfigByRoleId.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleTrialRoleConfig valueOrDefault = roleTrialRoleConfigByRoleId.GetValueOrDefault();
				obj = valueOrDefault.RoleStand;
			}
			string text = (string)obj;
			if (string.IsNullOrEmpty(text))
			{
				((UUIItem)texture).SetUIActive(false);
				return;
			}
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(text, texture);
		}
	}

	private void RefreshStar()
	{
		int curTeamStar = RoleTowerModel.Instance.GetCurTeamStar();
		IReadOnlyList<RoleTowerStar> starCfgListByRole = RoleTowerModel.Instance.GetStarCfgListByRole(CurSelectRoleId);
		List<bool> list = new List<bool>();
		for (int i = 0; i < starCfgListByRole.Count; i++)
		{
			list.Add(i < curTeamStar);
		}
		StarLayout?.RefreshByData(list);
	}

	private void RefreshEffectList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int curTeamStar = RoleTowerModel.Instance.GetCurTeamStar();
		List<RoleTowerPropBuffData> list = new List<RoleTowerPropBuffData>();
		foreach (RoleTowerStar item in RoleTowerModel.Instance.GetStarCfgListByRole(CurSelectRoleId))
		{
			RoleTowerStar current = item;
			if (current.StarIndex > 0)
			{
				list.Add(new RoleTowerPropBuffData
				{
					Title = current.Name,
					Desc = current.Desc,
					DescParams = current.DescParam(),
					IsActive = (current.StarIndex <= curTeamStar)
				});
			}
		}
		InfoList?.RefreshByData(list);
		UUIInturnAnimController? infoListAnim = InfoListAnim;
		if (infoListAnim != null)
		{
			infoListAnim.Play("", -1, false);
		}
	}

	private void RefreshNextTarget()
	{
		int nextStarUpFloorIndex = RoleTowerModel.Instance.GetNextStarUpFloorIndex();
		bool flag = nextStarUpFloorIndex > 0;
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			string nextStarUpStageName = RoleTowerModel.Instance.GetNextStarUpStageName();
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "RoleTowerNextStarUpLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(string.IsNullOrEmpty(nextStarUpStageName) ? ((object)nextStarUpFloorIndex.ToString()) : ((object)new TableTextArgNew(nextStarUpStageName))));
		}
	}

	private void OnClickConfirm()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(RoleTowerController.Instance.StepAdvanceTeamUpgrade());
		CloseMe();
	}
}
