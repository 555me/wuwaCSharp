using CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseMachineSelectInterface
{
	void SelectMachine(TrapDefenseBuildingDevelopItemData? data);

	void SliderPointerDown();

	void SliderValueChange(TrapDefenseBuildingDevelopItemData? data);

	void SliderDragEnd();
}
