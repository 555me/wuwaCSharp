using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseCount : IProgressBarLeftType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseCount Instance;

	public override EProgressBarLeftType Type => (EProgressBarLeftType)Instance.Type;

	public static IUseCount Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseCount? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseCount
		{
			Instance = instance.Value
		};
	}
}
