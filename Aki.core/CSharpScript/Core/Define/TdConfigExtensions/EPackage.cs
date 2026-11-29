using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Core.Define.TdConfigExtensions;

[JsonConverter(typeof(EPackageJsonConverter))]
[EnumExtensions]
public enum EPackage
{
	[EnumStringMember("M")]
	Message,
	[EnumStringMember("C")]
	Connect,
	[EnumStringMember("CA")]
	ConnectAck
}
