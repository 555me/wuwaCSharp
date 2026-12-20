using System;
using System.Collections.Generic;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.Render;

internal sealed class SceneCharacterWaterScreenEffect
{
	private readonly struct CenterWaterState
	{
		public bool IsValid { get; }

		public bool InWater { get; }

		public bool InAirVolume { get; }

		public double SurfaceDeltaZ { get; }

		public CenterWaterState(bool hasWaterSurface, bool inAirVolume, double surfaceDeltaZ)
		{
			IsValid = true;
			InWater = hasWaterSurface && !inAirVolume && surfaceDeltaZ >= 0.0;
			InAirVolume = inAirVolume;
			SurfaceDeltaZ = surfaceDeltaZ;
		}
	}

	private const string HUMAN_ENTER_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_Screen.DA_Fx_Group_Swim_Screen";

	private const string HUMAN_EXIT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ShuiDi_Screen.DA_Fx_Group_ShuiDi_Screen";

	private const string MECH_WATER_TAG = "角色.机甲通用.状态.水中";

	private const string MECH_ENTER_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen";

	private const string MECH_EXIT_PATH = "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen";

	private TsBaseCharacter? Owner;

	private BaseTagComponent? TagComponent;

	private CharacterActorComponent? ActorComponent;

	private bool WasMechInWater;

	private bool WasAdditionalMech;

	private CenterWaterState LastWaterState;

	private int Generation;

	private string? LastUpdateSkipReason;

	private readonly List<int> Handles = new List<int>();

