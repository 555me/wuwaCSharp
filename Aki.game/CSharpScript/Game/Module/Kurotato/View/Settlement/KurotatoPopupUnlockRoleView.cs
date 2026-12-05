using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

public class KurotatoPopupUnlockRoleView(UiViewInfo info) : UiViewBase(info)
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int SpineRole = 1;

		public const int TextRoleName = 2;

		public const int ScrollView = 3;

		public const int ScrollContent = 4;

		public const int BtnArrowLeft = 5;

		public const int BtnArrowRight = 6;
	}

	private GenericScrollViewNew<SkillInfoItem, string>? SkillInfoScrollList;

	private readonly List<int> RoleIdList = new List<int>();

	private int RoleIndex;

	private int RoleId;

	private int RoleRefreshToken;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickClose));
		num++;
		span2[num] = (5, new Action(OnClickArrowLeft));
		num++;
		span2[num] = (6, new Action(OnClickArrowRight));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		IKurotatoPopupUnlockRoleOpenParam kurotatoPopupUnlockRoleOpenParam = (IKurotatoPopupUnlockRoleOpenParam)OpenParam;
		RoleIdList.Clear();
		if (kurotatoPopupUnlockRoleOpenParam.RoleIds != null)
		{
			RoleIdList.AddRange(kurotatoPopupUnlockRoleOpenParam.RoleIds);
		}
		RoleIndex = ((kurotatoPopupUnlockRoleOpenParam.Index >= 0 && kurotatoPopupUnlockRoleOpenParam.Index < RoleIdList.Count) ? kurotatoPopupUnlockRoleOpenParam.Index : 0);
		RoleId = ((RoleIdList.Count > 0) ? RoleIdList[RoleIndex] : 0);
		SkillInfoScrollList = new GenericScrollViewNew<SkillInfoItem, string>(GetScrollViewWithScrollbar(3), () => new SkillInfoItem());
		RefreshArrowBtn();
		RefreshRoleInfo();
		RefreshSkillInfo();
	}

	private void RefreshRoleInfo()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		if (RoleId == 0)
		{
			return;
		}
		int refreshToken = ++RoleRefreshToken;
		KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(RoleId).Value;
		RoleDataBase roleDataByKurotatoRoleId = KurotatoModel.Instance.GetRoleDataByKurotatoRoleId(RoleId);
		RoleSkin value2 = SkinConfig.Instance.GetRoleSkinConfig(roleDataByKurotatoRoleId.GetRoleSkinId()).Value;
		USpineSkeletonAnimationComponent roleSpine = GetSpine(1);
		UActorComponent componentByClass = ((UActorComponent)roleSpine).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
		UUIItem roleItem = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
		float[] param = value2.GetSpineParamArray();
		UniTaskExtensions.ContinueWith(SetSpineAssetByPath(value2.FormationSpineAtlas, value2.FormationSpineSkeletonData, roleSpine), (Action)(() =>
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			if (refreshToken == RoleRefreshToken)
			{
				roleSpine.SetAnimation(0, ESpineAnimation.Idle.ToEnumString(), true);
				roleItem.SetAnchorOffsetX(param[0]);
				roleItem.SetAnchorOffsetY(param[1]);
				roleItem.SetUIItemScale(new FVector(param[2], param[2], param[2]));
			}
		}));
		GetText(2).ShowTextNew(value.Name);
	}

	private void RefreshSkillInfo()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (RoleId != 0)
		{
			KurotatoCharacter value = KurotatoConfig.Instance.GetCharacterById(RoleId).Value;
			List<string> data = new List<string> { KurotatoUtil.GetCardDesc(value.Desc, new List<string>(value.DescParamsIter())) };
			SkillInfoScrollList.RefreshByData(data);
		}
	}

	private void RefreshArrowBtn()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = RoleIdList.Count > 1;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIButtonComponent? button2 = GetButton(6);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private void SwitchRole(int offset)
	{
		if (RoleIdList.Count > 1)
		{
			RoleIndex = (RoleIndex + offset + RoleIdList.Count) % RoleIdList.Count;
			RoleId = RoleIdList[RoleIndex];
			RefreshRoleInfo();
			RefreshSkillInfo();
		}
	}

	private void OnClickClose()
	{
		CloseMe();
	}

	private void OnClickArrowLeft()
	{
		SwitchRole(-1);
	}

	private void OnClickArrowRight()
	{
		SwitchRole(1);
	}
}
