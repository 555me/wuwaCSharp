using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IChildEntityStateControl_SetValue
{
	public ETemplateEntityGroupType GroupType;

	public string InitState;

	public List<IChildStateChangedConfig>? OnChildStateChangedConfigs;
}
