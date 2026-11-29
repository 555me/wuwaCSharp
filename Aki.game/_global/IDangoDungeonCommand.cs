using Cysharp.Threading.Tasks;

public interface IDangoDungeonCommand
{
	int CommandIndex { get; set; }

	ERacingBetsCommandType CommandType { get; }

	int ActionIndex { get; set; }

	bool IsAborted { get; set; }

	UniTask Execute();

	string LogInfo();
}
