using System;
using CSharpScript.Game;

public class RouletteInputTouch : RouletteInputBase
{
	private readonly Vector SubtractVectorPos = Vector.Create();

	private readonly Vector BeginVectorPos = Vector.Create();

	private readonly Vector TempVectorPos = Vector.Create();

	private readonly Vector CheckVectorPos = Vector.Create();

	private readonly int TouchId = -1;

	private bool IsInTouch;

	public override EInputControllerMainType ControllerType => (EInputControllerMainType)3;

	public RouletteInputTouch(ERouletteType rouletteType, Vector2D? pos = null, ERouletteViewType? rouletteViewType = null, int? touchId = null, float? limit = null)
		: base(rouletteType, pos, rouletteViewType, touchId)
	{
		TouchId = touchId ?? (-1);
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
			if (TouchId < 0)
			{
				Log.Instance.Error((ELogModule)61, (ELogAuthor)38, "当前轮盘输入方式为触屏,未检测到对应触屏Id或初始位置", default(ReadOnlySpan<(string, object)>));
				return;
			}
			BeginPos = characterController.GetTouchPosition(TouchId) ?? Vector2D.Create();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TouchId", TouchId);
			buffer[1] = ("Pos", BeginPos);
			instance.Info((ELogModule)61, (ELogAuthor)38, "[轮盘界面]触屏开启信息", (ReadOnlySpan<(string, object)>)buffer);
		}
		BeginVectorPos.Set(BeginPos.X, BeginPos.Y, 0.0);
		TempVectorPos.Set(BeginPos.X, BeginPos.Y, 0.0);
		SubtractVectorPos.Set(0.0, 0.0, 0.0);
	}

	protected override void OnDestroy()
	{
		IsInTouch = false;
	}

	protected override void InputTick(float delta)
	{
		if (RouletteViewType == ERouletteViewType.Assembly)
		{
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return;
		}
		if (TouchId < 0)
		{
			EndInput();
			return;
		}
		IsInTouch = characterController.IsInTouch(TouchId);
		if (!IsInTouch)
		{
			EndInput();
			return;
		}
		Vector2D touchPosition = characterController.GetTouchPosition(TouchId);
		if (touchPosition != null)
		{
			CheckVectorPos.Set(touchPosition.X, touchPosition.Y, 0.0);
			if (!CheckVectorPos.Equals(TempVectorPos, 9.999999747378752E-05))
			{
				TempVectorPos.Set(CheckVectorPos.X, CheckVectorPos.Y, 0.0);
				CheckVectorPos.Subtraction(BeginVectorPos, SubtractVectorPos);
				float vectorAngle = AngleCalculator.GetVectorAngle(ForwardVector, SubtractVectorPos);
				Angle = (int)MathF.Round(vectorAngle, MidpointRounding.AwayFromZero);
				AreaIndex = AngleCalculator.AngleToAreaIndex(RouletteType, Angle);
			}
		}
	}
}
