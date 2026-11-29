using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum EEditFlag
{
	[EnumStringMember("新增")]
	Add,
	[EnumStringMember("修改")]
	Modify,
	[EnumStringMember("删除")]
	Delete
}