	public void Update(TsBaseCharacter? owner)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		if (owner == null || !((UnrealObject)owner).IsValid() || owner != Global.BaseCharacter)
		{
			string reason;
			if (owner == null)
			{
				reason = "OwnerMissingOrInteractionDisabled";
			}
			else
			{
				reason = ((!((UnrealObject)owner).IsValid()) ? "OwnerInvalid" : "NotLocalPlayer");
			}
			LogUpdateSkipped(owner, reason);
			Reset(reason);
			return;
		}
		CharacterActorComponent characterActorComponent = owner.CharacterActorComponent;
		object obj;
		if (characterActorComponent == null)
		{
			obj = null;
		}
		else
		{
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			obj = ((entity != null) ? entity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid)
		{
			string reason2 = ((baseTagComponent == null) ? "TagComponentMissing" : "TagComponentInvalid");
			LogUpdateSkipped(owner, reason2);
			Reset(reason2);
			return;
		}
		LastUpdateSkipReason = null;
		bool flag = HasTag(baseTagComponent, "角色.机甲通用.状态.水中");
		bool flag2 = SceneCharacterInteractionState.IsAdditionalMech(baseTagComponent);
		CenterWaterState lastWaterState = ((!flag && !flag2) ? QueryCenterWaterState(characterActorComponent.ActorLocation) : default(CenterWaterState));
		if (Owner != owner || TagComponent != baseTagComponent || ActorComponent != characterActorComponent)
		{
			string text;
			if (Owner != owner)
			{
				text = "OwnerChangedOrFirstUpdate";
			}
			else
			{
				text = ((TagComponent != baseTagComponent) ? "TagComponentChanged" : "ActorComponentChanged");
			}
			Reset(text);
			Owner = owner;
			TagComponent = baseTagComponent;
			ActorComponent = characterActorComponent;
			WasMechInWater = flag;
			WasAdditionalMech = flag2;
			LastWaterState = lastWaterState;
			bool flag3 = GameplayTagDefine.EGameplayTagId.TryGetValue("角色.机甲通用.状态.水中", out var value);
			bool flag4 = GameplayTagDefine.EGameplayTagId.TryGetValue("角色.机甲通用.标记.主控机甲", out var value2);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray13<(string, object)> buffer = default;
			buffer[0] = ("Owner", owner);
			ref(string, object) reference = ref buffer[1];
			CharacterActorComponent? characterActorComponent2 = owner.CharacterActorComponent;
			reference = ("EntityId", (characterActorComponent2 == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent2).Entity?)).Id);
			buffer[2] = ("Generation", Generation);
			buffer[3] = ("Reason", text);
			buffer[4] = ("WaterStateValid", lastWaterState.IsValid);
			buffer[5] = ("InWater", lastWaterState.InWater);
			buffer[6] = ("InAirVolume", lastWaterState.InAirVolume);
			buffer[7] = ("MechInWater", flag);
			buffer[8] = ("AdditionalMech", flag2);
			buffer[9] = ("MechWaterRegistered", flag3);
			buffer[10] = ("MechWaterId", value);
			buffer[11] = ("AdditionalMechRegistered", flag4);
			buffer[12] = ("AdditionalMechId", value2);
			instance.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] SnapshotOnly", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		for (int num = Handles.Count - 1; num >= 0; num--)
		{
			if (!EffectSystem.Instance.IsValid(Handles[num]))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Owner", owner);
				buffer2[1] = ("Generation", Generation);
				buffer2[2] = ("Handle", Handles[num]);
				instance2.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] HandleExpired", (ReadOnlySpan<(string, object)>)buffer2);
				Handles.RemoveAt(num);
			}
		}
		bool wasMechInWater = WasMechInWater;
		bool wasAdditionalMech = WasAdditionalMech;
		CenterWaterState lastWaterState2 = LastWaterState;
		bool flag5 = lastWaterState2.IsValid != lastWaterState.IsValid || lastWaterState2.InWater != lastWaterState.InWater || lastWaterState2.InAirVolume != lastWaterState.InAirVolume;
		if ((wasMechInWater != flag || wasAdditionalMech != flag2) | flag5)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray16<(string, object)> buffer3 = default;
			buffer3[0] = ("Owner", owner);
			buffer3[1] = ("EntityId", ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id);
			buffer3[2] = ("Generation", Generation);
			buffer3[3] = ("Position", characterActorComponent.ActorLocation);
			buffer3[4] = ("Frame", Time.Instance.Frame);
			buffer3[5] = ("WasValid", lastWaterState2.IsValid);
			buffer3[6] = ("IsValid", lastWaterState.IsValid);
			buffer3[7] = ("WasInWater", lastWaterState2.InWater);
			buffer3[8] = ("InWater", lastWaterState.InWater);
			buffer3[9] = ("WasInAirVolume", lastWaterState2.InAirVolume);
			buffer3[10] = ("InAirVolume", lastWaterState.InAirVolume);
			buffer3[11] = ("SurfaceDeltaZ", lastWaterState.SurfaceDeltaZ);
			buffer3[12] = ("WasMechInWater", wasMechInWater);
			buffer3[13] = ("MechInWater", flag);
			buffer3[14] = ("WasAdditionalMech", wasAdditionalMech);
			buffer3[15] = ("AdditionalMech", flag2);
			instance3.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] CenterWaterStateChanged", (ReadOnlySpan<(string, object)>)buffer3);
		}
		WasMechInWater = flag;
		WasAdditionalMech = flag2;
		LastWaterState = lastWaterState;
		if (wasMechInWater != flag)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("Owner", owner);
			buffer4[1] = ("Generation", Generation);
			instance4.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] MechWaterEdge", (ReadOnlySpan<(string, object)>)buffer4);
			SpawnScreenEffect(owner, flag ? "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_RuShui_Screen" : "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen.DA_Fx_Group_JiJia_ShuiDi_ChuShui_Screen", flag ? "MechEnterWater" : "MechExitWater");
		}
		else if (flag5 && !wasMechInWater && !flag && !wasAdditionalMech && !flag2 && lastWaterState2.IsValid && lastWaterState.IsValid)
		{
			if (lastWaterState2.InWater && lastWaterState.InAirVolume)
			{
				SpawnScreenEffect(owner, "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_ShuiDi_Screen.DA_Fx_Group_ShuiDi_Screen", "EnterAirPocket_ExitWater");
			}
			else if (lastWaterState2.InAirVolume && lastWaterState.InWater)
			{
				SpawnScreenEffect(owner, "/Game/Aki/Effect/EffectGroup/Common/DA_Fx_Group_Swim_Screen.DA_Fx_Group_Swim_Screen", "LeaveAirPocket_EnterWater");
			}
		}
	}

	private static CenterWaterState QueryCenterWaterState(FVectorDouble location)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!double.IsFinite(location.X) || !double.IsFinite(location.Y) || !double.IsFinite(location.Z))
		{
			return default;
		}
		bool hasWaterSurface = WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(in location, out var surfaceDeltaZ, out var _, out var inAirVolume);
		if (!double.IsFinite(surfaceDeltaZ))
		{
			return default;
		}
		return new CenterWaterState(hasWaterSurface, inAirVolume, surfaceDeltaZ);
	}

	private void LogUpdateSkipped(TsBaseCharacter? owner, string reason)
	{
		if (!(LastUpdateSkipReason == reason))
		{
			LastUpdateSkipReason = reason;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Owner", owner);
			buffer[1] = ("Generation", Generation);
			buffer[2] = ("Reason", reason);
			instance.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] UpdateSkipped", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static bool HasTag(BaseTagComponent tagComponent, string tagName)
	{
		if (GameplayTagDefine.EGameplayTagId.TryGetValue(tagName, out var value))
		{
			return tagComponent.HasTag(value);
		}
		return false;
	}

	private void SpawnScreenEffect(TsBaseCharacter owner, string effectPath, string reason)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		int generation = Generation;
		CharacterActorComponent? characterActorComponent = owner.CharacterActorComponent;
		int? entityId = ((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("Owner", owner);
		buffer[1] = ("EntityId", entityId);
		buffer[2] = ("Generation", generation);
		buffer[3] = ("Reason", reason);
		buffer[4] = ("Path", effectPath);
		instance.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] SpawnRequest", (ReadOnlySpan<(string, object)>)buffer);
		int num = EffectSystem.Instance.SpawnUnloopedEffect((UObject?)(object)owner, new Nullable(((AActor)owner).D_GetTransform()), effectPath, "[SceneCharacterWaterScreenEffect.SpawnScreenEffect]", new EffectContext(entityId, (UObject?)(object)owner), EEffectType.Fight, null, (ELoadEffectResult result, int effectId) =>
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer4 = default;
			buffer4[0] = ("EntityId", entityId);
			buffer4[1] = ("Generation", generation);
			buffer4[2] = ("CurrentGeneration", Generation);
			buffer4[3] = ("Handle", effectId);
			buffer4[4] = ("Result", result);
			buffer4[5] = ("Reason", reason);
			buffer4[6] = ("Path", effectPath);
			instance4.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] LoadResult", (ReadOnlySpan<(string, object)>)buffer4);
		}, (int effectId) =>
		{
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			if (generation == Generation && Owner == owner && ((UnrealObject)owner).IsValid() && owner == Global.BaseCharacter)
			{
				BaseTagComponent? tagComponent = TagComponent;
				if (tagComponent != null && ((EntityComponent)tagComponent).Valid)
				{
					OneOf<KuroEffectActorHandle, AActor> effectActor = EffectSystem.Instance.GetEffectActor(effectId);
					if (effectActor.HasValue)
					{
						effectActor.K2_AttachToActor((AActor?)(object)owner, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
					}
					Log instance4 = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer4 = default;
					buffer4[0] = ("EntityId", entityId);
					buffer4[1] = ("Generation", generation);
					buffer4[2] = ("Handle", effectId);
					buffer4[3] = ("EffectActorFound", effectActor.HasValue);
					buffer4[4] = ("Reason", reason);
					buffer4[5] = ("Path", effectPath);
					instance4.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] BeforePlayAccepted", (ReadOnlySpan<(string, object)>)buffer4);
					return;
				}
			}
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray10<(string, object)> buffer5 = default;
			buffer5[0] = ("EntityId", entityId);
			buffer5[1] = ("Generation", generation);
			buffer5[2] = ("CurrentGeneration", Generation);
			buffer5[3] = ("Handle", effectId);
			buffer5[4] = ("OwnerMatches", Owner == owner);
			buffer5[5] = ("OwnerValid", ((UnrealObject)owner).IsValid());
			buffer5[6] = ("IsLocalPlayer", owner == Global.BaseCharacter);
			ref(string, object) reference = ref buffer5[7];
			BaseTagComponent? tagComponent2 = TagComponent;
			reference = ("TagComponentValid", tagComponent2 != null && ((EntityComponent)tagComponent2).Valid);
			buffer5[8] = ("Reason", reason);
			buffer5[9] = ("Path", effectPath);
			instance5.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] BeforePlayRejected", (ReadOnlySpan<(string, object)>)buffer5);
			EffectSystem.Instance.StopEffectById(effectId, "[SceneCharacterWaterScreenEffect.StaleEffect]", immediately: true);
		}, prepare: false, forceCreateActor: true);
		bool flag = EffectSystem.Instance.IsValid(num);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
		buffer2[0] = ("EntityId", entityId);
		buffer2[1] = ("Generation", generation);
		buffer2[2] = ("CurrentGeneration", Generation);
		buffer2[3] = ("Handle", num);
		buffer2[4] = ("ValidHandle", flag);
		buffer2[5] = ("Reason", reason);
		buffer2[6] = ("Path", effectPath);
		instance2.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] SpawnReturned", (ReadOnlySpan<(string, object)>)buffer2);
		if (flag)
		{
			if (generation == Generation)
			{
				Handles.Add(num);
				return;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", entityId);
			buffer3[1] = ("Generation", generation);
			buffer3[2] = ("CurrentGeneration", Generation);
			buffer3[3] = ("Handle", num);
			buffer3[4] = ("Reason", "GenerationChangedDuringSpawn");
			instance3.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] SpawnStopped", (ReadOnlySpan<(string, object)>)buffer3);
			EffectSystem.Instance.StopEffectById(num, "[SceneCharacterWaterScreenEffect.StaleSpawn]", immediately: true);
		}
	}

	public void Reset()
	{
		Reset("ExternalReset");
	}

	private void Reset(string reason)
	{
		if (Owner != null || TagComponent != null || Handles.Count != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray8<(string, object)> buffer = default;
			buffer[0] = ("Owner", Owner);
			buffer[1] = ("Generation", Generation);
			buffer[2] = ("Reason", reason);
			buffer[3] = ("TrackedHandles", Handles.Count);
			buffer[4] = ("InWater", LastWaterState.InWater);
			buffer[5] = ("InAirVolume", LastWaterState.InAirVolume);
			buffer[6] = ("MechInWater", WasMechInWater);
			buffer[7] = ("AdditionalMech", WasAdditionalMech);
			instance.Info((ELogModule)79, (ELogAuthor)84, "[WaterScreenDebug] Reset", (ReadOnlySpan<(string, object)>)buffer);
		}
		Generation++;
		foreach (int handle in Handles)
		{
			if (EffectSystem.Instance.IsValid(handle))
			{
				EffectSystem.Instance.StopEffectById(handle, "[SceneCharacterWaterScreenEffect.Reset]", immediately: true);
			}
		}
		Handles.Clear();
		Owner = null;
		TagComponent = null;
		ActorComponent = null;
		WasMechInWater = false;
		WasAdditionalMech = false;
		LastWaterState = default;
	}
}
