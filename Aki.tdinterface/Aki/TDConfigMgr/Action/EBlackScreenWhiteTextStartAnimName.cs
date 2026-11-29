using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EBlackScreenWhiteTextStartAnimNameJsonConverter))]
[EnumExtensions]
public enum EBlackScreenWhiteTextStartAnimName
{
	Start01,
	Start02,
	Start03
}
