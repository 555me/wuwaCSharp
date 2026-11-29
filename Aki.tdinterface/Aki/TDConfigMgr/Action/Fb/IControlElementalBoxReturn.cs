using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlElementalBoxReturn : IControlElementalBoxTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxReturn Instance;

	public override EControlElementalBoxType Type => (EControlElementalBoxType)Instance.Type;

	public virtual string? ReturnBeforeMoveSeq => Instance.ReturnBeforeMoveSeq;

	public static IControlElementalBoxReturn Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlElementalBoxReturn? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlElementalBoxReturn
		{
			Instance = instance.Value
		};
	}
}
