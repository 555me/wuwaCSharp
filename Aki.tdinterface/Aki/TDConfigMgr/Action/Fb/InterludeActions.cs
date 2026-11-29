using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class InterludeActions : ActionParams
{
	private IInterludeActions Instance;

	private List<ActionInfo>? _InterludeActionListCache;

	private bool _InterludeActionListInited;

	private List<int>? _DestroyEntityIdsCache;

	private bool _DestroyEntityIdsInited;

	public virtual List<ActionInfo>? InterludeActionList
	{
		get
		{
			if (_InterludeActionListInited)
			{
				return _InterludeActionListCache;
			}
			_InterludeActionListInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int interludeActionListLength = Instance.InterludeActionListLength;
			_InterludeActionListCache = new List<ActionInfo>(interludeActionListLength);
			for (int i = 0; i < interludeActionListLength; i++)
			{
				_InterludeActionListCache.Add(ActionInfo.Create(Instance.InterludeActionList(i)));
			}
			return _InterludeActionListCache;
		}
	}

	public virtual List<int>? DestroyEntityIds
	{
		get
		{
			if (_DestroyEntityIdsInited)
			{
				return _DestroyEntityIdsCache;
			}
			_DestroyEntityIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int destroyEntityIdsLength = Instance.DestroyEntityIdsLength;
			_DestroyEntityIdsCache = new List<int>(destroyEntityIdsLength);
			for (int i = 0; i < destroyEntityIdsLength; i++)
			{
				_DestroyEntityIdsCache.Add(Instance.DestroyEntityIds(i));
			}
			return _DestroyEntityIdsCache;
		}
	}

	public virtual bool IsFadeIn => Instance.IsFadeIn;

	public virtual bool IsFadeOut => Instance.IsFadeOut;

	public static InterludeActions Create(IInterludeActions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new InterludeActions
		{
			Instance = instance.Value
		};
	}
}
