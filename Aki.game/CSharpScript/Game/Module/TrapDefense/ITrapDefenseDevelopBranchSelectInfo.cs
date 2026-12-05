namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseDevelopBranchSelectInfo
{
	int Id { get; set; }

	bool IsCurLevel { get; set; }

	bool IsSelected { get; set; }
}
