using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IProgressBarLeftType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IProgressBarLeftType Instance;

	public virtual EProgressBarLeftType Type => (EProgressBarLeftType)Instance.Type;

	public static IProgressBarLeftType Create(Aki.UniverseEditor.Interface.Fbs.Quest.IProgressBarLeftType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IProgressBarLeftType
		{
			Instance = instance.Value
		};
	}
}
