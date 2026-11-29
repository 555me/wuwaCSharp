using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierConstantTickAbility : BubbleBarrierAbilityBase
{
	private const string CONSTANT_TICK_REASON = "BubbleBarrier.Abilities";

	private Nullable _groupName;

	private uint _token;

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
		if (_token != 0)
		{
			if (flag && _token == entity.GameBudgetManagedToken)
			{
				Nullable groupName = _groupName;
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
		if (flag && _token == 0)
		{
			_groupName = gameBudgetConfig.GroupName;
			_token = entity.GameBudgetManagedToken;
			GameBudgetInterfaceController.Instance.SetConstantTick(_groupName.Value, _token, true, "BubbleBarrier.Abilities", false);
		}
	}

	private void ReleaseRequest()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (_groupName.HasValue && _token != 0)
		{
			GameBudgetInterfaceController.Instance.SetConstantTick(_groupName.Value, _token, false, "BubbleBarrier.Abilities", false);
		}
		_groupName = null;
		_token = 0u;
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
