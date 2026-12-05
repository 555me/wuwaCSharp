using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBaseRoleNpcPerform : ISpecialNpcPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBaseRoleNpcPerform Instance;

	public override ESpecialNpcType Type => (ESpecialNpcType)Instance.Type;

	public static IBaseRoleNpcPerform Create(Aki.UniverseEditor.Interface.Fbs.Component.IBaseRoleNpcPerform? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBaseRoleNpcPerform
		{
			Instance = instance.Value
		};
	}
}
