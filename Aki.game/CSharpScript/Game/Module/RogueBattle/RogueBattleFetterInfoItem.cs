using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleFetterInfoItem : GridProxyAbstract<IRogueBattleRoleBondInfo>
{
	private TimerHandle? AnimationTimer;

	private IRogueBattleRoleBondInfo? Data;

	private float TargetFillAmount;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIItem)),
			(7, typeof(UUITexture)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClicked)) };
	}

	public override void Refresh(IRogueBattleRoleBondInfo data, bool isSelected, int gridIndex)
	{
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(data.Id);
		Data = data;
		if (roleBondDataById == null)
		{
			return;
		}
		bool uIActive = data.AddStar + roleBondDataById.CurStar >= roleBondDataById.TargetStar && roleBondDataById.TargetStar != 0;
		GetItem(8).SetUIActive(uIActive);
		GetItem(10).SetUIActive(uIActive);
		GetText(1).SetText($"{roleBondDataById.Level + 1}", true);
		if (roleBondDataById.TargetStar == 0)
		{
			GetSprite(4).SetFillAmount(1f);
			GetSprite(5).SetFillAmount(1f);
			TargetFillAmount = 1f;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RogueBattleFetterUpItem_ExpMaxLevel");
			UUIText? text = GetText(3);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
		else
		{
			GetSprite(4).SetFillAmount((float)roleBondDataById.CurStar / (float)roleBondDataById.TargetStar);
			GetSprite(5).SetFillAmount((float)roleBondDataById.CurStar / (float)roleBondDataById.TargetStar);
			TargetFillAmount = (float)(roleBondDataById.CurStar + data.AddStar) / (float)roleBondDataById.TargetStar;
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "RogueBattle_FetterInfo_Exp", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				(roleBondDataById.CurStar + data.AddStar).ToString(),
				roleBondDataById.TargetStar.ToString()
			}));
			PlayExpChangeAnim();
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueRes_FightFormation_RoleLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(roleBondDataById.Level));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "RogueBattle_FetterInfo_Exp_AddLevel", new _003C_003Ez__ReadOnlySingleElementList<object>(data.AddStar.ToString()));
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(data.Id);
		if (rogueResBond.HasValue)
		{
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(7));
		}
	}

	protected override void OnBeforeHide()
	{
		RemoveAnim();
	}

	public void PlayExpChangeAnim()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		RemoveAnim();
		float fillAmount = GetSprite(5).GetFillAmount();
		float animSpeed = Math.Abs(TargetFillAmount - fillAmount) / 200f;
		AnimationTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float delta) =>
		{
			float fillAmount2 = GetSprite(5).GetFillAmount();
			if (Math.Abs(fillAmount2 - TargetFillAmount) < 0.01f)
			{
				RemoveAnim();
			}
			else
			{
				float fillAmount3 = fillAmount2 + animSpeed * delta;
				GetSprite(5).SetFillAmount(fillAmount3);
			}
		}), 20f, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveAnim()
	{
		if (AnimationTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(AnimationTimer);
			AnimationTimer = null;
		}
	}

	private void OnClicked()
	{
		MapRogueController.Instance.OpenRogueFetterView(Data?.Id);
	}
}
