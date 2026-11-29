using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityAudioComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityAudioComponent? FbInstance;

	protected new EntityAudioComponent_SetValue? PocoInterface;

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

	public virtual IAkEventTypeConfig AkEventType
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

	public virtual EAudioRangeType AudioRangeType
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

	private EntityAudioComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityAudioComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityAudioComponent_SetValue());
	}

	public static EntityAudioComponent Create(Aki.TDConfigMgr.Component.Fb.EntityAudioComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityAudioComponent
		{
			FbInstance = instance
		};
	}

	public static EntityAudioComponent CreateFromSetValue(EntityAudioComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityAudioComponent
		{
			PocoInterface = value
		};
	}

	public new EntityAudioComponent_SetValue ToSetValue()
	{
		return new EntityAudioComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AkEventType = AkEventType,
			AudioRangeType = AudioRangeType
		};
	}
}
