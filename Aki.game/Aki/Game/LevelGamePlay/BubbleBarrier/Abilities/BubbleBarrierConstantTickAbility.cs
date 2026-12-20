using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierConstantTickAbility : BubbleBarrierAbilityBase
{
	private const string CONSTANT_TICK_REASON = "BubbleBarrier.Abilities";

	private Nullable GroupName;

	private uint Token;

	public override bool NeedTickInternal => true;

	public BubbleBarrierConstantTickAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.BubbleBarrierConstantTickChanged, RefreshRequest);
		RefreshRequest();
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		RefreshRequest();
	}

	private void RefreshRequest()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Entity entity = ((EntityComponent)Component).Entity;
		TsGameBudgetGroupConfig gameBudgetConfig = entity.GameBudgetConfig;
		bool flag = Component.RuntimeRenderContext.ConstantTickRequests.Count > 0 && GameBudgetInterfaceController.IsOpen && gameBudgetConfig != null && entity.GameBudgetManagedToken != 0;
		if (Token != 0)
		{
			if (flag && Token == entity.GameBudgetManagedToken)
			{
				Nullable groupName = GroupName;
				FName groupName2 = gameBudgetConfig.GroupName;
				if (groupName.HasValue && !(groupName.GetValueOrDefault() != groupName2))
				{
					goto IL_008c;
				}
			}
			ReleaseRequest();
		}
		goto IL_008c;
		IL_008c:
		if (flag && Token == 0)
		{
			GroupName = gameBudgetConfig.GroupName;
			Token = entity.GameBudgetManagedToken;
			GameBudgetInterfaceController.Instance.SetConstantTick(GroupName.Value, Token, true, "BubbleBarrier.Abilities", false);
		}
	}

	private void ReleaseRequest()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (GroupName.HasValue && Token != 0)
		{
			GameBudgetInterfaceController.Instance.SetConstantTick(GroupName.Value, Token, false, "BubbleBarrier.Abilities", false);
		}
		GroupName = null;
		Token = 0u;
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.BubbleBarrierConstantTickChanged, RefreshRequest);
		ReleaseRequest();
	}

	public override void OnDestroy(Entity entity)
	{
		ReleaseRequest();
		base.OnDestroy(entity);
	}
}
