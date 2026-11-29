using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillExtraEffectItem : UiPanelBase
{
	protected bool TargetVisible;

	protected float ExtraEffectDuration;

	protected ESkillButtonExtraEffect EffectType;

	public void SetEffectType(ESkillButtonExtraEffect effectType)
	{
		EffectType = effectType;
	}

	public ESkillButtonExtraEffect GetEffectType()
	{
		return EffectType;
	}

	public virtual void Init(UUIItem rootUiItem)
	{
	}

	public void SetComponentActive(bool visibility)
	{
		TargetVisible = visibility;
		if (!InAsyncLoading())
		{
			SetActive(visibility);
		}
	}

	public void Refresh(float extraEffectDuration)
	{
		ExtraEffectDuration = extraEffectDuration;
		if (!InAsyncLoading())
		{
			OnRefresh();
		}
	}

	protected virtual void OnRefresh()
	{
	}

	protected override void OnStart()
	{
		if (TargetVisible)
		{
			Show();
		}
	}

	protected override void OnBeforeShow()
	{
		OnRefresh();
	}

	public virtual void Stop()
	{
	}
}
