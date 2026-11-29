using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Framework;
using UnrealEngine;

[TickController(0)]
public class FreezeOnSightController : ControllerBase
{
	private const int FREEZE_ON_SIGHT_MONSTER_TEMPLATE_ID = 947850000;

	private const int SCENE_EFFECT_BUFF_ID = 640031030;

	private const string START_HEART_BEAT_AUDIO_EVENT = "play_gp_woodman_heartbeat_loop";

	private const string STOP_HEART_BEAT_AUDIO_EVENT = "stop_gp_woodman_heartbeat_loop";

	private const string HERAT_BEAT_DISTANCE_RTPC_EVENT = "woodman_heartbeat";

	private const string HERAT_BEAT_BLOCK_RTPC_EVENT = "woodman_block";

	private const string HERAT_BEAT_AZIMUTH_RTPC_EVENT = "woodman_azimuth";

	private const float MAX_DISTANCE_RTPC_VALUE = 1500f;

	private const float MAX_DISTANCE_ADD_BUFF = 500f;

	private float? SearchRange;

	private float? AddBuffDist;

	private readonly List<EntityHandle> QueryMonsterResultCache = new List<EntityHandle>();

	private double LastDistance = 3.402823466E+38;

	private UTraceLineElement? TraceElement;

	private Vector TmpToMonsterDir = Vector.Create();

	private static FreezeOnSightController? _Instance;

