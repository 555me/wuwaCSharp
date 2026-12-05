using UnrealEngine;

public interface IUiModelRenderingMaterialChange
{
	void OnRenderingMaterialAdd(int materialId, UObject data, bool isGroup, bool withAnimObject);

	void OnRenderingMaterialRemove(int materialId, bool isGroup, bool withEnding);
}
