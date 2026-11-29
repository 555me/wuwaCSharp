using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMoveJigsawItem : ISetJigsawItemType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMoveJigsawItem Instance;

	private IPieceIndex? _DestinationCache;

	private bool _DestinationInited;

	public override ESetJigsawItemType Type => (ESetJigsawItemType)Instance.Type;

	public virtual int ItemEntityId => Instance.ItemEntityId;

	public virtual int FoundationEntityId => Instance.FoundationEntityId;

	public virtual IPieceIndex Destination
	{
		get
		{
			if (_DestinationInited)
			{
				return _DestinationCache;
			}
			_DestinationInited = true;
			_DestinationCache = IPieceIndex.Create(Instance.Destination);
			return _DestinationCache;
		}
	}

	public static IMoveJigsawItem Create(Aki.UniverseEditor.Interface.Fbs.Action.IMoveJigsawItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMoveJigsawItem
		{
			Instance = instance.Value
		};
	}
}
