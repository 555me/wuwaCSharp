using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFireBulletAddBuffT
{
	public EBuffProducerMode Type { get; set; }

	public long BulletId { get; set; }

	public IVectorInfoT BulletOffset { get; set; }

	public IFireBulletAddBuffT()
	{
		Type = EBuffProducerMode.Immediate;
		BulletId = 0L;
		BulletOffset = null;
	}
}
