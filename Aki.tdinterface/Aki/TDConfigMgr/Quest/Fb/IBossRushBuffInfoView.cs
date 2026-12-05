using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IBossRushBuffInfoView : IInformationViewType
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IBossRushBuffInfoView Instance;

	public override EInformationViewType Type => (EInformationViewType)Instance.Type;

	public static IBossRushBuffInfoView Create(Aki.UniverseEditor.Interface.Fbs.Quest.IBossRushBuffInfoView? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBossRushBuffInfoView
		{
			Instance = instance.Value
		};
	}
}
