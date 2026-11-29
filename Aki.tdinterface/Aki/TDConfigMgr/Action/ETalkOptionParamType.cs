using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[EnumExtensions]
public enum ETalkOptionParamType
{
	QteSucceed,
	QteFailed,
	QteSucceedDelayExec,
	QteFailedDelayExec,
	RogueRandomEvent,
	PhoneMessageEmoji,
	VisualNovel
}
