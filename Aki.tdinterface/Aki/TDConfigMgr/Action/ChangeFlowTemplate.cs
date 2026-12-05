using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeFlowTemplate : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeFlowTemplate? FbInstance;

	protected ChangeFlowTemplate_SetValue? PocoInterface;

	private IFlowTemplateMode _TemplateModeCache;

	private bool _TemplateModeInited;

	private PosA _TargetPosCache;

	private bool _TargetPosInited;

	public virtual IFlowTemplateMode TemplateMode
	{
		get
		{
			if (_TemplateModeInited)
			{
				return _TemplateModeCache;
			}
			_TemplateModeInited = true;
			if (FbInstance != null)
			{
				_TemplateModeCache = IFlowTemplateMode.Create(FbInstance.TemplateMode);
			}
			else
			{
				_TemplateModeCache = PocoInterface?.TemplateMode;
			}
			return _TemplateModeCache;
		}
		set
		{
			GetOrCreatePoco().TemplateMode = value;
			_TemplateModeInited = false;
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
			if (FbInstance != null)
			{
				_TargetPosCache = PosA.Create(FbInstance.TargetPos);
			}
			else
			{
				_TargetPosCache = PocoInterface?.TargetPos;
			}
			return _TargetPosCache;
		}
		set
		{
			GetOrCreatePoco().TargetPos = value;
			_TargetPosInited = false;
		}
	}

	public virtual List<int>? ActorIdArray
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActorIdArray;
			}
			return PocoInterface?.ActorIdArray;
		}
		set
		{
			GetOrCreatePoco().ActorIdArray = value;
		}
	}

	public virtual List<int>? TalkerIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkerIds;
			}
			return PocoInterface?.TalkerIds;
		}
		set
		{
			GetOrCreatePoco().TalkerIds = value;
		}
	}

	private ChangeFlowTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeFlowTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeFlowTemplate_SetValue());
	}

	public static ChangeFlowTemplate Create(Aki.TDConfigMgr.Action.Fb.ChangeFlowTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeFlowTemplate
		{
			FbInstance = instance
		};
	}

	public static ChangeFlowTemplate CreateFromSetValue(ChangeFlowTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeFlowTemplate
		{
			PocoInterface = value
		};
	}

	public ChangeFlowTemplate_SetValue ToSetValue()
	{
		return new ChangeFlowTemplate_SetValue
		{
			TemplateMode = TemplateMode,
			TargetPos = TargetPos,
			ActorIdArray = ActorIdArray,
			TalkerIds = TalkerIds
		};
	}
}
