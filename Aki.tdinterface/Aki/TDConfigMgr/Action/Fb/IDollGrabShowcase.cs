using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDollGrabShowcase : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDollGrabShowcase Instance;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual int ShowcaseEntityId => Instance.ShowcaseEntityId;

	public static IDollGrabShowcase Create(Aki.UniverseEditor.Interface.Fbs.Action.IDollGrabShowcase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabShowcase
		{
			Instance = instance.Value
		};
	}
}
