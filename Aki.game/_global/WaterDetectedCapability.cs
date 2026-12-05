public class WaterDetectedCapability : GameCapability, IWaterDetectedCapability, IGameCapability
{
	public virtual void OnWaterDetectedStart()
	{
	}

	public virtual void OnWaterDetectedEnd()
	{
	}

	public virtual void OnWaterDetectedTick(float deltaTime, Vector impactPoint, Vector impactNormal)
	{
	}
}
