namespace CSharpScript.Game.NewWorld.SceneItem.Common.Component;

public interface IKuroLevelPlayPointLight
{
	float Radius { get; set; }

	bool IsLit { get; set; }

	Vector Position { get; set; }

	bool Equals(IKuroLevelPlayPointLight b);
}
