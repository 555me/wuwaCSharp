using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EPlayerAiControlTypeJsonConverter))]
[EnumExtensions]
public enum EPlayerAiControlType
{
	Enable,
	Disable
}
