using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillSecondCdItem : UiPanelBase
{
	private enum EBattleSkillItem
	{
		CoolDownBarSprite
	}

	private const float AMOUNT_START = 0.3f;

	private const float AMOUNT_SCALE = 0.4f;

	private int Index;

	private SkillButtonData? SkillButtonData;

	private UUISprite? CoolDownBarUiSprite;

	private float CurrentCoolDownTime;

	private float TotalCoolDownTime;

	public void SetIndex(int index)
	{
		Index = index;
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		CoolDownBarUiSprite = GetSprite(0);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FRotator val = new FRotator(0f, (float)(Index * 90), 0f);
			rootItem.SetUIRelativeRotation(ref val);
		}
	}

	public void RefreshSkillCoolDown(SkillButtonData? skillButtonData)
	{
		SkillButtonData = skillButtonData;
		if (SkillButtonData == null)
		{
			FinishSkillCoolDown();
		}
		else if ((!IsSkillInItemUseBuffCd() || !TryRefreshItemUseBuffCd()) && (!IsSkillInItemUseSkillCd() || !TryRefreshItemUseSkillCd()) && (SkillButtonData.IsMultiStageSkill() != true || !TryRefreshMultiSkillCoolDown()))
		{
			TryRefreshCommonSkillCoolDown();
		}
	}

	public void Tick(float delta)
	{
		TickSkillCoolDown(delta);
	}

	private void PlayCommonCd(float remainingCoolDown, float totalCoolDown)
	{
		CurrentCoolDownTime = 0f;
		if (remainingCoolDown <= 0f)
		{
			FinishSkillCoolDown();
			return;
		}
		CurrentCoolDownTime = remainingCoolDown;
		TotalCoolDownTime = totalCoolDown;
		if (!IsShowOrShowing)
		{
			Show();
		}
	}

	private void FinishSkillCoolDown()
	{
		if (IsShowOrShowing)
		{
			Hide();
		}
		CurrentCoolDownTime = 0f;
	}

	private void TickSkillCoolDown(float delta)
	{
		if (!(CurrentCoolDownTime <= 0f) && !(TotalCoolDownTime <= 0f) && CoolDownBarUiSprite != null && !SkillCdController.Instance.IsPause() && !(Time.Instance.TimeDilation <= 0f))
		{
			CurrentCoolDownTime -= delta * Time.Instance.TimeDilation * (float)TimeUtil.Instance.Millisecond;
			if (CurrentCoolDownTime < 0f)
			{
				CurrentCoolDownTime = 0f;
				CoolDownBarUiSprite.SetFillAmount(0f);
				FinishSkillCoolDown();
			}
			else
			{
				float num = CurrentCoolDownTime / TotalCoolDownTime;
				num = 0.3f + num * 0.4f;
				CoolDownBarUiSprite.SetFillAmount(num);
			}
		}
	}

	private bool IsSkillInItemUseBuffCd()
	{
		SkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || skillButtonData.GetButtonType() != ESkillButtonType.幻象1)
		{
			return false;
		}
		return SkillButtonData.IsSkillInItemUseBuffCd();
	}

	private bool TryRefreshItemUseBuffCd()
	{
		var (num, num2) = SkillButtonData.GetEquippedItemUsingBuffCd();
		if (num > 0.0)
		{
			PlayCommonCd((float)num, (float)num2);
			return true;
		}
		return false;
	}

	private bool IsSkillInItemUseSkillCd()
	{
		SkillButtonData? skillButtonData = SkillButtonData;
		if (skillButtonData == null || skillButtonData.GetButtonType() != ESkillButtonType.幻象1)
		{
			return false;
		}
		return SkillButtonData.IsSkillInItemUseSkillCd();
	}

	private bool TryRefreshItemUseSkillCd()
	{
		var (num, num2) = SkillButtonData.GetEquippedItemUsingSkillCd();
		if (num > 0.0)
		{
			PlayCommonCd((float)num, (float)num2);
			return true;
		}
		return false;
	}

	private bool TryRefreshMultiSkillCoolDown()
	{
		MultiSkillInfo multiSkillInfo = SkillButtonData.GetMultiSkillInfo();
		if (multiSkillInfo == null || multiSkillInfo.NextSkillId == 0)
		{
			return false;
		}
		double remainingStartTime = multiSkillInfo.RemainingStartTime;
		float startTime = multiSkillInfo.StartTime;
		if (remainingStartTime > 0.0)
		{
			PlayCommonCd((float)remainingStartTime, startTime);
		}
		else
		{
			FinishSkillCoolDown();
		}
		return true;
	}

	private void TryRefreshCommonSkillCoolDown()
	{
		GroupSkillCdInfo groupSkillCdInfo = SkillButtonData.GetGroupSkillCdInfo();
		if (groupSkillCdInfo != null)
		{
			float curRemainingCd = groupSkillCdInfo.CurRemainingCd;
			float curMaxCd = groupSkillCdInfo.CurMaxCd;
			PlayCommonCd(curRemainingCd, curMaxCd);
		}
	}
}
