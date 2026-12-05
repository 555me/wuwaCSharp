namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballWeaponMultiTemplateGridData : IMultiTemplateGridData<IPinballItemSyncWeaponGridViewData, PinballItemSyncWeaponGridView>, IMultiTemplateGridData
{
	public IPinballItemSyncWeaponGridViewData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public PinballWeaponMultiTemplateGridData(IPinballItemSyncWeaponGridViewData data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 1;
	}

	public PinballItemSyncWeaponGridView CreateProxy()
	{
		PinballItemSyncWeaponGridView pinballItemSyncWeaponGridView = new PinballItemSyncWeaponGridView();
		pinballItemSyncWeaponGridView.BindOnStateChangeCallback(OnStateChange);
		return pinballItemSyncWeaponGridView;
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
