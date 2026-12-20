namespace CSharpScript.Game.Module.BattleUi.Views;

public interface ITrackMarkViewResolver
{
	TrackedMark? TryCreate(ITrackData trackData);
}
