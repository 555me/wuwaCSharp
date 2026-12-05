namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class SceneItemElementalFieldSphereSnapshot : SceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>, ISceneItemElementalFieldSphereSnapshot, ISceneItemElementalFieldSnapshot<ESceneItemElementalFieldShapeType>
{
	public required double SphereRadius { get; set; }
}
