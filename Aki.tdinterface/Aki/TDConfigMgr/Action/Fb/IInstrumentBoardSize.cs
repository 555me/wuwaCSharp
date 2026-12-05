using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInstrumentBoardSize
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentBoardSize Instance;

	public virtual int X => Instance.X;

	public virtual int Y => Instance.Y;

	public static IInstrumentBoardSize Create(Aki.UniverseEditor.Interface.Fbs.Action.IInstrumentBoardSize? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInstrumentBoardSize
		{
			Instance = instance.Value
		};
	}
}
