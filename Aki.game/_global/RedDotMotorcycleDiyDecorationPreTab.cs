using System;
using CSharpScript.Game.Common.Event;

public class RedDotMotorcycleDiyDecorationPreTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return MotorcycleDiyModel.Instance.RedDotIsPreviewInAnyPart(EOutlookType.Decoration);
	}
}
