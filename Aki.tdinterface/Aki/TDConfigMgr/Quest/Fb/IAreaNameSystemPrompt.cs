using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IAreaNameSystemPrompt : ISystemPromptType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IAreaNameSystemPrompt Instance;

	public override ESystemPromptType Type => (ESystemPromptType)Instance.Type;

	public static IAreaNameSystemPrompt Create(Aki.UniverseEditor.Interface.Fbs.Quest.IAreaNameSystemPrompt? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAreaNameSystemPrompt
		{
			Instance = instance.Value
		};
	}
}
