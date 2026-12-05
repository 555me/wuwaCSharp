public interface IFloroRanchCardOrToyData
{
	int Id { get; }

	string Name { get; }

	string Desc { get; }

	string GetName();

	int GetRarity();

	string GetIcon();
}
