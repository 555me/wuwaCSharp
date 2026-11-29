using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPieceIndex
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPieceIndex Instance;

	public virtual int RowIndex => Instance.RowIndex;

	public virtual int ColumnIndex => Instance.ColumnIndex;

	public static IPieceIndex Create(Aki.UniverseEditor.Interface.Fbs.Action.IPieceIndex? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPieceIndex
		{
			Instance = instance.Value
		};
	}
}
