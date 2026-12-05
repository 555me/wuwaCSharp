using System;

namespace CSharpScript.Game.Module.DataLayerSwitch;

public class DataLayerSwitchContext
{
	private bool DataLayerSwitchingInternal;

	private bool DataLayerStreamingInternal;

	private int CurrentSwitchInstIdInternal;

	private bool DataLayerSwitchAbortedInternal;

	private CustomPromise<bool>? DataLayerSwitchAbortPromiseInternal;

	private CustomPromise<bool>? DataLayerChangeVoxelPromiseInternal;

	private CustomPromise<bool>? DataLayerChangeStreamingPromiseInternal;

	public bool DataLayerSwitching => DataLayerSwitchingInternal;

	public bool DataLayerStreaming => DataLayerStreamingInternal;

	public int CurrentSwitchInstId => CurrentSwitchInstIdInternal;

	public bool DataLayerSwitchAborted => DataLayerSwitchAbortedInternal;

	public CustomPromise<bool>? DataLayerSwitchAbortPromise => DataLayerSwitchAbortPromiseInternal;

	public CustomPromise<bool>? DataLayerChangeVoxelPromise => DataLayerChangeVoxelPromiseInternal;

	public CustomPromise<bool>? DataLayerChangeStreamingPromise => DataLayerChangeStreamingPromiseInternal;

	public void ResetDataLayerSwitchAbort()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:重置打断标志并新建打断信号", default(ReadOnlySpan<(string, object)>));
		DataLayerSwitchAbortedInternal = false;
		DataLayerSwitchAbortPromiseInternal = new CustomPromise<bool>();
	}

	public void AbortDataLayerSwitch()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("InstId", CurrentSwitchInstIdInternal);
		buffer[1] = ("已打断", DataLayerSwitchAbortedInternal);
		instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:打断DataLayer切换", (ReadOnlySpan<(string, object)>)buffer);
		DataLayerSwitchAbortedInternal = true;
		DataLayerSwitchAbortPromiseInternal?.SetResult(true);
	}

	public void InitDataLayerStreamingData()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:初始化流送数据", new ReadOnlySpan<(string, object)>(("InstId", (object)CurrentSwitchInstIdInternal)));
		DataLayerStreamingInternal = true;
		DataLayerChangeVoxelPromiseInternal = new CustomPromise<bool>();
		DataLayerChangeStreamingPromiseInternal = new CustomPromise<bool>();
	}

	public void ClearDataLayerStreamingData()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:清理流送数据", new ReadOnlySpan<(string, object)>(("InstId", (object)CurrentSwitchInstIdInternal)));
		DataLayerStreamingInternal = false;
		DataLayerChangeVoxelPromiseInternal?.SetResult(true);
		DataLayerChangeStreamingPromiseInternal?.SetResult(true);
	}

	public void BeginDataLayerSwitch(int currentSwitchInstId)
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:开始DataLayer切换", new ReadOnlySpan<(string, object)>(("InstId", (object)currentSwitchInstId)));
		DataLayerSwitchingInternal = true;
		CurrentSwitchInstIdInternal = currentSwitchInstId;
	}

	public void FinishDataLayerSwitch()
	{
		Log.Instance.Info((ELogModule)81, (ELogAuthor)40, "DataLayerSwitchContext:结束DataLayer切换", new ReadOnlySpan<(string, object)>(("InstId", (object)CurrentSwitchInstIdInternal)));
		DataLayerSwitchingInternal = false;
		CurrentSwitchInstIdInternal = 0;
	}
}
