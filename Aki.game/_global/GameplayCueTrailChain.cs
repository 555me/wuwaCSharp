using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class GameplayCueTrailChain : GameplayCueEffect, IStaticVariableResetter
{
	private const string SKELETAL_MESH_PARAM = "Sketel";

	private const string COLLISION_POS_PARAM = "CollisionPos";

	private const string FLOWER_COUNT_PREFIX = "FlowerCount";

	private const string NUM_CHAIN_PREFIX = "Numchain";

	private const string NUM_CHAIN_FLOWERS_PREFIX = "NumchainFlowers";

	private const string DEFAULT_NUM_BONES_PARAM = "01_Bone.NumBones";

	private const string NUM_BONES_PARAM_KEY = "NumBonesParam";

	private const string NUM_BONES_KEY = "NumBones";

	private const int TOTAL_CAPACITY_LIMIT = 100;

	private const float TEST_AUTO_SPAWN_INTERVAL = 5000f;

	private const float TEST_AUTO_SPAWN_RADIUS = 200f;

	private const float TEST_AUTO_SPAWN_HEIGHT = 100f;

	private const float TEST_AUTO_SPAWN_ANGLE_STEP = 60f;

	private static bool DebugLogEnable;

	private readonly List<int> FlowerCounts = new List<int>();

	private readonly List<int> MaxFlowerCounts = new List<int>();

	private readonly List<int> NumChains = new List<int>();

	private readonly List<int> NumChainFlowers = new List<int>();

	private readonly List<FName> FlowerCountParams = new List<FName>();

	private readonly List<FName> NumChainParams = new List<FName>();

	private readonly List<FName> NumChainFlowersParams = new List<FName>();

	private string NumBonesParam = "01_Bone.NumBones";

	private int NumBones;

	private int TotalCapacity;

	private readonly List<string> ConfigParams = new List<string>();

	private readonly Queue<FVector> PendingSpawnQueue = new Queue<FVector>(4);

	private bool PendingSkeletalMeshBinding;

	private TimerHandle? TestAutoSpawnTimer;

	private float TestAutoSpawnAngle;

	private static bool TestAutoSpawnEnable;

	private static HashSet<GameplayCueTrailChain>? TestLiveInstances;

	static GameplayCueTrailChain()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool SetDebugLogEnable(bool enable)
	{
		DebugLogEnable = enable;
		return enable;
	}

	protected override void OnInit()
	{
		base.OnInit();
		PendingSkeletalMeshBinding = false;
		ParseEmitterConfig();
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		EffectSystem.Instance.DynamicRegisterSpawnCallback(EffectViewHandle, (ELoadEffectResult result, int handle) =>
		{
			if (result == ELoadEffectResult.Success && IsActive)
			{
				OnEffectReady(handle);
			}
		});
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		FlushOneSpawn();
	}

	public void SpawnFlowerAtLocation(in FVector worldPosition, int count = 1)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		int val = TotalCapacity - GetFlowerCount() - PendingSpawnQueue.Size;
		int num = Math.Min(count, val);
		if (num <= 0)
		{
			if (DebugLogEnable)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("CueId", CueConfig.Id);
				buffer[1] = ("Request", count);
				buffer[2] = ("FlowerCount", GetFlowerCount());
				buffer[3] = ("Queued", PendingSpawnQueue.Size);
				buffer[4] = ("TotalCapacity", TotalCapacity);
				instance.Info((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 达到最大数量，丢弃本次生成", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		for (int i = 0; i < num; i++)
		{
			PendingSpawnQueue.Push(worldPosition);
		}
		if (DebugLogEnable)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
			buffer2[0] = ("CueId", CueConfig.Id);
			buffer2[1] = ("Request", count);
			buffer2[2] = ("Enqueued", num);
			buffer2[3] = ("Dropped", count - num);
			buffer2[4] = ("Position", $"{worldPosition.X},{worldPosition.Y},{worldPosition.Z}");
			buffer2[5] = ("QueueSize", PendingSpawnQueue.Size);
			buffer2[6] = ("FlowerCount", GetFlowerCount());
			instance2.Info((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 入队", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public int GetFlowerCount()
	{
		int num = 0;
		int i = 0;
		for (int count = FlowerCounts.Count; i < count; i++)
		{
			num += FlowerCounts[i];
		}
		return num;
	}

	public int GetMaxFlowerCount()
	{
		return TotalCapacity;
	}

	public int GetEmitterCount()
	{
		return NumChains.Count;
	}

	private void ParseEmitterConfig()
	{
		CollectConfigParams();
		NumBonesParam = FindConfigValue("NumBonesParam") ?? "01_Bone.NumBones";
		NumBones = ParsePositiveInt("NumBones");
		if (!CollectEmitters())
		{
			ClearEmitterConfig();
		}
		else if (TotalCapacity > 100)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("EmitterCount", GetEmitterCount());
			buffer[2] = ("TotalCapacity", TotalCapacity);
			buffer[3] = ("Limit", 100);
			instance.Error((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 所有发射器总容量超出上限，配置不合法，本 Cue 不生成花瓣", (ReadOnlySpan<(string, object)>)buffer);
			ClearEmitterConfig();
		}
	}

	private bool CollectEmitters()
	{
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		int num = FindMaxEmitterIndex();
		if (num <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("ExpectKey", "Numchain1 / NumchainFlowers1");
			instance.Error((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 没有配置任何发射器，本 Cue 不生成花瓣", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		for (int i = 1; i <= num; i++)
		{
			int num2 = ParsePositiveInt($"{"Numchain"}{i}");
			int num3 = ParsePositiveInt($"{"NumchainFlowers"}{i}");
			if (num2 <= 0 || num3 <= 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("CueId", CueConfig.Id);
				buffer2[1] = ("Emitter", i);
				buffer2[2] = ("EmitterCount", num);
				buffer2[3] = ("NumChain", num2);
				buffer2[4] = ("NumChainFlowers", num3);
				instance2.Error((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 发射器序号必须从 1 连续配到最大序号，且链数与每链粒子数量成对", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
			int num4 = num2 * num3;
			int num5 = ParseNonNegativeInt($"{"FlowerCount"}{i}");
			if (num5 > num4)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer3 = default;
				buffer3[0] = ("CueId", CueConfig.Id);
				buffer3[1] = ("Emitter", i);
				buffer3[2] = ("Key", $"{"FlowerCount"}{i}");
				buffer3[3] = ("FlowerCount", num5);
				buffer3[4] = ("NumChain", num2);
				buffer3[5] = ("NumChainFlowers", num3);
				buffer3[6] = ("Capacity", num4);
				instance3.Error((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 初始花瓣数量超出该发射器容量（链数 × 每链粒子数量），本 Cue 不生成花瓣", (ReadOnlySpan<(string, object)>)buffer3);
				return false;
			}
			NumChains.Add(num2);
			NumChainFlowers.Add(num3);
			MaxFlowerCounts.Add(num4);
			FlowerCounts.Add(num5);
			NumChainParams.Add(new FName($"{"Numchain"}{i}"));
			NumChainFlowersParams.Add(new FName($"{"NumchainFlowers"}{i}"));
			FlowerCountParams.Add(new FName($"{"FlowerCount"}{i}"));
			TotalCapacity += num4;
		}
		return true;
	}

	private int FindMaxEmitterIndex()
	{
		int num = 0;
		List<string> configParams = ConfigParams;
		int i = 0;
		for (int count = configParams.Count; i < count; i++)
		{
			int num2 = ParseEmitterIndex(configParams[i]);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	private int ParseEmitterIndex(string param)
	{
		if (!param.StartsWith("Numchain"))
		{
			return 0;
		}
		int num = param.IndexOf('=');
		if (num <= "Numchain".Length)
		{
			return 0;
		}
		string text = param.Substring("Numchain".Length, num - "Numchain".Length);
		int i = 0;
		for (int length = text.Length; i < length; i++)
		{
			if (text[i] < '0' || text[i] > '9')
			{
				return 0;
			}
		}
		if (!int.TryParse(text, out var result))
		{
			return 0;
		}
		return result;
	}

	private void ClearEmitterConfig()
	{
		NumChains.Clear();
		NumChainFlowers.Clear();
		MaxFlowerCounts.Clear();
		FlowerCounts.Clear();
		NumChainParams.Clear();
		NumChainFlowersParams.Clear();
		FlowerCountParams.Clear();
		TotalCapacity = 0;
	}

	private void CollectConfigParams()
	{
		ConfigParams.Clear();
		int parametersLength = CueConfig.ParametersLength;
		for (int i = 0; i < parametersLength; i++)
		{
			ConfigParams.Add(CueConfig.Parameters(i));
		}
	}

	private string? FindConfigValue(string key)
	{
		List<string> configParams = ConfigParams;
		string text = key + "=";
		int i = 0;
		for (int count = configParams.Count; i < count; i++)
		{
			string text2 = configParams[i];
			if (text2.StartsWith(text))
			{
				return text2.Substring(text.Length);
			}
		}
		return null;
	}

	private int ParsePositiveInt(string key)
	{
		string text = FindConfigValue(key);
		if (text == null)
		{
			return 0;
		}
		if (!int.TryParse(text, out var result) || result <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("Key", key);
			buffer[2] = ("Raw", text);
			instance.Warn((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 配置项必须是正整数，按未配置处理", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return result;
	}

	private int ParseNonNegativeInt(string key)
	{
		string text = FindConfigValue(key);
		if (text == null)
		{
			return 0;
		}
		if (!int.TryParse(text, out var result) || result < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("Key", key);
			buffer[2] = ("Raw", text);
			instance.Warn((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 配置项必须是非负整数，按 0 处理", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		return result;
	}

	private int PickEmitterIndex()
	{
		int num = -1;
		int i = 0;
		for (int count = FlowerCounts.Count; i < count; i++)
		{
			if (FlowerCounts[i] < MaxFlowerCounts[i] && (num < 0 || FlowerCounts[i] < FlowerCounts[num]))
			{
				num = i;
			}
		}
		return num;
	}

	private string JoinCounts(List<int> counts)
	{
		string text = string.Empty;
		int i = 0;
		for (int count = counts.Count; i < count; i++)
		{
			text += ((i == 0) ? $"{counts[i]}" : $",{counts[i]}");
		}
		return text;
	}

	private void OnEffectReady(int handle)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(handle);
		if (!niagaraComponent.IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("BuffId", BuffId);
			instance.Warn((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 未取到 NiagaraComponent", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		PendingSkeletalMeshBinding = true;
		if (niagaraComponent.IsT2)
		{
			BindSkeletalMesh(niagaraComponent.AsT2);
			PendingSkeletalMeshBinding = false;
		}
		if (TotalCapacity > 0)
		{
			if (NumBones > 0)
			{
				niagaraComponent.SetNiagaraVariableFloat(NumBonesParam, NumBones);
			}
			int i = 0;
			for (int count = NumChains.Count; i < count; i++)
			{
				niagaraComponent.SetIntParameter(NumChainParams[i], NumChains[i]);
				niagaraComponent.SetIntParameter(NumChainFlowersParams[i], NumChainFlowers[i]);
				niagaraComponent.SetIntParameter(FlowerCountParams[i], FlowerCounts[i]);
			}
			if (DebugLogEnable)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray8<(string, object)> buffer2 = default;
				buffer2[0] = ("CueId", CueConfig.Id);
				buffer2[1] = ("EmitterCount", GetEmitterCount());
				buffer2[2] = ("NumBonesParam", NumBonesParam);
				buffer2[3] = ("NumBones", NumBones);
				buffer2[4] = ("NumChains", JoinCounts(NumChains));
				buffer2[5] = ("NumChainFlowers", JoinCounts(NumChainFlowers));
				buffer2[6] = ("Capacity", JoinCounts(MaxFlowerCounts));
				buffer2[7] = ("TotalCapacity", TotalCapacity);
				instance2.Info((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 下发发射器配置", (ReadOnlySpan<(string, object)>)buffer2);
			}
			TestLiveInstances?.Add(this);
			StartTestAutoSpawn();
		}
	}

	private void BindSkeletalMesh(UNiagaraComponent niagaraComponent)
	{
		if (TargetMesh == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("BuffId", BuffId);
			instance.Warn((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 未取到目标骨骼网格体，骨骼绑定失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetNiagaraSkeletalMeshComponentWithoutWarning(niagaraComponent, "Sketel", TargetMesh);
		}
	}

	private void FlushOneSpawn()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if (!PendingSkeletalMeshBinding && PendingSpawnQueue.Size == 0)
		{
			return;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(EffectViewHandle);
		if (!niagaraComponent.IsValid() || !niagaraComponent.IsT2)
		{
			return;
		}
		if (PendingSkeletalMeshBinding)
		{
			BindSkeletalMesh(niagaraComponent.AsT2);
			PendingSkeletalMeshBinding = false;
		}
		if (PendingSpawnQueue.Size == 0)
		{
			return;
		}
		int num = PickEmitterIndex();
		if (num < 0)
		{
			PendingSpawnQueue.Clear();
		}
		else
		{
			FVector inValue = default;
			if (!PendingSpawnQueue.TryPop(ref inValue))
			{
				return;
			}
			FlowerCounts[num]++;
			niagaraComponent.SetNiagaraVariableVec3("CollisionPos", in inValue);
			int i = 0;
			for (int count = FlowerCounts.Count; i < count; i++)
			{
				niagaraComponent.SetIntParameter(FlowerCountParams[i], FlowerCounts[i]);
			}
			if (DebugLogEnable)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("CueId", CueConfig.Id);
				buffer[1] = ("Position", $"{inValue.X},{inValue.Y},{inValue.Z}");
				buffer[2] = ("Emitter", num + 1);
				buffer[3] = ("FlowerCounts", JoinCounts(FlowerCounts));
				buffer[4] = ("Capacity", JoinCounts(MaxFlowerCounts));
				buffer[5] = ("QueueRemain", PendingSpawnQueue.Size);
				instance.Info((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 出队并下发", (ReadOnlySpan<(string, object)>)buffer);
				if (GetFlowerCount() >= TotalCapacity)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("CueId", CueConfig.Id);
					buffer2[1] = ("FlowerCounts", JoinCounts(FlowerCounts));
					buffer2[2] = ("TotalCapacity", TotalCapacity);
					instance2.Info((ELogModule)35, (ELogAuthor)58, "[GameplayCueTrailChain] 所有发射器已全部收满", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
		}
	}

	protected override void OnDestroy()
	{
		TestLiveInstances?.Remove(this);
		StopTestAutoSpawn();
		PendingSkeletalMeshBinding = false;
		int i = 0;
		for (int count = FlowerCounts.Count; i < count; i++)
		{
			FlowerCounts[i] = 0;
		}
		PendingSpawnQueue.Clear();
		base.OnDestroy();
	}

	public static void CreateStaticDefaultValue()
	{
		DebugLogEnable = false;
		TestAutoSpawnEnable = false;
		TestLiveInstances = new HashSet<GameplayCueTrailChain>();
	}

	public static void ResetStaticDefaultValue()
	{
		DebugLogEnable = false;
		TestAutoSpawnEnable = false;
		TestLiveInstances = null;
	}

	public static int SetTestAutoSpawnEnable(bool enable)
	{
		TestAutoSpawnEnable = enable;
		if (TestLiveInstances == null)
		{
			return 0;
		}
		foreach (GameplayCueTrailChain testLiveInstance in TestLiveInstances)
		{
			if (enable)
			{
				testLiveInstance.StartTestAutoSpawn();
			}
			else
			{
				testLiveInstance.StopTestAutoSpawn();
			}
		}
		return TestLiveInstances.Count;
	}

	private void StartTestAutoSpawn()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (TestAutoSpawnEnable && TestAutoSpawnTimer == null)
		{
			TestAutoSpawnTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				TestSpawnFlowerAroundActor();
			}), 5000f, 1f, (Stat)null, "[GameplayCueTrailChain.TestAutoSpawn]", true);
		}
	}

	private void StopTestAutoSpawn()
	{
		if (TestAutoSpawnTimer != null)
		{
			TestAutoSpawnTimer.Remove();
			TestAutoSpawnTimer = null;
			TestAutoSpawnAngle = 0f;
		}
	}

	private void TestSpawnFlowerAroundActor()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActive || !((UnrealObject)ActorInternal).IsValid())
		{
			StopTestAutoSpawn();
			return;
		}
		TestAutoSpawnAngle = (TestAutoSpawnAngle + 60f) % 360f;
		float num = TestAutoSpawnAngle * ((float)Math.PI / 180f);
		FVectorDouble val = ((AActor)ActorInternal).D_K2_GetActorLocation();
		SpawnFlowerAtLocation(new FVector((float)(val.X + 200.0 * Math.Cos(num)), (float)(val.Y + 200.0 * Math.Sin(num)), (float)(val.Z + 100.0)));
	}
}
