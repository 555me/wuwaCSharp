using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EntityStateAudioComponent : EntityAudioComponent
{
	private IEntityStateAudioComponent Instance;

	private Aki.TDConfigMgr.Component.IAkEventTypeConfig _AkEventTypeCache;

	private bool _AkEventTypeInited;

	private List<IEntityStateAudioConfig> _ConfigCache;

	private bool _ConfigInited;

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
			_AkEventTypeCache = ComponentReadHelper.ReadEntityStateAudioComponent_AkEventType(Instance);
			return _AkEventTypeCache;
		}
	}

	public override EAudioRangeType AudioRangeType => (EAudioRangeType)Instance.AudioRangeType;

	public override bool? EdIsLocked => null;

	public virtual List<IEntityStateAudioConfig> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IEntityStateAudioConfig>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IEntityStateAudioConfig.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public static EntityStateAudioComponent Create(IEntityStateAudioComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EntityStateAudioComponent
		{
			Instance = instance.Value
		};
	}
}
