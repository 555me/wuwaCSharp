namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardInteractItemBlockData
{
	public int Rotate;

	public IPanelPos Pos;

	public DockyardItemBlockOriginalData Data;

	public DockyardInteractItemBlockData(DockyardItemBlockOriginalData data)
	{
		Rotate = 0;
		Pos = new PanelPos
		{
			RowIndex = -1,
			ColIndex = -1
		};
		Data = data;
	}
}
