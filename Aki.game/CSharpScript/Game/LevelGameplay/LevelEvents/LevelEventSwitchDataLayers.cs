using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSwitchDataLayers : LevelEventBase
{
	public LevelEventSwitchDataLayers(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		SwitchDataLayers val = (SwitchDataLayers)(object)((inParams is SwitchDataLayers) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "执行行为LevelEventSwitchDataLayers失败，参数错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<string> unloads = new List<string>();
		List<string> newLoads = new List<string>();
		DataLayerConfig value;
		foreach (int unloadDataLayer in val.UnloadDataLayers)
		{
			Nullable config = ConfigDataLayerConfigById.GetConfig(unloadDataLayer, true);
			List<string> list = unloads;
			value = config.Value;
			list.Add(value.DataLayer);
		}
		foreach (int loadDataLayer in val.LoadDataLayers)
		{
			Nullable config2 = ConfigDataLayerConfigById.GetConfig(loadDataLayer, true);
			List<string> list2 = newLoads;
			value = config2.Value;
			list2.Add(value.DataLayer);
		}
		GameModeController instance = GameModeController.Instance;
		string[] unloadDataLayers = unloads.ToArray();
		string[] activateDataLayers = newLoads.ToArray();
		Action<bool> callback = (bool result) =>
		{
			if (!result)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("unloads", string.Join(",", unloads));
				buffer[1] = ("newLoads", string.Join(",", newLoads));
				instance2.Error((ELogModule)105, (ELogAuthor)19, "切换DataLayer失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		};
		ISwitchDataLayersTransitionWithSequence transitionOption = val.TransitionOption;
		string sequencePath = ((transitionOption != null) ? transitionOption.SequencePath : null);
		ISwitchDataLayersTransitionWithSequence transitionOption2 = val.TransitionOption;
		instance.SwitchDataLayer(unloadDataLayers, activateDataLayers, callback, sequencePath, (transitionOption2 != null) ? transitionOption2.SeqMarkBeforeModifyMat : null, val.MaterialDataForLoadedLayers, val.MaterialDataForUnloadLayers);
	}
}
