using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBvbSelectCard : IBvbPlayerOperationType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBvbSelectCard Instance;

	private List<int>? _CardIdListCache;

	private bool _CardIdListInited;

	public override EBvbPlayerOperationType Type => (EBvbPlayerOperationType)Instance.Type;

	public virtual List<int>? CardIdList
	{
		get
		{
			if (_CardIdListInited)
			{
				return _CardIdListCache;
			}
			_CardIdListInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int cardIdListLength = Instance.CardIdListLength;
			_CardIdListCache = new List<int>(cardIdListLength);
			for (int i = 0; i < cardIdListLength; i++)
			{
				_CardIdListCache.Add(Instance.CardIdList(i));
			}
			return _CardIdListCache;
		}
	}

	public static IBvbSelectCard Create(Aki.UniverseEditor.Interface.Fbs.Action.IBvbSelectCard? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBvbSelectCard
		{
			Instance = instance.Value
		};
	}
}
