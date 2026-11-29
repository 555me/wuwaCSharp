using Cysharp.Threading.Tasks;

public interface IBatchBulletPositionShape
{
	Transform? ToTransform(int index);

	Vector? ToTargetLocation(Transform? transform);

	void OnBreak();

	void OnEnd();

	UniTask Load();

	float GetDelay();

	bool IsDestroyOnEnd();

	bool IsSummonChildBullet();
}
