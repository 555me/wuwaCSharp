using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.Module.RoleMorph.Handle;

public class RoleMorphPaoTaiHandle : RoleMorphHandleBase
{
	public override void BeginMorph()
	{
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (gamepadData != null)
		{
			gamepadData.ControlCameraByMoveAxis = true;
		}
	}

	public override void EndMorph()
	{
		SkillButtonUiGamepadDataBase gamepadData = SkillButtonUiModel.Instance.GamepadData;
		if (gamepadData != null)
		{
			gamepadData.ControlCameraByMoveAxis = false;
		}
	}
}
