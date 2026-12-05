namespace CSharpScript.Game.Module.Util;

public interface IScrollViewDelegate<out TProxy, out TData> where TProxy : IGridProxy<TData>
{
	void SelectGridProxy(int gridIndex, int displayIndex, bool fireEvent);

	int GetSelectedGridIndex();
}
