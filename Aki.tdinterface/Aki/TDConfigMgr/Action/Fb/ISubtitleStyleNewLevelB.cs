using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubtitleStyleNewLevelB : ISubtitleStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleNewLevelB Instance;

	public override ESubtitleStyle Type => (ESubtitleStyle)Instance.Type;

	public static ISubtitleStyleNewLevelB Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleNewLevelB? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubtitleStyleNewLevelB
		{
			Instance = instance.Value
		};
	}
}
