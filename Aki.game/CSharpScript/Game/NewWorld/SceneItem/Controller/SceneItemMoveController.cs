using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Controller;

[Controller(0)]
public class SceneItemMoveController : ControllerBase
{
	private class MoveParam
	{
		public List<IVector> Points = new List<IVector>();

		public bool IsLoop;

		public ISceneItemMoveMotionType? MoveMotion;

		public float? StopTime;

		public float? Acceleration;

		public float? MaxSpeed;
	}

	private readonly Dictionary<Entity, MoveParam> MoveParams = new Dictionary<Entity, MoveParam>();

	private static SceneItemMoveController? _Instance;

	public static SceneItemMoveController Instance => _Instance;

	public void AddSceneItemMove(Entity entity, List<IVector> points, bool isLoop, ISceneItemMoveMotionType moveMotion, float? stopTime = null)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Invalid comparison between Unknown and I4
		MoveParam moveParam = new MoveParam
		{
			Points = points,
			IsLoop = isLoop,
			MoveMotion = moveMotion,
			StopTime = stopTime
		};
		float? acceleration;
		if ((int)moveMotion.Type != 1)
		{
			acceleration = -1f;
		}
		else
		{
			ISceneItemMoveMotionType obj = ((moveMotion is IVariableMotion) ? moveMotion : null);
			acceleration = ((obj != null) ? new float?(((IVariableMotion)obj).Acceleration) : ((float?)null));
		}
		moveParam.Acceleration = acceleration;
		float? maxSpeed;
		if ((int)moveMotion.Type != 1)
		{
			maxSpeed = -1f;
		}
		else
		{
			ISceneItemMoveMotionType obj2 = ((moveMotion is IVariableMotion) ? moveMotion : null);
			maxSpeed = ((obj2 != null) ? new float?(((IVariableMotion)obj2).MaxSpeed) : ((float?)null));
		}
		moveParam.MaxSpeed = maxSpeed;
		MoveParam moveParam2 = moveParam;
		MoveParams[entity] = moveParam2;
		if (!EventSystem.Instance.HasWithTarget<Entity>(entity, EEventName.OnSceneItemMoveBroken, OnStopCallback))
		{
			EventSystem.Instance.AddWithTarget<Entity>(entity, EEventName.OnSceneItemMoveBroken, OnStopCallback);
		}
		int num = -1;
		if ((int)moveMotion.Type != 1)
		{
			Vector actorLocationProxy = entity.GetComponent<BaseActorComponent>().ActorLocationProxy;
			Vector val = Vector.Create(((IVector2D)points[points.Count - 1]).X, ((IVector2D)points[points.Count - 1]).Y, points[points.Count - 1].Z);
			if (Vector.Distance(actorLocationProxy, val) < 1E-08)
			{
				if (moveParam2.IsLoop)
				{
					MoveToStartPoint(entity);
				}
				return;
			}
			Vector val2 = Vector.Create(((IVector2D)points[points.Count - 1]).X, ((IVector2D)points[points.Count - 1]).Y, points[points.Count - 1].Z);
			val2.SubtractionEqual(Vector.Create(((IVector2D)points[0]).X, ((IVector2D)points[0]).Y, points[0].Z));
			val2.Normalize(9.99999993922529E-09);
			for (int i = 1; i < points.Count; i++)
			{
				Vector val3 = Vector.Create(((IVector2D)points[i]).X, ((IVector2D)points[i]).Y, points[i].Z);
				val3.SubtractionEqual(actorLocationProxy);
				val3.Normalize(9.99999993922529E-09);
				if (val3.DotProduct(val2) > 0.0)
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				return;
			}
		}
		else
		{
			num = 0;
		}
		MoveToEndPoint(entity, num);
	}

	private void MoveToStartPoint(Entity entity, int spliceNum = 1)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (!MoveParams.TryGetValue(entity, out MoveParam value))
		{
			return;
		}
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component == null)
		{
			return;
		}
		List<IVector> list = new List<IVector>(value.Points);
		list.Reverse();
		if (spliceNum > 0 && spliceNum <= list.Count)
		{
			list.RemoveRange(0, spliceNum);
		}
		ISceneItemMoveMotionType? moveMotion = value.MoveMotion;
		if (moveMotion != null && (int)moveMotion.Type == 1)
		{
			foreach (IVector item in list)
			{
				Vector targetPosData = Vector.Create(((IVector2D)item).X, ((IVector2D)item).Y, item.Z);
				float valueOrDefault = value.StopTime.GetValueOrDefault();
				ISceneItemMoveMotionType? moveMotion2 = value.MoveMotion;
				ISceneItemMoveMotionType? obj = ((moveMotion2 is IVariableMotion) ? moveMotion2 : null);
				float maxSpeed = ((obj != null) ? ((IVariableMotion)obj).MaxSpeed : (-1f));
				ISceneItemMoveMotionType? moveMotion3 = value.MoveMotion;
				ISceneItemMoveMotionType? obj2 = ((moveMotion3 is IVariableMotion) ? moveMotion3 : null);
				component.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)targetPosData, -1f, valueOrDefault, maxSpeed, (obj2 != null) ? ((IVariableMotion)obj2).Acceleration : (-1f)));
			}
		}
		else
		{
			foreach (IVector item2 in list)
			{
				Vector targetPosData2 = Vector.Create(((IVector2D)item2).X, ((IVector2D)item2).Y, item2.Z);
				ISceneItemMoveMotionType? moveMotion4 = value.MoveMotion;
				ISceneItemMoveMotionType? obj3 = ((moveMotion4 is IUniformMotion) ? moveMotion4 : null);
				component.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)targetPosData2, (obj3 != null) ? ((IUniformMotion)obj3).Time : (-1f), value.StopTime.GetValueOrDefault()));
			}
		}
		if (value.IsLoop)
		{
			component.AddStopMoveCallbackWithEntity(MoveToEndCallback);
		}
		else
		{
			component.AddStopMoveCallbackWithEntity(OnStopCallback);
		}
	}

	private void MoveToEndPoint(Entity entity, int spliceNum = 1)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		if (!MoveParams.TryGetValue(entity, out MoveParam value))
		{
			return;
		}
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component == null)
		{
			return;
		}
		List<IVector> list = new List<IVector>(value.Points);
		if (spliceNum > 0 && spliceNum <= list.Count)
		{
			list.RemoveRange(0, spliceNum);
		}
		ISceneItemMoveMotionType? moveMotion = value.MoveMotion;
		if (moveMotion != null && (int)moveMotion.Type == 1)
		{
			bool flag = spliceNum > 0;
			foreach (IVector item in list)
			{
				Vector targetPosData = Vector.Create(((IVector2D)item).X, ((IVector2D)item).Y, item.Z);
				float? num = value.StopTime;
				if (!flag)
				{
					num = 0f;
					flag = true;
				}
				float valueOrDefault = num.GetValueOrDefault();
				ISceneItemMoveMotionType? moveMotion2 = value.MoveMotion;
				ISceneItemMoveMotionType? obj = ((moveMotion2 is IVariableMotion) ? moveMotion2 : null);
				float maxSpeed = ((obj != null) ? ((IVariableMotion)obj).MaxSpeed : (-1f));
				ISceneItemMoveMotionType? moveMotion3 = value.MoveMotion;
				ISceneItemMoveMotionType? obj2 = ((moveMotion3 is IVariableMotion) ? moveMotion3 : null);
				component.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)targetPosData, -1f, valueOrDefault, maxSpeed, (obj2 != null) ? ((IVariableMotion)obj2).Acceleration : (-1f)));
			}
		}
		else
		{
			foreach (IVector item2 in list)
			{
				Vector targetPosData2 = Vector.Create(((IVector2D)item2).X, ((IVector2D)item2).Y, item2.Z);
				ISceneItemMoveMotionType? moveMotion4 = value.MoveMotion;
				ISceneItemMoveMotionType? obj3 = ((moveMotion4 is IUniformMotion) ? moveMotion4 : null);
				component.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)targetPosData2, (obj3 != null) ? ((IUniformMotion)obj3).Time : (-1f), value.StopTime.GetValueOrDefault()));
			}
		}
		if (value.IsLoop)
		{
			component.AddStopMoveCallbackWithEntity(MoveToStartCallback);
		}
		else
		{
			component.AddStopMoveCallbackWithEntity(OnStopCallback);
		}
	}

	private void MoveToStartCallback(Entity entity)
	{
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component != null)
		{
			component.RemoveStopMoveCallbackWithEntity(MoveToStartCallback);
			Log.Instance.Info((ELogModule)10, (ELogAuthor)32, "[LevelEventSceneItemMove] MoveToStartCallback", default(ReadOnlySpan<(string, object)>));
			MoveToStartPoint(entity);
		}
	}

	private void MoveToEndCallback(Entity entity)
	{
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component != null)
		{
			component.RemoveStopMoveCallbackWithEntity(MoveToEndCallback);
			Log.Instance.Info((ELogModule)10, (ELogAuthor)32, "[LevelEventSceneItemMove] MoveToEndCallback", default(ReadOnlySpan<(string, object)>));
			MoveToEndPoint(entity);
		}
	}

	public void OnStopCallback(Entity entity)
	{
		SceneItemMoveComponent component = entity.GetComponent<SceneItemMoveComponent>();
		if (component != null)
		{
			component.RemoveStopMoveCallbackWithEntity(OnStopCallback);
			if (EventSystem.Instance.HasWithTarget<Entity>(entity, EEventName.OnSceneItemMoveBroken, OnStopCallback))
			{
				EventSystem.Instance.RemoveWithTarget<Entity>(entity, EEventName.OnSceneItemMoveBroken, OnStopCallback);
			}
			MoveParams.Remove(entity);
		}
	}

	public static SceneItemMoveController GetOrCreateInstance()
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
		_Instance = new SceneItemMoveController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SceneItemMoveController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
