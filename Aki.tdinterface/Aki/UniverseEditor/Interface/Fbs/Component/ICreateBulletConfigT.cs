namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICreateBulletConfigT
{
	public long BulletId { get; set; }

	public float Delay { get; set; }

	public ICreateBulletConfigT()
	{
		BulletId = 0L;
		Delay = 0f;
	}
}
