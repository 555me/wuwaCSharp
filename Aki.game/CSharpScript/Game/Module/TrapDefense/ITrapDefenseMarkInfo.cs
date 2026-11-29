namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseMarkInfo
{
	int MarkId { get; set; }

	TrapDefenseDefine.ETrapDefenseMarkType MarkType { get; set; }

	object? ExtraParam { get; set; }
}
