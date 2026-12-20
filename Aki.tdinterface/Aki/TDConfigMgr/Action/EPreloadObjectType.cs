using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EPreloadObjectType
{
	PreloadTrialCharacterForSkill,
	PreloadPhantomCharacterForSkill,
	PreloadFlows,
	PreloadMp4s,
	PreloadLinkResource,
	PreloadFightDataTable
}
