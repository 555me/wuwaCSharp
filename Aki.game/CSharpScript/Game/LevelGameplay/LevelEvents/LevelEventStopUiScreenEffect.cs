using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStopUiScreenEffect : LevelEventBase
{
	public LevelEventStopUiScreenEffect(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		StopUiScreenEffect val = (StopUiScreenEffect)(object)((inParams is StopUiScreenEffect) ? inParams : null);
		if (!ResourceSystem.Instance.CheckAssetLoaded<EffectScreenPlayData_C>(val.EffectDaPath))
		{
			FinishExecute(value: true);
			return;
		}
		ScreenEffectModel.Instance?.EndScreenEffectByPath(val.EffectDaPath);
		if (!IsAsync)
		{
			EffectScreenPlayData_C loadedAsset = ResourceSystem.Instance.GetLoadedAsset<EffectScreenPlayData_C>(val.EffectDaPath);
			if (loadedAsset == null)
			{
				Log.Instance.Warn((ELogModule)119, (ELogAuthor)40, "[LevelEventStopUiScreenEffect] 特效资源未加载, 无法获取End时间", default(ReadOnlySpan<(string, object)>));
				FinishExecute(value: true);
				return;
			}
			float num = loadedAsset.End * 1000f;
			if (num < 20f)
			{
				FinishExecute(value: true);
				return;
			}
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				FinishExecute(value: true);
			}), num, (Stat)null, (string)null, true, 1f);
		}
		else
		{
			FinishExecute(value: true);
		}
	}
}
