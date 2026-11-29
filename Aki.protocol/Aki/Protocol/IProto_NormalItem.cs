namespace Aki.Protocol;

public interface IProto_NormalItem
{
	int Id { get; }

	int Count { get; }

	long ExpireTime { get; }
}
