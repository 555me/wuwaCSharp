using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientModifyTargetTag : ActionParams
{
	private IClientModifyTargetTag Instance;

	private Aki.TDConfigMgr.Action.IClientModifyTarget _TargetCache;

	private bool _TargetInited;

	private List<string> _PerformanceTagCache;

	private bool _PerformanceTagInited;

	public virtual bool IsAddTag => Instance.IsAddTag;

	public virtual Aki.TDConfigMgr.Action.IClientModifyTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = ActionReadHelper.ReadClientModifyTargetTag_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual List<string> PerformanceTag
	{
		get
		{
			if (_PerformanceTagInited)
			{
				return _PerformanceTagCache;
			}
			_PerformanceTagInited = true;
			int performanceTagLength = Instance.PerformanceTagLength;
			_PerformanceTagCache = new List<string>(performanceTagLength);
			for (int i = 0; i < performanceTagLength; i++)
			{
				_PerformanceTagCache.Add(Instance.PerformanceTag(i));
			}
			return _PerformanceTagCache;
		}
	}

	public static ClientModifyTargetTag Create(IClientModifyTargetTag? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientModifyTargetTag
		{
			Instance = instance.Value
		};
	}
}
