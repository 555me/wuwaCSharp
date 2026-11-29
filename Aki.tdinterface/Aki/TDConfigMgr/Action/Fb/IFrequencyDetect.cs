using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFrequencyDetect : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyDetect Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int Id => Instance.Id;

	public static IFrequencyDetect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFrequencyDetect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFrequencyDetect
		{
			Instance = instance.Value
		};
	}
}
