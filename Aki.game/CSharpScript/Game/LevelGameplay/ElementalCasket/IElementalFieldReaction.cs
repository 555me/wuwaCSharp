namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public interface IElementalFieldReaction
{
	void ExecuteEnter(EntityHandle owner, EntityHandle target);

	void ExecuteLeave(EntityHandle owner, EntityHandle target);
}