	public static FreezeOnSightController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		((ControllerBase)this).InitTickOptimize(-1, 1);
		Nullable config = ConfigGlobalConfigFromCsvByName.GetConfig("FreezeOnSight.SearchRange", true);
		GlobalConfigFromCsv value;
		if (config.HasValue)
		{
			value = config.Value;
			if (float.TryParse(value.Value, out var result))
			{
				SearchRange = result;
			}
		}
		Nullable config2 = ConfigGlobalConfigFromCsvByName.GetConfig("FreezeOnSight.AddBuffDist", true);
		if (config2.HasValue)
		{
			value = config2.Value;
			if (float.TryParse(value.Value, out var result2))
			{
				AddBuffDist = result2;
			}
		}
		((ControllerBase)this).PauseTick();
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		if (!SearchRange.HasValue)
		{
			return;
		}
		QueryMonsterResultCache.Clear();
		CreatureModel.Instance.GetEntitiesInRange(SearchRange.Value, (EEntityTypeQuery)64, QueryMonsterResultCache);
		double num = 3.402823466E+38;
		bool flag = false;
		float viewAngleDeg = 0f;
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)32, "[FreezeOnSightController] 玩家不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return;
		}
		Vector val = new Vector();
		val.DeepCopy(component.ActorLocationProxy);
		foreach (EntityHandle item in QueryMonsterResultCache)
		{
			WorldEntity entity = item.Entity;
			if (entity == null)
			{
				continue;
			}
			CreatureDataComponent component2 = ((Entity)entity).GetComponent<CreatureDataComponent>();
			if (component2 == null || component2.GetTemplateId() != 947850000)
			{
				continue;
			}
			BaseTagComponent component3 = ((Entity)entity).GetComponent<BaseTagComponent>();
			if (component3 == null || !component3.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
			{
				continue;
			}
			CharacterActorComponent component4 = ((Entity)entity).GetComponent<CharacterActorComponent>();
			if (component4 == null)
			{
				continue;
			}
			Vector val2 = new Vector();
			val2.DeepCopy(component4.ActorLocationProxy);
			double num2 = Vector.Distance(val, val2);
			if (num2 < num)
			{
				num = num2;
				flag = IsBlock(component4, component);
				if (!flag)
				{
					viewAngleDeg = GetPlayerToMonsterViewAngleDeg(component, component4);
				}
			}
		}
		bool flag2 = HasTarget(num);
		bool flag3 = HasTarget(LastDistance);
		if ((flag2 != flag3) | flag2)
		{
			ProcessAudioEvent(flag2, flag3, flag, num, viewAngleDeg);
		}
		LastDistance = num;
	}

	private bool HasTarget(double dist)
	{
		return dist != 3.402823466E+38;
	}

	private void ProcessAudioEvent(bool hasTarget, bool lastHasTarget, bool isBlock, double distance, float viewAngleDeg)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity != null)
		{
			BaseBuffComponent component = ((Entity)worldEntity).GetComponent<BaseBuffComponent>();
			float num = AddBuffDist ?? 500f;
			if (hasTarget && distance < (double)num)
			{
				if (!component.HasBuff(640031030L))
				{
					Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "[FreezeOnSightController] 发现目标", default(ReadOnlySpan<(string, object)>));
					component?.AddBuff(640031030L, new AddBuffParam
					{
						InstigatorId = component.CreatureDataId,
						Reason = "ActorAssistant.ControlBindingEntity"
					});
				}
			}
			else if (component.HasBuff(640031030L))
			{
				Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "[FreezeOnSightController] 失去目标", default(ReadOnlySpan<(string, object)>));
				component?.RemoveBuff(640031030L, -1, "ActorAssistant.ControlBindingEntity");
			}
		}
		if (hasTarget)
		{
			AudioSystem.Instance.SetRtpcValue("woodman_heartbeat", (float)Math.Min(distance, 1500.0), (Nullable)null);
			AudioSystem.Instance.SetRtpcValue("woodman_block", (float)(isBlock ? 1 : 0), (Nullable)null);
			AudioSystem.Instance.SetRtpcValue("woodman_azimuth", viewAngleDeg, (Nullable)null);
		}
		else
		{
			AudioSystem.Instance.SetRtpcValue("woodman_heartbeat", 1500f, (Nullable)null);
			AudioSystem.Instance.SetRtpcValue("woodman_block", 0f, (Nullable)null);
			AudioSystem.Instance.SetRtpcValue("woodman_azimuth", 0f, (Nullable)null);
		}
	}

	private float GetPlayerToMonsterViewAngleDeg(CharacterActorComponent playerActorComponent, CharacterActorComponent monsterActorComponent)
	{
		Vector val = Vector.Create((IVector)(object)playerActorComponent.ActorLocationProxy);
		Vector.Create((IVector)(object)monsterActorComponent.ActorLocationProxy).Subtraction(val, TmpToMonsterDir);
		TmpToMonsterDir.Z = 0.0;
		if (TmpToMonsterDir.Size() < 0.0001)
		{
			return 0f;
		}
		TmpToMonsterDir.Normalize(9.99999993922529E-09);
		float num = (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpToMonsterDir);
		float yaw = playerActorComponent.ActorRotationProxy.Yaw;
		return MathUtils.Instance.WrapAngle(num - yaw);
	}

	public void OpenFreezeOnSightGameplay()
	{
		((ControllerBase)this).ResumeTick();
		AudioSystem.Instance.PostEvent("play_gp_woodman_heartbeat_loop");
		Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "开启木头人玩法", default(ReadOnlySpan<(string, object)>));
	}

	public void CloseFreezeOnSightGameplay()
	{
		((ControllerBase)this).PauseTick();
		AudioSystem.Instance.PostEvent("stop_gp_woodman_heartbeat_loop");
		Log.Instance.Info((ELogModule)83, (ELogAuthor)32, "关闭木头人玩法", default(ReadOnlySpan<(string, object)>));
	}

	public bool IsBlock(CharacterActorComponent monsterActorComponent, CharacterActorComponent playerActorComponent)
	{
		Vector val = Vector.Create((IVector)(object)monsterActorComponent.ActorLocationProxy);
		float halfHeight = monsterActorComponent.HalfHeight;
		val.Z += (double)halfHeight;
		Vector val2 = Vector.Create((IVector)(object)playerActorComponent.ActorLocationProxy);
		float halfHeight2 = playerActorComponent.HalfHeight;
		val2.Z += (double)halfHeight2;
		UTraceLineElement traceElement = GetTraceElement();
		((UTraceBaseElement)traceElement).ActorsToIgnore.Empty(true);
		((UTraceBaseElement)traceElement).ActorsToIgnore.Add(monsterActorComponent.Owner);
		((UTraceBaseElement)traceElement).ActorsToIgnore.Add(playerActorComponent.Owner);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)traceElement, (IVector)(object)val2);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)traceElement, (IVector)(object)val);
		return TraceElementCommon.Instance.LineTrace(traceElement, "FreezeOnSightController.IsBlock");
	}

	private UTraceLineElement GetTraceElement()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement != null)
		{
			return TraceElement;
		}
		TraceElement = new UTraceLineElement();
		((UTraceBaseElement)TraceElement).bTraceComplex = true;
		((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
		((UTraceBaseElement)TraceElement).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)GlobalData.World;
		return TraceElement;
	}

	public static FreezeOnSightController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new FreezeOnSightController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FreezeOnSightController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
