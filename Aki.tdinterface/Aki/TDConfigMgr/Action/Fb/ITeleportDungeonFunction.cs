using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportDungeonFunction : EnableFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportDungeonFunction Instance;

	private List<int>? _DungeonListCache;

	private bool _DungeonListInited;

	public override EEnableFunctionType Type => (EEnableFunctionType)Instance.Type;

	public virtual bool Enable => Instance.Enable;

	public virtual List<int>? DungeonList
	{
		get
		{
			if (_DungeonListInited)
			{
				return _DungeonListCache;
			}
			_DungeonListInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int dungeonListLength = Instance.DungeonListLength;
			_DungeonListCache = new List<int>(dungeonListLength);
			for (int i = 0; i < dungeonListLength; i++)
			{
				_DungeonListCache.Add(Instance.DungeonList(i));
			}
			return _DungeonListCache;
		}
	}

	public static ITeleportDungeonFunction Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportDungeonFunction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportDungeonFunction
		{
			Instance = instance.Value
		};
	}
}
