using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class EntityStateAudioComponent_SetValue
{
	public bool? Disabled;

	public IAkEventTypeConfig AkEventType;

	public EAudioRangeType AudioRangeType;

	public bool? EdIsLocked;

	public List<IEntityStateAudioConfig> Config;
}
