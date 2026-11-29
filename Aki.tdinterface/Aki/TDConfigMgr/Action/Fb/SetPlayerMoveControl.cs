using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetPlayerMoveControl : ActionParams
{
	private ISetPlayerMoveControl Instance;

	public virtual int Left => Instance.Left;

	public virtual int Right => Instance.Right;

	public virtual int Forward => Instance.Forward;

	public virtual int Back => Instance.Back;

	public static SetPlayerMoveControl Create(ISetPlayerMoveControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetPlayerMoveControl
		{
			Instance = instance.Value
		};
	}
}
