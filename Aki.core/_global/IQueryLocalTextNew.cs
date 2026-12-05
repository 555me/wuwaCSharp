public interface IQueryLocalTextNew : IConfigQuery, IStaticVariableResetter
{
	static abstract string? GetLocalTextNew(string id, string? culture = null);
}
