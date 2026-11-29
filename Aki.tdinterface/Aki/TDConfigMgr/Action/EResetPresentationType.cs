using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EResetPresentationTypeJsonConverter))]
[EnumExtensions]
public enum EResetPresentationType
{
	Failure
}
