using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISequenceTrackControlPoint
{
	protected Aki.TDConfigMgr.Component.Fb.ISequenceTrackControlPoint? FbInstance;

	protected ISequenceTrackControlPoint_SetValue? PocoInterface;

	public virtual string Mark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mark;
		}
		set
		{
			GetOrCreatePoco().Mark = value;
		}
	}

	private ISequenceTrackControlPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISequenceTrackControlPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISequenceTrackControlPoint_SetValue());
	}

	public static ISequenceTrackControlPoint Create(Aki.TDConfigMgr.Component.Fb.ISequenceTrackControlPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISequenceTrackControlPoint
		{
			FbInstance = instance
		};
	}

	public static ISequenceTrackControlPoint CreateFromSetValue(ISequenceTrackControlPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISequenceTrackControlPoint
		{
			PocoInterface = value
		};
	}

	public ISequenceTrackControlPoint_SetValue ToSetValue()
	{
		return new ISequenceTrackControlPoint_SetValue
		{
			Mark = Mark
		};
	}
}
