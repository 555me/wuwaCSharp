using System;
using System.Collections.Generic;
using UnrealEngine;

public class FoleySynthModel1Handler : FoleySynthHandlerBase<FoleySynthModel1Config>
{
	public FoleySynthModel1Handler(CharacterActorComponent? actorComp, CharacterAkComponent? akComp, int recordCount)
		: base(actorComp, akComp, recordCount)
	{
	}

	protected override void OnInit(IReadOnlyList<FoleySynthModel1Config> configs)
	{
		foreach (FoleySynthModel1Config config in configs)
		{
			FoleySynthModelConfigs.Add(config);
		}
	}

	protected override void OnParseBoneSpeedForAudio()
	{
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < FoleySynthModelConfigs.Count; i++)
		{
			double speed = FoleySynthRecordsModel[RecordIndex][i].Speed;
			int state = FoleySynthModelDynamicConfigs[i].State;
			FoleySynthModel1Config foleySynthModel1Config = FoleySynthModelConfigs[i];
			switch (state)
			{
			case -1:
				if (speed > (double)foleySynthModel1Config.Ceil)
				{
					AudioController.Instance.PostEventByComponent(foleySynthModel1Config.CeilEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
					FoleySynthModelDynamicConfigs[i].State = 1;
					num = (float)speed;
					num2 = foleySynthModel1Config.CeilInterpolation;
					if (IsDebug)
					{
						Log instance3 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
						buffer3[0] = ("Model", GetType().Name);
						buffer3[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
						buffer3[2] = ("Event", foleySynthModel1Config.CeilEvent);
						instance3.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer3);
					}
				}
				else if (speed < (double)foleySynthModel1Config.Floor)
				{
					AudioController.Instance.PostEventByComponent(foleySynthModel1Config.FloorEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
					FoleySynthModelDynamicConfigs[i].State = 0;
					num = 0f;
					num2 = foleySynthModel1Config.FloorInterpolation;
					if (IsDebug)
					{
						Log instance4 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
						buffer4[0] = ("Model", GetType().Name);
						buffer4[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
						buffer4[2] = ("Event", foleySynthModel1Config.FloorEvent);
						instance4.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer4);
					}
				}
				((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel1Config.Rtpc, num, (int)num2, "");
				break;
			case 0:
				if (speed > (double)foleySynthModel1Config.Ceil)
				{
					AudioController.Instance.PostEventByComponent(foleySynthModel1Config.CeilEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
					FoleySynthModelDynamicConfigs[i].State = 1;
					num = (float)speed;
					num2 = foleySynthModel1Config.CeilInterpolation;
					((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel1Config.Rtpc, num, (int)num2, "");
					if (IsDebug)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("Model", GetType().Name);
						buffer2[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
						buffer2[2] = ("Event", foleySynthModel1Config.CeilEvent);
						instance2.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer2);
					}
				}
				else
				{
					num = 0f;
					num2 = foleySynthModel1Config.FloorInterpolation;
				}
				break;
			case 1:
				if (speed < (double)foleySynthModel1Config.Floor)
				{
					AudioController.Instance.PostEventByComponent(foleySynthModel1Config.FloorEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
					FoleySynthModelDynamicConfigs[i].State = 0;
					num = 0f;
					num2 = foleySynthModel1Config.FloorInterpolation;
					((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel1Config.Rtpc, num, (int)num2, "");
					if (IsDebug)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("Model", GetType().Name);
						buffer[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
						buffer[2] = ("Event", foleySynthModel1Config.FloorEvent);
						instance.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				else
				{
					num = (float)speed;
					num2 = foleySynthModel1Config.CeilInterpolation;
					((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel1Config.Rtpc, num, (int)num2, "");
				}
				break;
			}
		}
		if (IsDebug)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
			buffer5[0] = ("Model", GetType().Name);
			buffer5[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer5[2] = ("rtpcSpeed", num);
			buffer5[3] = ("interpolation", num2);
			instance5.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer5);
		}
	}
}
