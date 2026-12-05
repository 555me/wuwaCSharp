using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ElementalWellComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ElementalWellComponent? FbInstance;

	protected new ElementalWellComponent_SetValue? PocoInterface;

	private IWellStreamingRenderConfig _StreamingRenderConfigCache;

	private bool _StreamingRenderConfigInited;

	private IStreamingWaitConfig _StreamWaitConfigCache;

	private bool _StreamWaitConfigInited;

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

	public virtual EElementalWellEntryType WellType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WellType;
			}
			if (PocoInterface == null)
			{
				return EElementalWellEntryType.Entry;
			}
			return PocoInterface.WellType;
		}
		set
		{
			GetOrCreatePoco().WellType = value;
		}
	}

	public virtual IWellStreamingRenderConfig StreamingRenderConfig
	{
		get
		{
			if (_StreamingRenderConfigInited)
			{
				return _StreamingRenderConfigCache;
			}
			_StreamingRenderConfigInited = true;
			if (FbInstance != null)
			{
				_StreamingRenderConfigCache = IWellStreamingRenderConfig.Create(FbInstance.StreamingRenderConfig);
			}
			else
			{
				_StreamingRenderConfigCache = PocoInterface?.StreamingRenderConfig;
			}
			return _StreamingRenderConfigCache;
		}
		set
		{
			GetOrCreatePoco().StreamingRenderConfig = value;
			_StreamingRenderConfigInited = false;
		}
	}

	public virtual IStreamingWaitConfig StreamWaitConfig
	{
		get
		{
			if (_StreamWaitConfigInited)
			{
				return _StreamWaitConfigCache;
			}
			_StreamWaitConfigInited = true;
			if (FbInstance != null)
			{
				_StreamWaitConfigCache = IStreamingWaitConfig.Create(FbInstance.StreamWaitConfig);
			}
			else
			{
				_StreamWaitConfigCache = PocoInterface?.StreamWaitConfig;
			}
			return _StreamWaitConfigCache;
		}
		set
		{
			GetOrCreatePoco().StreamWaitConfig = value;
			_StreamWaitConfigInited = false;
		}
	}

	public virtual string? StreamingFinishedToState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StreamingFinishedToState;
			}
			return PocoInterface?.StreamingFinishedToState;
		}
		set
		{
			GetOrCreatePoco().StreamingFinishedToState = value;
		}
	}

	public virtual string? LeaveRangeToState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LeaveRangeToState;
			}
			return PocoInterface?.LeaveRangeToState;
		}
		set
		{
			GetOrCreatePoco().LeaveRangeToState = value;
		}
	}

	public virtual string? PrefabBindPointKey
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PrefabBindPointKey;
			}
			return PocoInterface?.PrefabBindPointKey;
		}
		set
		{
			GetOrCreatePoco().PrefabBindPointKey = value;
		}
	}

	private ElementalWellComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ElementalWellComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ElementalWellComponent_SetValue());
	}

	public static ElementalWellComponent Create(Aki.TDConfigMgr.Component.Fb.ElementalWellComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ElementalWellComponent
		{
			FbInstance = instance
		};
	}

	public static ElementalWellComponent CreateFromSetValue(ElementalWellComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ElementalWellComponent
		{
			PocoInterface = value
		};
	}

	public new ElementalWellComponent_SetValue ToSetValue()
	{
		return new ElementalWellComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WellType = WellType,
			StreamingRenderConfig = StreamingRenderConfig,
			StreamWaitConfig = StreamWaitConfig,
			StreamingFinishedToState = StreamingFinishedToState,
			LeaveRangeToState = LeaveRangeToState,
			PrefabBindPointKey = PrefabBindPointKey
		};
	}
}
