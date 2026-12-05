using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleDiyDecorationTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (MotorcycleDiyModel.Instance.RedDotIsPreviewInAnyPart(EOutlookType.Decoration))
		{
			return false;
		}
		return MotorcycleDiyModel.Instance.RedDotHasNewDecorationByAnyPart();
	}
}
