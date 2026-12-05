using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubtitleStyleLevelA : ISubtitleStyleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleLevelA Instance;

	public override ESubtitleStyle Type => (ESubtitleStyle)Instance.Type;

	public static ISubtitleStyleLevelA Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubtitleStyleLevelA? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubtitleStyleLevelA
		{
			Instance = instance.Value
		};
	}
}
