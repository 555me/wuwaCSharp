using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IJigsawPieceMatch
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IJigsawPieceMatch Instance;

	private IPieceIndex? _IndexCache;

	private bool _IndexInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual IPieceIndex Index
	{
		get
		{
			if (_IndexInited)
			{
				return _IndexCache;
			}
			_IndexInited = true;
			_IndexCache = IPieceIndex.Create(Instance.Index);
			return _IndexCache;
		}
	}

	public static IJigsawPieceMatch Create(Aki.UniverseEditor.Interface.Fbs.Component.IJigsawPieceMatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawPieceMatch
		{
			Instance = instance.Value
		};
	}
}
