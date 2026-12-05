using Cysharp.Threading.Tasks;
using UnrealEngine;

public interface ISlotExtension
{
	UniTask OnAttach(ISlotMountPoint mount, int position);

	void OnDetach();

	void OnRefresh(IRoleSlotDisplayData data);

	UUIItem[]? QueryGuideItem(string[] configParams)
	{
		return null;
	}

	void OnSlotStartMove()
	{
	}

	void OnSlotStopMove()
	{
	}
}
