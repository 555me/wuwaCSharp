namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBuffConsumerComponentT
{
	public bool Disabled { get; set; }

	public long BuffId { get; set; }

	public long BulletId { get; set; }

	public int ProducerEntityId { get; set; }

	public byte NullMask { get; set; }

	public IBuffConsumerComponentT()
	{
		Disabled = false;
		BuffId = 0L;
		BulletId = 0L;
		ProducerEntityId = 0;
		NullMask = 0;
	}
}
