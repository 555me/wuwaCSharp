public interface IQueryLocalText : IConfigQuery, IStaticVariableResetter
{
	static abstract string? GetLocalText(int id, string? culture = null);
}
