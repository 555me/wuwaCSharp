using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelTransitionTime : IVisualNovelTransitionConfigBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionTime? FbInstance;

	protected new IVisualNovelTransitionTime_SetValue? PocoInterface;

	private IVisualNovelDate _EndDateCache;

	private bool _EndDateInited;

	public override EVisualNovelTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVisualNovelTransitionType.Location;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IVisualNovelDate? EndDate
	{
		get
		{
			if (_EndDateInited)
			{
				return _EndDateCache;
			}
			_EndDateInited = true;
			if (FbInstance != null)
			{
				_EndDateCache = IVisualNovelDate.Create(FbInstance.EndDate);
			}
			else
			{
				_EndDateCache = PocoInterface?.EndDate;
			}
			return _EndDateCache;
		}
		set
		{
			GetOrCreatePoco().EndDate = value;
			_EndDateInited = false;
		}
	}

	public virtual int EndPeriodId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndPeriodId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EndPeriodId;
		}
		set
		{
			GetOrCreatePoco().EndPeriodId = value;
		}
	}

	public virtual bool? IsFullScreen
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFullScreen;
			}
			return PocoInterface?.IsFullScreen;
		}
		set
		{
			GetOrCreatePoco().IsFullScreen = value;
		}
	}

	private IVisualNovelTransitionTime_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelTransitionTime 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelTransitionTime_SetValue());
	}

	public static IVisualNovelTransitionTime Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelTransitionTime? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelTransitionTime
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelTransitionTime CreateFromSetValue(IVisualNovelTransitionTime_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelTransitionTime
		{
			PocoInterface = value
		};
	}

	public new IVisualNovelTransitionTime_SetValue ToSetValue()
	{
		return new IVisualNovelTransitionTime_SetValue
		{
			Type = Type,
			EndDate = EndDate,
			EndPeriodId = EndPeriodId,
			IsFullScreen = IsFullScreen
		};
	}
}
