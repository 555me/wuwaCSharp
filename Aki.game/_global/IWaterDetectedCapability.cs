public interface IWaterDetectedCapability : IGameCapability
{
	void OnWaterDetectedStart();

	void OnWaterDetectedEnd();

	void OnWaterDetectedTick(float deltaTime, Vector impactPoint, Vector impactNormal);
}
