namespace CSharpScript.Game.Module.Menu;

public interface IGameQualityLoadInfo
{
	string Desc { get; set; }

	int Percentage { get; set; }

	string BarColor { get; set; }
}
