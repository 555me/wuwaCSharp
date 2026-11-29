using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EChangeEntityState
{
	Directly,
	BatchDirectly,
	Loop
}
