using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IPhotographCondition
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographCondition Instance;

	private Aki.TDConfigMgr.Quest.IPhotographTarget _TargetCache;

	private bool _TargetInited;

	private List<Aki.TDConfigMgr.Quest.IPhotographSubTarget>? _SubTargetsCache;

	private bool _SubTargetsInited;

	public virtual string TidTip => Instance.TidTip;

	public virtual Aki.TDConfigMgr.Quest.IPhotographTarget Target
	{
		get
		{
			if (_TargetInited)
			{
				return _TargetCache;
			}
			_TargetInited = true;
			_TargetCache = QuestReadHelper.ReadIPhotographCondition_Target(Instance);
			return _TargetCache;
		}
	}

	public virtual List<Aki.TDConfigMgr.Quest.IPhotographSubTarget>? SubTargets
	{
		get
		{
			if (_SubTargetsInited)
			{
				return _SubTargetsCache;
			}
			_SubTargetsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			_SubTargetsCache = QuestReadHelper.ReadIPhotographCondition_SubTargets(Instance);
			return _SubTargetsCache;
		}
	}

	public virtual string? EdTidTip => null;

	public static IPhotographCondition Create(Aki.UniverseEditor.Interface.Fbs.Quest.IPhotographCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPhotographCondition
		{
			Instance = instance.Value
		};
	}
}
