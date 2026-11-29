using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneBulletGroupT
{
	public string EntityState { get; set; }

	public long BulletId { get; set; }

	public IVectorInfoT Range { get; set; }

	public IVectorInfoT Offset { get; set; }

	public ITrafficBulletLogicT CustomBulletLogic { get; set; }

	public ISceneBulletGroupT()
	{
		EntityState = null;
		BulletId = 0L;
		Range = null;
		Offset = null;
		CustomBulletLogic = null;
	}
}
