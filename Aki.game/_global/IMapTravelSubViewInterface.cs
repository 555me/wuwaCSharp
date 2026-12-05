using System;
using Cysharp.Threading.Tasks;

public interface IMapTravelSubViewInterface
{
	bool NeedDestroySelf { get; set; }

	void SetActive(bool visibility);

	void Destroy(Action? callback = null);

	UniTask PlayStartSequence();

	UniTask PlayCloseSequence();
}
