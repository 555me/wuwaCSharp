using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CloseFlowTemplate : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CloseFlowTemplate? FbInstance;

	protected CloseFlowTemplate_SetValue? PocoInterface;

	private IEndState _EndStateCache;

	private bool _EndStateInited;

	public virtual bool IsResetPosition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsResetPosition;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsResetPosition;
		}
		set
		{
			GetOrCreatePoco().IsResetPosition = value;
		}
	}

	public virtual IEndState? EndState
	{
		get
		{
			if (_EndStateInited)
			{
				return _EndStateCache;
			}
			_EndStateInited = true;
			if (FbInstance != null)
			{
				_EndStateCache = IEndState.Create(FbInstance.EndState);
			}
			else
			{
				_EndStateCache = PocoInterface?.EndState;
			}
			return _EndStateCache;
		}
		set
		{
			GetOrCreatePoco().EndState = value;
			_EndStateInited = false;
		}
	}

	public virtual bool? ExitFilmAspectRatio
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitFilmAspectRatio;
			}
			return PocoInterface?.ExitFilmAspectRatio;
		}
		set
		{
			GetOrCreatePoco().ExitFilmAspectRatio = value;
		}
	}

	private CloseFlowTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CloseFlowTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CloseFlowTemplate_SetValue());
	}

	public static CloseFlowTemplate Create(Aki.TDConfigMgr.Action.Fb.CloseFlowTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CloseFlowTemplate
		{
			FbInstance = instance
		};
	}

	public static CloseFlowTemplate CreateFromSetValue(CloseFlowTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CloseFlowTemplate
		{
			PocoInterface = value
		};
	}

	public CloseFlowTemplate_SetValue ToSetValue()
	{
		return new CloseFlowTemplate_SetValue
		{
			IsResetPosition = IsResetPosition,
			EndState = EndState,
			ExitFilmAspectRatio = ExitFilmAspectRatio
		};
	}
}
