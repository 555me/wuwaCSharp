using System;
using System.Collections.Generic;
using UnrealEngine;

public class FoleySynthModel2Handler(CharacterActorComponent? actorComp, CharacterAkComponent? akComp, int recordCount) : FoleySynthHandlerBase<FoleySynthModel2Config>(actorComp, akComp, recordCount)
{
	private readonly List<float> CacheSpeed = new List<float>();

	public int VelocityMaxCount { get; set; }

	protected override void OnInit(IReadOnlyList<FoleySynthModel2Config> configs)
	{
		foreach (FoleySynthModel2Config config in configs)
		{
			FoleySynthModelConfigs.Add(config);
			CacheSpeed.Add(-1f);
		}
	}

	protected override void OnParseBoneSpeedForAudio()
	{
		List<float> list = new List<float>();
		List<float> list2 = new List<float>();
		for (int i = 0; i < FoleySynthModelConfigs.Count; i++)
		{
			list.Add(0f);
			list2.Add(0f);
		}
		for (int j = 0; j < FoleySynthModelConfigs.Count; j++)
		{
			if (CacheSpeed[j] == -1f)
			{
				FoleySynthModel2Config foleySynthModel2Config = FoleySynthModelConfigs[j];
				if (!(GetCurrentRecord(j).Speed > (double)foleySynthModel2Config.Ceil))
				{
					continue;
				}
				AudioController.Instance.PostEventByComponent(foleySynthModel2Config.CeilEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
				if (IsDebug)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("Model", GetType().Name);
					buffer[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
					buffer[2] = ("Event", foleySynthModel2Config.CeilEvent);
					instance.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer);
				}
				for (int k = 0; k < RecordCount; k++)
				{
					double acceleration = FoleySynthRecordsModel[k][j].Acceleration;
					if (acceleration > (double)list2[j])
					{
						list2[j] = (float)acceleration;
					}
				}
				for (int l = 0; l < VelocityMaxCount; l++)
				{
					int preRecordIndex = GetPreRecordIndex(l);
					double speed = FoleySynthRecordsModel[preRecordIndex][j].Speed;
					if (speed > (double)list[j])
					{
						list[j] = (float)speed;
					}
				}
				((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel2Config.RtpcVelMax, list[j], 0, "");
				((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel2Config.RtpcAccMax, list2[j], 0, "");
				CacheSpeed[j] = list[j];
				continue;
			}
			FoleySynthModel2Config foleySynthModel2Config2 = FoleySynthModelConfigs[j];
			double speed2 = GetCurrentRecord(j).Speed;
			if (speed2 < (double)foleySynthModel2Config2.Floor || speed2 < (double)(CacheSpeed[j] * foleySynthModel2Config2.FloorPrecent))
			{
				AudioController.Instance.PostEventByComponent(foleySynthModel2Config2.FloorEvent, UeAkComp, (PlayResult)null, (Action)null, (int?)null, (FOnAkPostEventCallback)null, true);
				if (IsDebug)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("Model", GetType().Name);
					buffer2[1] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
					buffer2[2] = ("Event", foleySynthModel2Config2.FloorEvent);
					instance2.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth][ParseBoneSpeedForAudio] Debug信息", (ReadOnlySpan<(string, object)>)buffer2);
				}
				((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel2Config2.RtpcVelDur, (float)speed2, (int)foleySynthModel2Config2.FloorInterpolation, "");
				CacheSpeed[j] = -1f;
			}
			else
			{
				((UAkGameObject)UeAkComp).SetRTPCValue(foleySynthModel2Config2.RtpcVelDur, (float)speed2, (int)foleySynthModel2Config2.CeilInterpolation, "");
			}
		}
	}
}
