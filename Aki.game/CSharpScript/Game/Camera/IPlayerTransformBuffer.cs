namespace CSharpScript.Game.Camera;

public interface IPlayerTransformBuffer
{
	void Init(FightCameraLogicComponent camera);

	bool IsValid();

	bool IsNeedBufferPlayerLocation();

	void BufferPlayerLocation(float second, Vector outPlayerLocation);

	void StopBufferPlayerLocation();
}
