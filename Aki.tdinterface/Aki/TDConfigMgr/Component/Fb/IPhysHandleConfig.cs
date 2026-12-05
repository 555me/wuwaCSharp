using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPhysHandleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPhysHandleConfig Instance;

	public virtual int PhysHandleLinearDamping => Instance.PhysHandleLinearDamping;

	public virtual int PhysHandleAngularStiffness => Instance.PhysHandleAngularStiffness;

	public virtual int PhysHandleLinearStiffness => Instance.PhysHandleLinearStiffness;

	public virtual int PhysHandleAngularDamping => Instance.PhysHandleAngularDamping;

	public static IPhysHandleConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPhysHandleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhysHandleConfig
		{
			Instance = instance.Value
		};
	}
}
