using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowSwitchDataLayers : LevelFlowActionBase
{
	private SwitchDataLayers? Params;

	public LevelFlowSwitchDataLayers Init(SwitchDataLayers params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnExecute()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)19, "执行行为LevelFlowSwitchDataLayers失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<string> unloads = new List<string>();
		List<string> newLoads = new List<string>();
		DataLayerConfig value;
		foreach (int unloadDataLayer in Params.UnloadDataLayers)
		{
			Nullable config = ConfigDataLayerConfigById.GetConfig(unloadDataLayer, true);
			List<string> list = unloads;
			value = config.Value;
			list.Add(value.DataLayer);
		}
		foreach (int loadDataLayer in Params.LoadDataLayers)
		{
			Nullable config2 = ConfigDataLayerConfigById.GetConfig(loadDataLayer, true);
			List<string> list2 = newLoads;
			value = config2.Value;
			list2.Add(value.DataLayer);
		}
		ISwitchDataLayersTransitionWithSequence transitionOption = Params.TransitionOption;
		GameModeController.Instance.SwitchDataLayer(unloads, newLoads, (bool result) =>
		{
			if (!result)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", string.Join(",", unloads));
				buffer[1] = ("newLoads", string.Join(",", newLoads));
				instance.Error((ELogModule)105, (ELogAuthor)19, "切换DataLayer失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}, (transitionOption != null) ? transitionOption.SequencePath : null, (transitionOption != null) ? transitionOption.SeqMarkBeforeModifyMat : null, Params.MaterialDataForLoadedLayers, Params.MaterialDataForUnloadLayers);
		FinishExecute(isSuccess: true);
	}
}
