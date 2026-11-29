using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityCustomAudioComponent : EntityAudioComponent
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityCustomAudioComponent? FbInstance;

	protected new EntityCustomAudioComponent_SetValue? PocoInterface;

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

	public virtual IAudioControlType AudioControlType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AudioControlType;
			}
			return PocoInterface?.AudioControlType;
		}
		set
		{
			GetOrCreatePoco().AudioControlType = value;
		}
	}

	private EntityCustomAudioComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityCustomAudioComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityCustomAudioComponent_SetValue());
	}

	public static EntityCustomAudioComponent Create(Aki.TDConfigMgr.Component.Fb.EntityCustomAudioComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityCustomAudioComponent
		{
			FbInstance = instance
		};
	}

	public static EntityCustomAudioComponent CreateFromSetValue(EntityCustomAudioComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityCustomAudioComponent
		{
			PocoInterface = value
		};
	}

	public new EntityCustomAudioComponent_SetValue ToSetValue()
	{
		return new EntityCustomAudioComponent_SetValue
		{
			Disabled = Disabled,
			AkEventType = AkEventType,
			AudioRangeType = AudioRangeType,
			EdIsLocked = EdIsLocked,
			AudioControlType = AudioControlType
		};
	}
}
