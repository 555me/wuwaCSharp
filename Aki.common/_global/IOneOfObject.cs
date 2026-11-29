using System.Text.Json.Serialization;

[JsonConverter(typeof(OneOfJsonConvertor))]
public interface IOneOfObject
{
	new string ToString();
}
