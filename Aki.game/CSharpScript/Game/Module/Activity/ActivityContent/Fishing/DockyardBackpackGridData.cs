namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardBackpackGridData
{
	private EBackpackGridType Type = EBackpackGridType.Enable;

	private bool IsQuicklySellInternal;

	private int ItemBlockIdInternal = -1;

	protected readonly IPanelPos PosData;

	public int ItemBlockId => ItemBlockIdInternal;

	public bool IsValid => Type != EBackpackGridType.Disable;

	public bool IsQuicklySell => IsQuicklySellInternal;

	public DockyardBackpackGridData(IPanelPos posData)
	{
		PosData = posData;
	}

	public void SetIsQuicklySell(bool value)
	{
		IsQuicklySellInternal = value;
	}

	public void SetGridType(EBackpackGridType type)
	{
		Type = type;
	}

	public void SetItemBlockId(int id)
	{
		ItemBlockIdInternal = id;
	}
}
