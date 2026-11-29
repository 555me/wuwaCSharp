using CSharpScript.Game.Capability;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Module.LevelPlay;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Manager;

public static class ControllerHolder
{
	public static WriteLetterController WriteLetterController => CSharpScript.Game.LevelGamePlay.WriteLetter.WriteLetterController.Instance;

	public static CapabilityController CapabilityController => CSharpScript.Game.Capability.CapabilityController.Instance;

	public static SceneUiController SceneUiController => CSharpScript.Game.Ui.SceneUiController.Instance;

	public static LoopTeleportVolumeController LoopTeleportVolumeController => CSharpScript.Game.Module.LevelPlay.LoopTeleportVolumeController.Instance;

	public static InputDistributeController InputDistributeController => CSharpScript.Game.Ui.InputDistributeController.Instance;
}
