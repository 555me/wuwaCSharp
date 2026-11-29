using UnrealEngine;

public interface ISyncGridProxy
{
	int GridIndex { get; set; }

	void Refresh(object data);

	void Clear();

	void CreateByActor(AActor actor);

	void CreateThenShowByActor(AActor actor);
}
public interface ISyncGridProxy<TData> : ISyncGridProxy
{
	void Refresh(TData data);
}
