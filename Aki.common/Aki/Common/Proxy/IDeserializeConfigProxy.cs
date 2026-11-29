using Aki.Config;

namespace Aki.Common.Proxy;

public interface IDeserializeConfigProxy
{
	DeserializeConfigResult<string> ParseStringRange(byte[] buffer, int begin, int size, params LogList<(string, object?)> pairs);

	DeserializeConfigResult<int> ParseInt(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs);

	DeserializeConfigResult<float> ParseFloat(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs);

	DeserializeConfigResult<long> ParseBigInt(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs);

	DeserializeConfigResult<bool> ParseBoolean(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs);

	DeserializeConfigResult<string> ParseString(byte[] buffer, int startIndex = 0, params LogList<(string, object?)> pairs);
}
