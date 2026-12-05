using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityAudioComponent : IComponentBase
{
	private IEntityAudioComponent Instance;

	private Aki.TDConfigMgr.Component.IAkEventTypeConfig _AkEventTypeCache;

	private bool _AkEventTypeInited;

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

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IAkEventTypeConfig AkEventType
	{
		get
		{
			if (_AkEventTypeInited)
			{
				return _AkEventTypeCache;
			}
			_AkEventTypeInited = true;
			_AkEventTypeCache = ComponentReadHelper.ReadEntityAudioComponent_AkEventType(Instance);
			return _AkEventTypeCache;
		}
	}

	public virtual EAudioRangeType AudioRangeType => (EAudioRangeType)Instance.AudioRangeType;

	public static EntityAudioComponent Create(IEntityAudioComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityAudioComponent
		{
			Instance = instance.Value
		};
	}
}
