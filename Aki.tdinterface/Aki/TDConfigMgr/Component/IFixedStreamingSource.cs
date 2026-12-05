using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFixedStreamingSource : IStreamingSourceConfigBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IFixedStreamingSource? FbInstance;

	protected new IFixedStreamingSource_SetValue? PocoInterface;

	private IStreamingSourceConfig _StreamingSourceConfigCache;

	private bool _StreamingSourceConfigInited;

	public override EStreamingSourceMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EStreamingSourceMode.Fixed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IStreamingSourceConfig StreamingSourceConfig
	{
		get
		{
			if (_StreamingSourceConfigInited)
			{
				return _StreamingSourceConfigCache;
			}
			_StreamingSourceConfigInited = true;
			if (FbInstance != null)
			{
				_StreamingSourceConfigCache = IStreamingSourceConfig.Create(FbInstance.StreamingSourceConfig);
			}
			else
			{
				_StreamingSourceConfigCache = PocoInterface?.StreamingSourceConfig;
			}
			return _StreamingSourceConfigCache;
		}
		set
		{
			GetOrCreatePoco().StreamingSourceConfig = value;
			_StreamingSourceConfigInited = false;
		}
	}

	private IFixedStreamingSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFixedStreamingSource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFixedStreamingSource_SetValue());
	}

	public static IFixedStreamingSource Create(Aki.TDConfigMgr.Component.Fb.IFixedStreamingSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFixedStreamingSource
		{
			FbInstance = instance
		};
	}

	public static IFixedStreamingSource CreateFromSetValue(IFixedStreamingSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFixedStreamingSource
		{
			PocoInterface = value
		};
	}

	public new IFixedStreamingSource_SetValue ToSetValue()
	{
		return new IFixedStreamingSource_SetValue
		{
			Type = Type,
			StreamingSourceConfig = StreamingSourceConfig
		};
	}
}
