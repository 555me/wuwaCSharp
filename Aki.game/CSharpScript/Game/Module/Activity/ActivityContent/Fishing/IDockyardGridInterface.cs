namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IDockyardGridInterface
{
	void OnItemBlockClick(int id);

	bool CanDrag(int id);

	bool DragBegin(int id);

	bool DragEnd(int id);
}
