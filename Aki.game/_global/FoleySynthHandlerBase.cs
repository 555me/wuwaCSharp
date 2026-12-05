using System;
using System.Collections.Generic;
using UnrealEngine;

public abstract class FoleySynthHandlerBase(CharacterActorComponent? actorComp, CharacterAkComponent? akComp, int recordCount)
{
	protected UAkComponent? UeAkComp;

	protected readonly List<List<FoleySynthRecord>> FoleySynthRecordsModel = new List<List<FoleySynthRecord>>();

	protected readonly List<FoleySynthDynamicConfig> FoleySynthModelDynamicConfigs = new List<FoleySynthDynamicConfig>();

	protected readonly List<Vector> PreModelBoneComponentLocations = new List<Vector>();

	protected int RecordIndex;

	protected int RecordTickCount;

	protected int RecordErrorFlag;

	protected readonly Vector TempVector = Vector.Create();

	protected readonly Vector TempBoneLocation = Vector.Create();

	protected bool IsActive;

	protected string SavedRecords = "";

	protected bool IsDebug;

	protected string SavedPath = "";

	protected float DebugTime;

	public CharacterActorComponent? ActorComp { get; private set; } = actorComp;

	public CharacterAkComponent? AkComp { get; private set; } = akComp;

	public int RecordCount { get; private set; } = recordCount;

	public virtual void Tick(float deltaTime)
	{
		if (IsActive)
		{
			CalCurrentFoleySynthTick(deltaTime);
		}
	}

	public void SetActive(bool active)
	{
		IsActive = active;
	}

	public virtual void Clear()
	{
		ActorComp = null;
		AkComp = null;
		UeAkComp = null;
	}

	private void CalCurrentFoleySynthTick(float deltaTime)
	{
		float num = deltaTime * 0.001f;
		if (IsDebug)
		{
			DebugTime += num;
		}
		if (RecordTickCount == 0)
		{
			PreCacheBoneLocation();
			RecordTickCount++;
			return;
		}
		CalBoneRecord(num);
		if (RecordTickCount > RecordCount + RecordErrorFlag)
		{
			OnParseBoneSpeedForAudio();
		}
		RecordTickCount++;
		if (RecordTickCount == int.MaxValue)
		{
			RecordTickCount = RecordCount;
			RecordErrorFlag = 0;
		}
	}

	protected abstract void PreCacheBoneLocation();

	protected abstract void CalBoneRecord(float deltaTime);

	protected virtual void OnParseBoneSpeedForAudio()
	{
	}

	protected (double, double) CalBoneSpeed(Vector nowLocation, Vector preLocation, float deltaTime)
	{
		TempVector.DeepCopy(nowLocation);
		TempVector.SubtractionEqual(preLocation);
		TempVector.DivisionEqual((double)deltaTime);
		double item = TempVector.Size();
		TempVector.AdditionEqual(ActorComp.ActorVelocityProxy);
		return (TempVector.Size(), item);
	}

	protected int GetPreRecordIndex(int size)
	{
		return (RecordIndex + RecordCount - size) % RecordCount;
	}

	protected FoleySynthRecord GetCurrentRecord(int configIndex)
	{
		return FoleySynthRecordsModel[RecordIndex][configIndex];
	}

	public void SetDebug(bool debug)
	{
		if (debug)
		{
			SavedPath = UKismetSystemLibrary.GetProjectDirectory() + "/Saved/FoleySynth/FoleySynthRecord_" + GetType().Name + "_" + ((UnrealUObject)ActorComp.Actor).GetName() + ".txt";
			SavedRecords = "";
			IsDebug = true;
			DebugTime = 0f;
		}
		else
		{
			SavedRecords = "";
			IsDebug = false;
		}
	}

	public void SaveDebugInfo(Nullable boneName, double speed, double acceleration, double boneSpeed)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (IsDebug)
		{
			string text = $"{(boneName.HasValue ? ((object)boneName.GetValueOrDefault()/*cast due to constrained. prefix*/).ToString() : null)},speed:{speed},acceleration:{acceleration},boneSpeed:{boneSpeed},debugTime:{DebugTime}";
			SavedRecords = SavedRecords + "\n" + text;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("Info", text);
			instance.Info((ELogModule)34, (ELogAuthor)58, "-------------Ak[FoleySynth] Debug信息", (ReadOnlySpan<(string, object)>)buffer);
		}
	}
}
public class FoleySynthHandlerBase<T>(CharacterActorComponent? actorComp, CharacterAkComponent? akComp, int recordCount) : FoleySynthHandlerBase(actorComp, akComp, recordCount) where T : FoleySynthModelConfig
{
	protected readonly List<T> FoleySynthModelConfigs = new List<T>();

	public virtual void Init(IReadOnlyList<T> configs)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		OnInit(configs);
		RecordIndex = 0;
		RecordErrorFlag = 0;
		RecordTickCount = 0;
		UeAkComp = AkComp?.GetAkComponentBySocketName(CharacterNameDefines.Instance.HIT_CASE_NAME);
		IsActive = true;
		for (int i = 0; i < RecordCount; i++)
		{
			List<FoleySynthRecord> list = new List<FoleySynthRecord>();
			for (int j = 0; j < FoleySynthModelConfigs.Count; j++)
			{
				list.Add(new FoleySynthRecord());
			}
			FoleySynthRecordsModel.Add(list);
		}
		for (int k = 0; k < FoleySynthModelConfigs.Count; k++)
		{
			PreModelBoneComponentLocations.Add(Vector.Create());
			FoleySynthModelDynamicConfigs.Add(new FoleySynthDynamicConfig());
		}
	}

	protected virtual void OnInit(IReadOnlyList<T> config)
	{
	}

	protected override void PreCacheBoneLocation()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < FoleySynthModelConfigs.Count; i++)
		{
			T val = FoleySynthModelConfigs[i];
			FTransformDouble val2 = ((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketTransform(val.BoneName.Value, (ERelativeTransformSpace)2);
			Vector val3 = PreModelBoneComponentLocations[i];
			FVectorDouble translation = val2.GetTranslation();
			val3.DeepCopy(ref translation);
		}
	}

	protected override void CalBoneRecord(float deltaTime)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		RecordIndex = (RecordIndex + 1) % RecordCount;
		int preRecordIndex = GetPreRecordIndex(1);
		for (int i = 0; i < FoleySynthModelConfigs.Count; i++)
		{
			T val = FoleySynthModelConfigs[i];
			FVectorDouble val2 = ((USceneComponent)((ACharacter)ActorComp.Actor).Mesh).D_GetSocketLocation(val.BoneName.Value);
			TempBoneLocation.DeepCopy(ref val2);
			TempBoneLocation.SubtractionEqual(ActorComp.ActorLocationProxy);
			var (num, boneSpeed) = CalBoneSpeed(TempBoneLocation, PreModelBoneComponentLocations[i], deltaTime);
			FoleySynthRecordsModel[RecordIndex][i].Speed = num;
			FoleySynthRecordsModel[RecordIndex][i].BoneSpeed = boneSpeed;
			double speed = FoleySynthRecordsModel[preRecordIndex][i].Speed;
			double acceleration = (num - speed) / (double)deltaTime;
			FoleySynthRecordsModel[RecordIndex][i].Acceleration = acceleration;
			PreModelBoneComponentLocations[i].DeepCopy(TempBoneLocation);
			if (IsDebug)
			{
				SaveDebugInfo(val.BoneName, num, acceleration, boneSpeed);
			}
		}
	}
}
