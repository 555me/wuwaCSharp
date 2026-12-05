using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IProgressBar
{
	protected Aki.TDConfigMgr.Quest.Fb.IProgressBar? FbInstance;

	protected IProgressBar_SetValue? PocoInterface;

	private IProgressCalculate _ProgressCalculateCache;

	private bool _ProgressCalculateInited;

	public virtual EProgressBarStyle ProgressStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressStyle;
			}
			if (PocoInterface == null)
			{
				return EProgressBarStyle.Default;
			}
			return PocoInterface.ProgressStyle;
		}
		set
		{
			GetOrCreatePoco().ProgressStyle = value;
		}
	}

	public virtual IProgressCalculate ProgressCalculate
	{
		get
		{
			if (_ProgressCalculateInited)
			{
				return _ProgressCalculateCache;
			}
			_ProgressCalculateInited = true;
			if (FbInstance != null)
			{
				_ProgressCalculateCache = IProgressCalculate.Create(FbInstance.ProgressCalculate);
			}
			else
			{
				_ProgressCalculateCache = PocoInterface?.ProgressCalculate;
			}
			return _ProgressCalculateCache;
		}
		set
		{
			GetOrCreatePoco().ProgressCalculate = value;
			_ProgressCalculateInited = false;
		}
	}

	private IProgressBar_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IProgressBar 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IProgressBar_SetValue());
	}

	public static IProgressBar Create(Aki.TDConfigMgr.Quest.Fb.IProgressBar? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IProgressBar
		{
			FbInstance = instance
		};
	}

	public static IProgressBar CreateFromSetValue(IProgressBar_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IProgressBar
		{
			PocoInterface = value
		};
	}

	public IProgressBar_SetValue ToSetValue()
	{
		return new IProgressBar_SetValue
		{
			ProgressStyle = ProgressStyle,
			ProgressCalculate = ProgressCalculate
		};
	}
}
