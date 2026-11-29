using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IChangeEntityStateBatchDirectly : ChangeEntityState
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateBatchDirectly Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	public override EChangeEntityState Type => (EChangeEntityState)Instance.Type;

	public override int EntityId => Instance.EntityId;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual string State => Instance.State;

	public virtual bool? DelayChange
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayChange;
		}
	}

	public static IChangeEntityStateBatchDirectly Create(Aki.UniverseEditor.Interface.Fbs.Action.IChangeEntityStateBatchDirectly? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IChangeEntityStateBatchDirectly
		{
			Instance = instance.Value
		};
	}
}
