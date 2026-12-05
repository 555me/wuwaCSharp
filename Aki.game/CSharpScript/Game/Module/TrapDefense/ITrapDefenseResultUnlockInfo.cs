namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseResultUnlockInfo
{
	ETrapDefenseResultUnlockType Type { get; set; }

	int Id { get; set; }

	bool? NeedUnlockBar { get; set; }

	bool? IsFinish { get; set; }

	bool? IsNewUnlock { get; set; }

	bool? ForShare { get; set; }
}
