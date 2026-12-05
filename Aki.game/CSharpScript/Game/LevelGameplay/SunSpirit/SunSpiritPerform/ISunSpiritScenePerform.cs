namespace CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritPerform;

public interface ISunSpiritScenePerform
{
	bool GetTransformData(Vector? outLocation = null, object? outRotation = null, Vector? outScale = null);

	bool GetTransform(Transform outTransform);

	bool SetTransformData(Vector? inLocation = null, object? inRotation = null, Vector? inScale = null);

	bool SetTransform(Transform inTransform);
}
