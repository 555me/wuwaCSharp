using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISpecialNpcPerformType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISpecialNpcPerformType Instance;

	public virtual ESpecialNpcType Type => (ESpecialNpcType)Instance.Type;

	public static ISpecialNpcPerformType Create(Aki.UniverseEditor.Interface.Fbs.Component.ISpecialNpcPerformType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpecialNpcPerformType
		{
			Instance = instance.Value
		};
	}
}
