using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityStateAudioComponent : EntityAudioComponent
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityStateAudioComponent? FbInstance;

	protected new EntityStateAudioComponent_SetValue? PocoInterface;

	private List<IEntityStateAudioConfig> _ConfigCache;

	private bool _ConfigInited;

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

	public override IAkEventTypeConfig AkEventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AkEventType;
			}
			return PocoInterface?.AkEventType;
		}
		set
		{
			GetOrCreatePoco().AkEventType = value;
		}
	}

	public override EAudioRangeType AudioRangeType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioRangeType;
			}
			if (PocoInterface == null)
			{
				return EAudioRangeType.SceneActorRefComp;
			}
			return PocoInterface.AudioRangeType;
		}
		set
		{
			GetOrCreatePoco().AudioRangeType = value;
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

	public virtual List<IEntityStateAudioConfig> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityStateAudioConfig> config = FbInstance.Config;
				if (config != null)
				{
					_ConfigCache = new List<IEntityStateAudioConfig>(config.Count);
					for (int i = 0; i < config.Count; i++)
					{
						_ConfigCache.Add(IEntityStateAudioConfig.Create(config[i]));
					}
				}
			}
			else
			{
				_ConfigCache = PocoInterface?.Config;
			}
			return _ConfigCache;
		}
		set
		{
			GetOrCreatePoco().Config = value;
			_ConfigInited = false;
		}
	}

	private EntityStateAudioComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityStateAudioComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityStateAudioComponent_SetValue());
	}

	public static EntityStateAudioComponent Create(Aki.TDConfigMgr.Component.Fb.EntityStateAudioComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityStateAudioComponent
		{
			FbInstance = instance
		};
	}

	public static EntityStateAudioComponent CreateFromSetValue(EntityStateAudioComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityStateAudioComponent
		{
			PocoInterface = value
		};
	}

	public new EntityStateAudioComponent_SetValue ToSetValue()
	{
		return new EntityStateAudioComponent_SetValue
		{
			Disabled = Disabled,
			AkEventType = AkEventType,
			AudioRangeType = AudioRangeType,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}
