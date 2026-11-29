using System;
using CSharpScript.Game;

public class RouletteInputKeyboard : RouletteInputBase
{
	private readonly Vector SubtractVectorPos = Vector.Create();

	private readonly Vector BeginVectorPos = Vector.Create();

	private readonly Vector TempVectorPos = Vector.Create();

	private readonly Vector CheckVectorPos = Vector.Create();

	public override EInputControllerMainType ControllerType => (EInputControllerMainType)1;

	public RouletteInputKeyboard(ERouletteType rouletteType, Vector2D? pos = null, ERouletteViewType? rouletteViewType = null, int? touchId = null, float? limit = null)
		: base(rouletteType, pos, rouletteViewType)
	{
	}

	public override void OnInit()
	{
		if (BeginPos == null)
		{
			TsCharacterController characterController = Global.CharacterController;
			if (characterController == null)
			{
				return;
			}
			BeginPos = characterController.GetCursorPosition() ?? Vector2D.Create();
		}
		BeginVectorPos.Set(BeginPos.X, BeginPos.Y, 0.0);
		TempVectorPos.Set(BeginPos.X, BeginPos.Y, 0.0);
		SubtractVectorPos.Set(0.0, 0.0, 0.0);
	}

	protected override void InputTick(float delta)
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		Vector2D cursorPosition = characterController.GetCursorPosition();
		if (cursorPosition == null)
		{
			return;
		}
		CheckVectorPos.Set(cursorPosition.X, cursorPosition.Y, 0.0);
		if (!CheckVectorPos.Equals(TempVectorPos, 1.0))
		{
			CheckVectorPos.Subtraction(BeginVectorPos, SubtractVectorPos);
			if (NeedEmptyChoose && SubtractVectorPos.Size() <= 100.0)
			{
				AreaIndex = 0;
				return;
			}
			TempVectorPos.Set(CheckVectorPos.X, CheckVectorPos.Y, 0.0);
			float vectorAngle = AngleCalculator.GetVectorAngle(ForwardVector, SubtractVectorPos);
			Angle = (int)MathF.Round(vectorAngle, MidpointRounding.AwayFromZero);
			AreaIndex = AngleCalculator.AngleToAreaIndex(RouletteType, Angle);
		}
	}
}
