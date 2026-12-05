using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(EFadeInScreenShowTypeJsonConverter))]
[EnumExtensions]
public enum EFadeInScreenShowType
{
	White,
	Black
}
