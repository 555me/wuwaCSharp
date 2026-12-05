using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IJigsawPiece : IPieceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IJigsawPiece Instance;

	private IPieceIndex? _IndexCache;

	private bool _IndexInited;

	public override IPieceIndex Index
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

	public override bool Active => Instance.Active;

	public virtual bool IsCorrect => Instance.IsCorrect;

	public virtual EJigsawPieceState InitState => (EJigsawPieceState)Instance.InitState;

	public static IJigsawPiece Create(Aki.UniverseEditor.Interface.Fbs.Action.IJigsawPiece? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawPiece
		{
			Instance = instance.Value
		};
	}
}
