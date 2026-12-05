using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

public class MonsterWeaknessComponent : EntityComponent
{
	private PawnInteractController? InteractController;

	private int InteractHandle;

	private string TargetSocketInternal = "";

	public string TargetSocket => TargetSocketInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		InteractController = ((EntityComponent)this).Entity.GetComponent<PawnInteractNewComponent>()?.GetInteractController();
		return true;
	}

	protected override bool OnEnd()
	{
		return true;
	}

	public void ShowWeaknessButton(string targetSocket)
	{
		if (InteractHandle != 0)
		{
			HideWeaknessButton();
		}
		CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "激活破弱按钮", ("socket", (object)targetSocket));
		TargetSocketInternal = targetSocket;
		InteractHandle = InteractController?.AddClientInteractOption((ActionParams)(object)new BreakWeakness(), null, (EDoInteract)0, float.MaxValue, null, ECustomOptionType.BreakWeakness) ?? 0;
	}

	public void UpdateTargetSocket(string targetSocket)
	{
		if (InteractHandle != 0 && TargetSocketInternal != targetSocket)
		{
			TargetSocketInternal = targetSocket;
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "更新破弱按钮Socket", ("socket", (object)targetSocket));
		}
	}

	public void HideWeaknessButton()
	{
		if (InteractHandle != 0)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "移除破弱按钮", default(ReadOnlySpan<(string, object)>));
			InteractController?.RemoveClientInteractOption(InteractHandle);
			InteractHandle = 0;
			TargetSocketInternal = "";
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterWeaknessComponent monsterWeaknessComponent = (MonsterWeaknessComponent)(object)componentTemplate;
		if (monsterWeaknessComponent.InteractController == null)
		{
			InteractController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractController), "InteractController"))
		{
			return false;
		}
		InteractHandle = monsterWeaknessComponent.InteractHandle;
		TargetSocketInternal = monsterWeaknessComponent.TargetSocketInternal;
		return true;
	}
}
