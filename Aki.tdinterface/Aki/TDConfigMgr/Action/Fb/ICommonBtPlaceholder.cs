using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonBtPlaceholder
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtPlaceholder Instance;

	private Aki.TDConfigMgr.Action.ICommonBtOverrideTaskInfoBase _ValueCache;

	private bool _ValueInited;

	private List<int> _RefTaskIdsCache;

	private bool _RefTaskIdsInited;

	public virtual int Id => Instance.Id;

	public virtual string Name => Instance.Name;

	public virtual Aki.TDConfigMgr.Action.ICommonBtOverrideTaskInfoBase Value
	{
		get
		{
			if (_ValueInited)
			{
				return _ValueCache;
			}
			_ValueInited = true;
			_ValueCache = ActionReadHelper.ReadICommonBtPlaceholder_Value(Instance);
			return _ValueCache;
		}
	}

	public virtual List<int> RefTaskIds
	{
		get
		{
			if (_RefTaskIdsInited)
			{
				return _RefTaskIdsCache;
			}
			_RefTaskIdsInited = true;
			int refTaskIdsLength = Instance.RefTaskIdsLength;
			_RefTaskIdsCache = new List<int>(refTaskIdsLength);
			for (int i = 0; i < refTaskIdsLength; i++)
			{
				_RefTaskIdsCache.Add(Instance.RefTaskIds(i));
			}
			return _RefTaskIdsCache;
		}
	}

	public static ICommonBtPlaceholder Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonBtPlaceholder? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonBtPlaceholder
		{
			Instance = instance.Value
		};
	}
}
