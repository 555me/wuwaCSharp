namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultUnlockInfo : ITrapDefenseResultUnlockInfo
{
	public ETrapDefenseResultUnlockType Type { get; set; }

	public int Id { get; set; }

	public bool? NeedUnlockBar { get; set; }

	public bool? IsFinish { get; set; }

	public bool? IsNewUnlock { get; set; }

	public bool? ForShare { get; set; }
}
