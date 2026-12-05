namespace Aki.Config;

public struct DeserializeConfigResult<T>
{
	public bool Success;

	public T Value;

	public int Position;
}
