using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDaemonHack : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDaemonHack Instance;

	private List<int> _IdsCache;

	private bool _IdsInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual List<int> Ids
	{
		get
		{
			if (_IdsInited)
			{
				return _IdsCache;
			}
			_IdsInited = true;
			int idsLength = Instance.IdsLength;
			_IdsCache = new List<int>(idsLength);
			for (int i = 0; i < idsLength; i++)
			{
				_IdsCache.Add(Instance.Ids(i));
			}
			return _IdsCache;
		}
	}

	public virtual bool? FinishOnClose
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FinishOnClose;
		}
	}

	public static IDaemonHack Create(Aki.UniverseEditor.Interface.Fbs.Action.IDaemonHack? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDaemonHack
		{
			Instance = instance.Value
		};
	}
}
