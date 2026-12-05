using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeFlowTemplate : ActionParams
{
	private IChangeFlowTemplate Instance;

	private IFlowTemplateMode? _TemplateModeCache;

	private bool _TemplateModeInited;

	private PosA? _TargetPosCache;

	private bool _TargetPosInited;

	private List<int>? _ActorIdArrayCache;

	private bool _ActorIdArrayInited;

	private List<int>? _TalkerIdsCache;

	private bool _TalkerIdsInited;

	public virtual IFlowTemplateMode TemplateMode
	{
		get
		{
			if (_TemplateModeInited)
			{
				return _TemplateModeCache;
			}
			_TemplateModeInited = true;
			_TemplateModeCache = IFlowTemplateMode.Create(Instance.TemplateMode);
			return _TemplateModeCache;
		}
	}

	public virtual PosA? TargetPos
	{
		get
		{
			if (_TargetPosInited)
			{
				return _TargetPosCache;
			}
			_TargetPosInited = true;
			_TargetPosCache = PosA.Create(Instance.TargetPos);
			return _TargetPosCache;
		}
	}

	public virtual List<int>? ActorIdArray
	{
		get
		{
			if (_ActorIdArrayInited)
			{
				return _ActorIdArrayCache;
			}
			_ActorIdArrayInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int actorIdArrayLength = Instance.ActorIdArrayLength;
			_ActorIdArrayCache = new List<int>(actorIdArrayLength);
			for (int i = 0; i < actorIdArrayLength; i++)
			{
				_ActorIdArrayCache.Add(Instance.ActorIdArray(i));
			}
			return _ActorIdArrayCache;
		}
	}

	public virtual List<int>? TalkerIds
	{
		get
		{
			if (_TalkerIdsInited)
			{
				return _TalkerIdsCache;
			}
			_TalkerIdsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int talkerIdsLength = Instance.TalkerIdsLength;
			_TalkerIdsCache = new List<int>(talkerIdsLength);
			for (int i = 0; i < talkerIdsLength; i++)
			{
				_TalkerIdsCache.Add(Instance.TalkerIds(i));
			}
			return _TalkerIdsCache;
		}
	}

	public static ChangeFlowTemplate Create(IChangeFlowTemplate? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeFlowTemplate
		{
			Instance = instance.Value
		};
	}
}
