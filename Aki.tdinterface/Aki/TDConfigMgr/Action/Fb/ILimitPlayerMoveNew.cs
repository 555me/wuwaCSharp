using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILimitPlayerMoveNew : ILimitPlayerOption
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMoveNew Instance;

	public override ELimitPlayOperation Type => (ELimitPlayOperation)Instance.Type;

	public virtual bool Forward => Instance.Forward;

	public virtual bool Back => Instance.Back;

	public virtual bool Left => Instance.Left;

	public virtual bool Right => Instance.Right;

	public static ILimitPlayerMoveNew Create(Aki.UniverseEditor.Interface.Fbs.Action.ILimitPlayerMoveNew? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILimitPlayerMoveNew
		{
			Instance = instance.Value
		};
	}
}
