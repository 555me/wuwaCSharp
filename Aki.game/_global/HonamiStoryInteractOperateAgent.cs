public class HonamiStoryInteractOperateAgent
{
	public HonamiStoryBackpackPanelBase? StartOperateBackpack;

	public HonamiStoryItemDataBase? OperateData;

	public float BaseWidth;

	public float BaseHeight;

	public HonamiStoryBackpackPanelBase? TargetOperateBackpack;

	public int TargetPosition = -1;

	public void Clear()
	{
		StartOperateBackpack = null;
		OperateData = null;
		BaseHeight = 0f;
		BaseWidth = 0f;
		TargetOperateBackpack = null;
		TargetPosition = -1;
	}
}
