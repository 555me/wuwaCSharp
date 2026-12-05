using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IShowUiSynthetic : IShowUiCrafting
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IShowUiSynthetic Instance;

	private List<int>? _EntityIdsCache;

	private bool _EntityIdsInited;

	private List<int>? _ProductIdsCache;

	private bool _ProductIdsInited;

	public override EShowUiType Type => (EShowUiType)Instance.Type;

	public override List<int>? EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public override List<int>? ProductIds
	{
		get
		{
			if (_ProductIdsInited)
			{
				return _ProductIdsCache;
			}
			_ProductIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int productIdsLength = Instance.ProductIdsLength;
			_ProductIdsCache = new List<int>(productIdsLength);
			for (int i = 0; i < productIdsLength; i++)
			{
				_ProductIdsCache.Add(Instance.ProductIds(i));
			}
			return _ProductIdsCache;
		}
	}

	public static IShowUiSynthetic Create(Aki.UniverseEditor.Interface.Fbs.Quest.IShowUiSynthetic? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowUiSynthetic
		{
			Instance = instance.Value
		};
	}
}
