using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseRoutePointView : UiPanelBase
{
	private static class EChildComponent
	{
		public const int Icon = 0;
	}

	public double StartTimestamp;

	public int Index;

	protected override void OnBeforeShow()
	{
		UUISprite? sprite = GetSprite(0);
		int trapDefenseRoutePointNum = TrapDefenseConfig.Instance.GetTrapDefenseRoutePointNum();
		((UUIItem)sprite).SetAlpha((float)(trapDefenseRoutePointNum - Index) / (float)trapDefenseRoutePointNum);
		RootItem.SetAlpha(0f);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUISprite)) };
	}

	public void UpdatePosition(FVector worldPosition, float scale, Vector2D centerOffset)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (IsShow)
		{
			RootItem.SetAlpha(1f);
			Vector val = Vector.Create((double)worldPosition.X, (double)worldPosition.Y, (double)worldPosition.Z);
			val.Multiply(TrapDefenseDefine.worldToTrapDefenseUiUnit, val);
			Vector2D val2 = Vector2D.Create(val.X, val.Y);
			val2.Multiply((double)scale, val2).Subtraction(centerOffset, val2);
			GetRootItem().SetAnchorOffset(val2.ToUeVector2D(false));
		}
	}
}
