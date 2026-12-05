namespace CSharpScript.Game.Module.Menu;

public class GameQualityLoadInfo : IGameQualityLoadInfo
{
	public string Desc { get; set; } = "";

	public int Percentage { get; set; }

	public string BarColor { get; set; } = "";
}
