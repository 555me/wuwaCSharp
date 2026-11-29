using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IConditionalStreamingSource : IStreamingSourceConfigBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IConditionalStreamingSource? FbInstance;

	protected new IConditionalStreamingSource_SetValue? PocoInterface;

	private List<IConditionalStreamingSourceConfig> _StreamingSourceConfigsCache;

	private bool _StreamingSourceConfigsInited;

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

	public virtual List<IConditionalStreamingSourceConfig> StreamingSourceConfigs
	{
		get
		{
			if (_StreamingSourceConfigsInited)
			{
				return _StreamingSourceConfigsCache;
			}
			_StreamingSourceConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionalStreamingSourceConfig> streamingSourceConfigs = FbInstance.StreamingSourceConfigs;
				if (streamingSourceConfigs != null)
				{
					_StreamingSourceConfigsCache = new List<IConditionalStreamingSourceConfig>(streamingSourceConfigs.Count);
					for (int i = 0; i < streamingSourceConfigs.Count; i++)
					{
						_StreamingSourceConfigsCache.Add(IConditionalStreamingSourceConfig.Create(streamingSourceConfigs[i]));
					}
				}
			}
			else
			{
				_StreamingSourceConfigsCache = PocoInterface?.StreamingSourceConfigs;
			}
			return _StreamingSourceConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StreamingSourceConfigs = value;
			_StreamingSourceConfigsInited = false;
		}
	}

	private IConditionalStreamingSource_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IConditionalStreamingSource 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IConditionalStreamingSource_SetValue());
	}

	public static IConditionalStreamingSource Create(Aki.TDConfigMgr.Component.Fb.IConditionalStreamingSource? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IConditionalStreamingSource
		{
			FbInstance = instance
		};
	}

	public static IConditionalStreamingSource CreateFromSetValue(IConditionalStreamingSource_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IConditionalStreamingSource
		{
			PocoInterface = value
		};
	}

	public new IConditionalStreamingSource_SetValue ToSetValue()
	{
		return new IConditionalStreamingSource_SetValue
		{
			Type = Type,
			StreamingSourceConfigs = StreamingSourceConfigs
		};
	}
}
