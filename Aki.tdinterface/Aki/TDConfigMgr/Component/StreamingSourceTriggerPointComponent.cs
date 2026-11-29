using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class StreamingSourceTriggerPointComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.StreamingSourceTriggerPointComponent? FbInstance;

	protected new StreamingSourceTriggerPointComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int? Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			return PocoInterface?.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual IStreamingSourceConfigBase StreamingSource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StreamingSource;
			}
			return PocoInterface?.StreamingSource;
		}
		set
		{
			GetOrCreatePoco().StreamingSource = value;
		}
	}

	private StreamingSourceTriggerPointComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StreamingSourceTriggerPointComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StreamingSourceTriggerPointComponent_SetValue());
	}

	public static StreamingSourceTriggerPointComponent Create(Aki.TDConfigMgr.Component.Fb.StreamingSourceTriggerPointComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StreamingSourceTriggerPointComponent
		{
			FbInstance = instance
		};
	}

	public static StreamingSourceTriggerPointComponent CreateFromSetValue(StreamingSourceTriggerPointComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StreamingSourceTriggerPointComponent
		{
			PocoInterface = value
		};
	}

	public new StreamingSourceTriggerPointComponent_SetValue ToSetValue()
	{
		return new StreamingSourceTriggerPointComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Radius = Radius,
			StreamingSource = StreamingSource
		};
	}
}
