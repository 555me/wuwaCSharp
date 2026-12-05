namespace CSharpScript.Game.NewWorld.SceneItem.BulletCaster;

public interface IBulletCaster
{
	void Start();

	void Stop();

	void SetTimeDilationRespectOwnerEntity();

	void SetTimeDilation(float timeDilation);
}
