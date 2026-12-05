namespace CSharpScript.Game.Module.SolarSchool;

public interface IExtractionPoolHandler<TItem>
{
	bool HasItem();

	TItem GetItem();

	void PutItem(TItem item);

	void Clear();
}
