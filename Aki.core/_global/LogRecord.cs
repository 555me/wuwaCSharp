using CSharpScript.Typing;

[LogJsonSerializable]
public class LogRecord : ILogRecord
{
	public readonly int Sp = (KuroApplication.IsBuildShipping() ? 1 : 0);

	public readonly int? Ed = (KuroApplication.IsWithEditor() ? new int?(1) : ((int?)null));

	[LogJsonRaw]
	public readonly string? Context;

	public string? P4V;

	public string? Br;

	public readonly int PlayerId;

	public readonly int Id;

	public readonly string Level;

	public readonly string Module;

	public readonly string? Category;

	public readonly string Author;

	public readonly string Msg;

	public readonly string? Stack;

	public LogRecord(string? p4v, string? br, int playerId, int id, ELogLevel level, ELogModule module, string? category, string author, string msg, string? context, string? stack)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		P4V = p4v;
		Br = br;
		PlayerId = playerId;
		Id = id;
		Level = level.ToEnumString();
		Module = ELogModuleExtensions.ToEnumString(module);
		Category = category;
		Author = author;
		Msg = msg;
		Context = context;
		Stack = stack;
	}
}
