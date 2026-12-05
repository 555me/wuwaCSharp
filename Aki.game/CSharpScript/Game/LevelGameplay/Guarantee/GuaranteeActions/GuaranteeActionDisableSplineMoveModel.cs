using System;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeActions;

public class GuaranteeActionDisableSplineMoveModel : GuaranteeActionBase, IGuaranteeActionComparer
{
	public bool IsSameAction(ActionParams? left, ActionParams? right)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		EnableSplineMoveModel val = (EnableSplineMoveModel)(object)((left is EnableSplineMoveModel) ? left : null);
		if (val != null)
		{
			EnableSplineMoveModel val2 = (EnableSplineMoveModel)(object)((right is EnableSplineMoveModel) ? right : null);
			if (val2 != null && val.Config.Target.Type == val2.Config.Target.Type)
			{
				if ((int)val.Config.Target.Type != 3)
				{
					return true;
				}
				return val.Config.SplineEntityId == val2.Config.SplineEntityId;
			}
		}
		return false;
	}

	protected override void OnExecute(ActionParams? @params)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		EnableSplineMoveModel val = (EnableSplineMoveModel)(object)((@params is EnableSplineMoveModel) ? @params : null);
		if (val == null)
		{
			return;
		}
		ISplineMoveConfig config = val.Config;
		Entity val2 = null;
		ETargetEntityType type = config.Target.Type;
		if ((int)type != 2)
		{
			if ((int)type != 3)
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)6, "EnableSplineMoveModel不接受此对象类型", new ReadOnlySpan<(string, object)>(("Type", (object)config.Target.Type)));
				return;
			}
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				Log.Instance.Error((ELogModule)119, (ELogAuthor)19, "EnableSplineMoveModel.BaseCharacter InValid", new ReadOnlySpan<(string, object)>(("Type", (object)config.Target.Type)));
				return;
			}
			val2 = Global.BaseCharacter.GetEntityNoBlueprint();
		}
		BaseSplineMoveComponent baseSplineMoveComponent = ((val2 != null) ? val2.GetComponent<BaseSplineMoveComponent>() : null);
		if (baseSplineMoveComponent != null && ((EntityComponent)baseSplineMoveComponent).Valid)
		{
			baseSplineMoveComponent.EndSplineMove(config.SplineEntityId);
		}
	}
}
