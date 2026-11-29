using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IRenderSpecifiedRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IRenderSpecifiedRangeType Instance;

	public virtual ERenderSpecifiedRangeType Type => (ERenderSpecifiedRangeType)Instance.Type;

	public static IRenderSpecifiedRangeType Create(Aki.UniverseEditor.Interface.Fbs.Component.IRenderSpecifiedRangeType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRenderSpecifiedRangeType
		{
			Instance = instance.Value
		};
	}
}
