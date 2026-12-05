public interface IHandler
{
	EHandlerType Type { get; }

	bool? IsSync { get; set; }

	bool? IsCache { get; set; }
}
