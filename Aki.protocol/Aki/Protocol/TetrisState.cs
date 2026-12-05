using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum TetrisState
{
	[OriginalName("TetrisLocked")]
	TetrisLocked,
	[OriginalName("TetrisUnlocked")]
	TetrisUnlocked,
	[OriginalName("TetrisFinished")]
	TetrisFinished
}
