using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetTimeScale : LevelEventBase, IStaticVariableResetter
{
	private static TimerHandle? ResumeTimerHandle;

	public LevelEventSetTimeScale(int Id)
		: base(Id)
	{
	}

	static LevelEventSetTimeScale()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected I4, but got Unknown
		Log.Instance.Info((ELogModule)122, (ELogAuthor)58, "[LevelEventSetTimeScale]", default(ReadOnlySpan<(string, object)>));
		SetTimeScale val = (SetTimeScale)(object)((inParams is SetTimeScale) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: true);
			return;
		}
		ISetGlobalTimeScale config = val.Config;
		if (config == null)
		{
			return;
		}
		ISetGlobalTimeScaleType config2 = config.Config;
		TimerHandle? resumeTimerHandle = ResumeTimerHandle;
		if (resumeTimerHandle != null && resumeTimerHandle.Valid())
		{
			ResumeTimerHandle.Remove();
			ResumeTimerHandle = null;
		}
		IOpenGlobalTimeScale val2 = (IOpenGlobalTimeScale)(object)((config2 is IOpenGlobalTimeScale) ? config2 : null);
		if (val2 != null)
		{
			float interval = val2.Duration * (float)TimeUtil.Instance.InverseMillisecond;
			if (interval > 0f)
			{
				CharacterController.Instance.EnterSelfCenteredMode(ESelfCenteredMode.LevelEvent, val2.TimeScale, val2.Duration);
				ResumeTimerHandle = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
				{
					CharacterController.Instance.ExitSelfCenteredMode(ESelfCenteredMode.LevelEvent);
					Log.Instance.Info((ELogModule)122, (ELogAuthor)58, "[LevelEventSetTimeScale] AutoClose", new ReadOnlySpan<(string, object)>(("interval(ms)", (object)interval)));
				}), (float)(int)interval, (Stat)null, (string)null, true, 1f);
				Log.Instance.Info((ELogModule)122, (ELogAuthor)58, "[LevelEventSetTimeScale] Open", new ReadOnlySpan<(string, object)>(("interval(ms)", (object)interval)));
			}
			return;
		}
		ICloseGlobalTimeScale val3 = (ICloseGlobalTimeScale)(object)((config2 is ICloseGlobalTimeScale) ? config2 : null);
		if (val3 != null)
		{
			if ((int)val3.TimeScaleCloseSource.GetValueOrDefault() == 1)
			{
				CharacterController.Instance.ExitSelfCenteredMode(ESelfCenteredMode.LevelEvent);
			}
			else if ((int)val3.TimeScaleCloseSource.GetValueOrDefault() == 2)
			{
				CharacterController.Instance.ExitSkillSelfCenteredMode();
			}
			else
			{
				CharacterController.Instance.ExitAllSelfCenteredMode();
			}
			Log instance = Log.Instance;
			(string, object) reference = ("TimeScaleCloseSource", ((int?)val3.TimeScaleCloseSource) ?? (-1));
			instance.Info((ELogModule)122, (ELogAuthor)58, "[LevelEventSetTimeScale] Close", new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ResumeTimerHandle = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ResumeTimerHandle = null;
	}
}
