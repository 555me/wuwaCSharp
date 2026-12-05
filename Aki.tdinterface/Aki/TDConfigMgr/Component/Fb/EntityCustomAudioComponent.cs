using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityCustomAudioComponent : EntityAudioComponent
{
	private IEntityCustomAudioComponent Instance;

	private Aki.TDConfigMgr.Component.IAkEventTypeConfig _AkEventTypeCache;

	private bool _AkEventTypeInited;

	private Aki.TDConfigMgr.Component.IAudioControlType _AudioControlTypeCache;

	private bool _AudioControlTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override Aki.TDConfigMgr.Component.IAkEventTypeConfig AkEventType
	{
		get
		{
			if (_AkEventTypeInited)
			{
				return _AkEventTypeCache;
			}
			_AkEventTypeInited = true;
			_AkEventTypeCache = ComponentReadHelper.ReadEntityCustomAudioComponent_AkEventType(Instance);
			return _AkEventTypeCache;
		}
	}

	public override EAudioRangeType AudioRangeType => (EAudioRangeType)Instance.AudioRangeType;

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IAudioControlType AudioControlType
	{
		get
		{
			if (_AudioControlTypeInited)
			{
				return _AudioControlTypeCache;
			}
			_AudioControlTypeInited = true;
			_AudioControlTypeCache = ComponentReadHelper.ReadEntityCustomAudioComponent_AudioControlType(Instance);
			return _AudioControlTypeCache;
		}
	}

	public static EntityCustomAudioComponent Create(IEntityCustomAudioComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityCustomAudioComponent
		{
			Instance = instance.Value
		};
	}
}
