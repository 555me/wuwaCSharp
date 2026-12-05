using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ISystemPromptType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ISystemPromptType Instance;

	public virtual ESystemPromptType Type => (ESystemPromptType)Instance.Type;

	public static ISystemPromptType Create(Aki.UniverseEditor.Interface.Fbs.Quest.ISystemPromptType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISystemPromptType
		{
			Instance = instance.Value
		};
	}
}
