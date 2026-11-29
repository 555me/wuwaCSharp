namespace CSharpScript.Game.LevelGamePlay.UnopenedArea;

public interface IUnopenedAreaHandler
{
	bool ForbidVehicleOnEnter { get; }

	bool OnEnter();

	void OnExit();

	void Tick(float delta);

	void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle);

	void Clear();
}
