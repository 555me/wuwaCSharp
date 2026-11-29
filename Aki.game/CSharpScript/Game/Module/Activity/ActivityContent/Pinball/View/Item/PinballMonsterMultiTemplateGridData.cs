namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballMonsterMultiTemplateGridData : IMultiTemplateGridData<IPinballItemSyncMonsterGridViewData, PinballItemSyncMonsterGridView>, IMultiTemplateGridData
{
	public IPinballItemSyncMonsterGridViewData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public PinballMonsterMultiTemplateGridData(IPinballItemSyncMonsterGridViewData data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 1;
	}

	public PinballItemSyncMonsterGridView CreateProxy()
	{
		PinballItemSyncMonsterGridView pinballItemSyncMonsterGridView = new PinballItemSyncMonsterGridView();
		pinballItemSyncMonsterGridView.BindOnStateChangeCallback(OnStateChange);
		return pinballItemSyncMonsterGridView;
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}

	private void OnStateChange(IPinballItemToggleCallback callbackParameter)
	{
		Data.OnStateChangeDelegate(callbackParameter);
	}
}
