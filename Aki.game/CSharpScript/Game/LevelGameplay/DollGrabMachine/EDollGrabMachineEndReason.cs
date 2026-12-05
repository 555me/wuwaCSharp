using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

[EnumExtensions]
public enum EDollGrabMachineEndReason
{
	TimeUp,
	GetAll,
	Exit,
	Exception
}
