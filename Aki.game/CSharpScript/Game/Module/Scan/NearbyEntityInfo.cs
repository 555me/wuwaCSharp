namespace CSharpScript.Game.Module.Scan;

internal class NearbyEntityInfo
{
	public Entity? Entity;

	public double Distance;

	public NearbyEntityInfo(Entity entity, double distance)
	{
		Entity = entity;
		Distance = distance;
	}
}
