using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ELimitPlayOperation
{
	AllowCamera,
	AllowAction,
	AllowMove,
	AllowMoveNew,
	AllowUi,
	AllowMouse,
	BlockAll
}
