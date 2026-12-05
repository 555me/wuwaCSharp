using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITetrisPlayModeNormal : ITetrisPlayModeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeNormal Instance;

	public override ETetrisPlayMode Type => (ETetrisPlayMode)Instance.Type;

	public virtual int Time => Instance.Time;

	public static ITetrisPlayModeNormal Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITetrisPlayModeNormal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITetrisPlayModeNormal
		{
			Instance = instance.Value
		};
	}
}
