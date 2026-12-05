namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMarkInfo : ITrapDefenseMarkInfo
{
	public int MarkId { get; set; }

	public TrapDefenseDefine.ETrapDefenseMarkType MarkType { get; set; }

	public object? ExtraParam { get; set; }
}
