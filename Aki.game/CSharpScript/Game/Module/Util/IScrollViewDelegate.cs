namespace CSharpScript.Game.Module.Util;

public interface IScrollViewDelegate
{
	void SelectGridProxy(int gridIndex, int displayIndex, bool fireEvent);

	int GetSelectedGridIndex();
}
