using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(ResetPlayerPosWithPresentationConverter))]
public class ResetPlayerPosWithPresentation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResetPlayerPosWithPresentation? FbInstance;

	protected ResetPlayerPosWithPresentation_SetValue? PocoInterface;

	private IResetPresentationFailure _PresentationCache;

	private bool _PresentationInited;

	public virtual IResetPresentationFailure Presentation
	{
		get
		{
			if (_PresentationInited)
			{
				return _PresentationCache;
			}
			_PresentationInited = true;
			if (FbInstance != null)
			{
				_PresentationCache = IResetPresentationFailure.Create(FbInstance.Presentation);
			}
			else
			{
				_PresentationCache = PocoInterface?.Presentation;
			}
			return _PresentationCache;
		}
		set
		{
			GetOrCreatePoco().Presentation = value;
			_PresentationInited = false;
		}
	}

	public virtual IResetPosType ResetPosConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetPosConfig;
			}
			return PocoInterface?.ResetPosConfig;
		}
		set
		{
			GetOrCreatePoco().ResetPosConfig = value;
		}
	}

	public virtual bool? NeedWaitResetPos
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NeedWaitResetPos;
			}
			return PocoInterface?.NeedWaitResetPos;
		}
		set
		{
			GetOrCreatePoco().NeedWaitResetPos = value;
		}
	}

	private ResetPlayerPosWithPresentation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetPlayerPosWithPresentation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetPlayerPosWithPresentation_SetValue());
	}

	public static ResetPlayerPosWithPresentation Create(Aki.TDConfigMgr.Action.Fb.ResetPlayerPosWithPresentation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetPlayerPosWithPresentation
		{
			FbInstance = instance
		};
	}

	public static ResetPlayerPosWithPresentation CreateFromSetValue(ResetPlayerPosWithPresentation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetPlayerPosWithPresentation
		{
			PocoInterface = value
		};
	}

	public ResetPlayerPosWithPresentation_SetValue ToSetValue()
	{
		return new ResetPlayerPosWithPresentation_SetValue
		{
			Presentation = Presentation,
			ResetPosConfig = ResetPosConfig,
			NeedWaitResetPos = NeedWaitResetPos
		};
	}
}
