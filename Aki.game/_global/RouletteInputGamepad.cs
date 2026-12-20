using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class RouletteInputGamepad : RouletteInputBase
{
	private readonly Vector GamepadVectorPos = Vector.Create();

	private float GamepadDeadLimit = 0.4f;

	private List<string>? BindAxisList;

	public override EInputControllerMainType ControllerType => (EInputControllerMainType)2;

	public RouletteInputGamepad(ERouletteType rouletteType, Vector2D? pos = null, ERouletteViewType? rouletteViewType = null, int? touchId = null, float? limit = null)
		: base(rouletteType, pos, rouletteViewType, touchId, limit)
	{
		GamepadDeadLimit = limit ?? GamepadDeadLimit;
	}

	public override void OnInit()
	{
		GamepadVectorPos.Set(0.0, 0.0, 0.0);
	}

	public override void BindEvent()
	{
		if (RouletteViewType == ERouletteViewType.Assembly)
		{
			BindAxisList = new List<string> { "UiMoveForward", "UiMoveRight" };
		}
		else
		{
			BindAxisList = new List<string> { "UiScroll1", "UiScroll2" };
		}
		InputDistributeController.Instance.BindAxes(BindAxisList, OnInputNavigationAxis);
	}

	protected override void UnBindEvent()
	{
		if (BindAxisList != null)
		{
			InputDistributeController.Instance.UnBindAxes(BindAxisList, OnInputNavigationAxis);
		}
	}

	private void OnInputNavigationAxis(string axisName, float value, InputIdentification inputIdentification)
	{
		switch (axisName)
		{
		case "UiMoveForward":
			GamepadVectorPos.Y = 0f - value;
			break;
		case "UiScroll1":
			GamepadVectorPos.Y = value;
			break;
		case "UiMoveRight":
			GamepadVectorPos.X = value;
			break;
		case "UiScroll2":
			GamepadVectorPos.X = value;
			break;
		}
	}

	protected override void InputTick(float delta)
	{
		if (NeedEmptyChoose || GamepadVectorPos.X != 0.0 || GamepadVectorPos.Y != 0.0)
		{
			if (NeedEmptyChoose && Math.Abs(GamepadVectorPos.X) <= (double)GamepadDeadLimit && Math.Abs(GamepadVectorPos.Y) <= (double)GamepadDeadLimit)
			{
				AreaIndex = 0;
				return;
			}
			float vectorAngle = AngleCalculator.GetVectorAngle(ForwardVector, GamepadVectorPos);
			Angle = (int)MathF.Round(vectorAngle, MidpointRounding.AwayFromZero);
			AreaIndex = AngleCalculator.AngleToAreaIndex(RouletteType, Angle);
		}
	}
}
