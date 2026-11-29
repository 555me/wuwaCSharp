using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IICenterTextTypeWriter : ICenterTextShowType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextTypeWriter Instance;

	public override ECenterTextShowAnim Type => (ECenterTextShowAnim)Instance.Type;

	public virtual int TextCountPerSecond => Instance.TextCountPerSecond;

	public static IICenterTextTypeWriter Create(Aki.UniverseEditor.Interface.Fbs.Action.IICenterTextTypeWriter? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IICenterTextTypeWriter
		{
			Instance = instance.Value
		};
	}
}
