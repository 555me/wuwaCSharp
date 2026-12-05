using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ILinkSystemConfig : IEnableSystemConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ILinkSystemConfig Instance;

	public override EEnableSystemType Type => (EEnableSystemType)Instance.Type;

	public virtual int LinkDataId => Instance.LinkDataId;

	public static ILinkSystemConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.ILinkSystemConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILinkSystemConfig
		{
			Instance = instance.Value
		};
	}
}
