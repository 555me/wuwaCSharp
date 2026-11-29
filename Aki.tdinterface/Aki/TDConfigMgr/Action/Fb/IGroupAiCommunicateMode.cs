using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGroupAiCommunicateMode
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGroupAiCommunicateMode Instance;

	public virtual EGroupAiCommunicateType Type => (EGroupAiCommunicateType)Instance.Type;

	public static IGroupAiCommunicateMode Create(Aki.UniverseEditor.Interface.Fbs.Action.IGroupAiCommunicateMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGroupAiCommunicateMode
		{
			Instance = instance.Value
		};
	}
}
