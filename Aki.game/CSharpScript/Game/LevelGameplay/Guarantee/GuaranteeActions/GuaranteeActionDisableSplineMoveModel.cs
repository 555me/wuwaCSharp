using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionDisableSplineMoveModel : GuaranteeActionBase, IGuaranteeActionComparer
{
	public bool IsSameAction(ActionParams? left, ActionParams? right)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (!(left is GuaranteeDisableSplineMoveParams guaranteeDisableSplineMoveParams) || !(right is GuaranteeDisableSplineMoveParams guaranteeDisableSplineMoveParams2) || guaranteeDisableSplineMoveParams.TargetType != guaranteeDisableSplineMoveParams2.TargetType || guaranteeDisableSplineMoveParams.SplineEntityId != guaranteeDisableSplineMoveParams2.SplineEntityId)
		{
			return false;
		}
		if ((int)guaranteeDisableSplineMoveParams.TargetType != 2)
		{
			return true;
		}
		return guaranteeDisableSplineMoveParams.TriggeredEntityId == guaranteeDisableSplineMoveParams2.TriggeredEntityId;
	}

	protected override void OnExecute(ActionParams? @params)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (!(@params is GuaranteeDisableSplineMoveParams guaranteeDisableSplineMoveParams))
		{
			return;
		}
		Entity val = null;
		ETargetEntityType targetType = guaranteeDisableSplineMoveParams.TargetType;
		if ((int)targetType != 2)
		{
			if ((int)targetType != 3)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)6, "EnableSplineMoveModel不接受此对象类型", new ReadOnlySpan<(string, object)>(("Type", (object)guaranteeDisableSplineMoveParams.TargetType)));
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "EnableSplineMoveModel.BaseCharacter InValid", new ReadOnlySpan<(string, object)>(("Type", (object)guaranteeDisableSplineMoveParams.TargetType)));
				return;
			}
			val = Global.BaseCharacter.GetEntityNoBlueprint();
		}
		else
		{
			if (!guaranteeDisableSplineMoveParams.TriggeredEntityId.HasValue)
			{
				return;
			}
			val = EntitySystem.Instance.Get(guaranteeDisableSplineMoveParams.TriggeredEntityId.Value);
		}
		BaseSplineMoveComponent baseSplineMoveComponent = ((val != null) ? val.GetComponent<BaseSplineMoveComponent>() : null);
		if (baseSplineMoveComponent != null && ((EntityComponent)baseSplineMoveComponent).Valid)
		{
			baseSplineMoveComponent.EndSplineMove(guaranteeDisableSplineMoveParams.SplineEntityId);
		}
	}
}
