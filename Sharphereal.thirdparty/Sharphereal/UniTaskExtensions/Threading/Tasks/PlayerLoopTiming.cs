namespace Sharphereal.UniTaskExtensions.Threading.Tasks;

public enum PlayerLoopTiming
{
	PrePhysics,
	StartPhysics,
	DuringPhysics,
	EndPhysics,
	PostPhysics,
	PostUpdateWork,
	LastDemotable,
	MAX
}
