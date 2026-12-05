using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemMovementSyncComponent : BaseMovementSyncComponent
{
	public delegate void TStateEventCallback(TBlackboardValue? value, bool fromRemote, string reason);

	public struct TBlackboardValue
	{
		public enum EBlackboardValueType
		{
			None,
			Int,
			IntArray,
			Float,
			FloatArray,
			Long,
			LongArray,
			Rotator,
			RotatorArray,
			String,
			StringArray,
			Vector,
			VectorArray,
			Bool
		}

		private int IntValueInternal = 0;

		private int[]? IntArrayValueInternal = null;

		private float FloatValueInternal = 0f;

		private float[]? FloatArrayValueInternal = null;

		private long LongValueInternal = 0L;

		private long[]? LongArrayValueInternal = null;

		private Rotator? RotatorValueInternal = null;

		private Rotator[]? RotatorArrayValueInternal = null;

		private string? StringValueInternal = null;

		private string[]? StringArrayValueInternal = null;

		private Vector? VectorValueInternal = null;

		private Vector[]? VectorArrayValueInternal = null;

		private bool BoolValueInternal = false;

		public EBlackboardValueType ValueType { get; private set; } = EBlackboardValueType.None;

		public int IntValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Int)
				{
					return IntValueInternal;
				}
				throw new InvalidOperationException($"Value is not Int, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Int;
				IntValueInternal = value;
			}
		}

		public int[] IntArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.IntArray)
				{
					return IntArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not IntArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.IntArray;
				IntArrayValueInternal = value;
			}
		}

		public float FloatValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Float)
				{
					return FloatValueInternal;
				}
				throw new InvalidOperationException($"Value is not Float, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Float;
				FloatValueInternal = value;
			}
		}

		public float[] FloatArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.FloatArray)
				{
					return FloatArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not FloatArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.FloatArray;
				FloatArrayValueInternal = value;
			}
		}

		public long LongValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Long)
				{
					return LongValueInternal;
				}
				throw new InvalidOperationException($"Value is not Long, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Long;
				LongValueInternal = value;
			}
		}

		public long[] LongArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.LongArray)
				{
					return LongArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not LongArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.LongArray;
				LongArrayValueInternal = value;
			}
		}

		public Rotator RotatorValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Rotator)
				{
					return RotatorValueInternal;
				}
				throw new InvalidOperationException($"Value is not Rotator, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Rotator;
				RotatorValueInternal = value;
			}
		}

		public Rotator[] RotatorArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.RotatorArray)
				{
					return RotatorArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not RotatorArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.RotatorArray;
				RotatorArrayValueInternal = value;
			}
		}

		public string StringValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.String)
				{
					return StringValueInternal;
				}
				throw new InvalidOperationException($"Value is not String, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.String;
				StringValueInternal = value;
			}
		}

		public string[] StringArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.StringArray)
				{
					return StringArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not StringArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.StringArray;
				StringArrayValueInternal = value;
			}
		}

		public Vector VectorValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Vector)
				{
					return VectorValueInternal;
				}
				throw new InvalidOperationException($"Value is not Vector, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Vector;
				VectorValueInternal = value;
			}
		}

		public Vector[] VectorArrayValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.VectorArray)
				{
					return VectorArrayValueInternal;
				}
				throw new InvalidOperationException($"Value is not VectorArray, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.VectorArray;
				VectorArrayValueInternal = value;
			}
		}

		public bool BoolValue
		{
			get
			{
				if (ValueType == EBlackboardValueType.Bool)
				{
					return BoolValueInternal;
				}
				throw new InvalidOperationException($"Value is not Bool, current is {ValueType}");
			}
			set
			{
				ValueType = EBlackboardValueType.Bool;
				BoolValueInternal = value;
			}
		}

		public TBlackboardValue()
		{
		}

		public static implicit operator TBlackboardValue(int value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.IntValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(int[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.IntArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(float value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.FloatValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(float[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.FloatArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(long value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.LongValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(long[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.LongArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(Rotator value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.RotatorValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(Rotator[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.RotatorArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(string value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.StringValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(string[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.StringArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(Vector value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.VectorValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(Vector[] value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.VectorArrayValue = value;
			return result;
		}

		public static implicit operator TBlackboardValue(bool value)
		{
			TBlackboardValue result = new TBlackboardValue();
			result.BoolValue = value;
			return result;
		}
	}

	private const int INVALID_ID = 0;

	private int MoveAutonomousId;

	private readonly Dictionary<SceneItemBBKey, TBlackboardValue?> Blackboards = new Dictionary<SceneItemBBKey, TBlackboardValue?>();

	private readonly Event<SceneItemBBKey, Action<TBlackboardValue?, bool, string>> StateEvents = new Event<SceneItemBBKey, Action<TBlackboardValue?, bool, string>>();

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		((EntityComponent)this).OnInitData(args);
		CreateEntityData p = args.GetP1<CreateEntityData>();
		object obj;
		if (p == null)
		{
			obj = null;
		}
		else
		{
			Dictionary<string, EntityComponentPb> componentDataMap = p.ComponentDataMap;
			if (componentDataMap == null)
			{
				obj = null;
			}
			else
			{
				EntityComponentPb? valueOrDefault = componentDataMap.GetValueOrDefault("SceneItemComponentPb");
				obj = ((valueOrDefault != null) ? valueOrDefault.SceneItemComponentPb : null);
			}
		}
		SceneItemComponentPb val = (SceneItemComponentPb)obj;
		if (val != null)
		{
			ModifyBlackboardFromRemote((IList<SceneItemBlackboardParam>)val.BlackBoards);
		}
		return true;
	}

	protected override bool OnStart()
	{
		base.OnStart();
		SetAutonomousId(CreatureDataComp?.AutonomousId ?? 0);
		CreatureDataComponent? creatureDataComp = CreatureDataComp;
		object obj;
		if (creatureDataComp == null)
		{
			obj = null;
		}
		else
		{
			Dictionary<string, EntityComponentPb> componentDataMap = creatureDataComp.ComponentDataMap;
			if (componentDataMap == null)
			{
				obj = null;
			}
			else
			{
				EntityComponentPb? valueOrDefault = componentDataMap.GetValueOrDefault("SceneItemComponentPb");
				obj = ((valueOrDefault != null) ? valueOrDefault.SceneItemComponentPb : null);
			}
		}
		SceneItemComponentPb val = (SceneItemComponentPb)obj;
		if (val != null)
		{
			ModifyBlackboardFromRemote((IList<SceneItemBlackboardParam>)val.BlackBoards);
		}
		return true;
	}

	public void SetAutonomousId(int? playerId)
	{
		int valueOrDefault = playerId.GetValueOrDefault();
		int moveAutonomousId = MoveAutonomousId;
		MoveAutonomousId = valueOrDefault;
		bool flag = valueOrDefault != 0;
		int playerId2 = CreatureModel.Instance.GetPlayerId();
		bool flag2 = playerId2 == moveAutonomousId;
		bool flag3 = flag && playerId2 == valueOrDefault;
		ActorComp?.SetAutonomous(ActorComp.IsAutonomousProxy, flag3);
		SetEnableMovementSync(flag, "SceneItemManipulatableComponent.SetAutonomousId");
		if (flag2 != flag3)
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemSwitchMoveControl, flag3);
		}
	}

	public int GetAutonomousId()
	{
		return MoveAutonomousId;
	}

	public bool HasMoveController()
	{
		return MoveAutonomousId != 0;
	}

	public bool HasMoveAuthority()
	{
		return ActorComp?.IsMoveAutonomousProxy ?? false;
	}

	private void SetBlackboardInner(SceneItemBBKey key, TBlackboardValue? value, bool fromRemote, string? reason = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Blackboards[key] = value;
		StateEvents.Emit<TBlackboardValue?, bool, string>(key, value, fromRemote, reason ?? "");
	}

	public void ListenBlackboard(SceneItemBBKey key, Action<TBlackboardValue?, bool, string> callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		StateEvents.Add(key, callback);
	}

	public void RemoveBlackboardListener(SceneItemBBKey key, Action<TBlackboardValue?, bool, string> callback)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		StateEvents.Remove(key, callback);
	}

	public void ModifyBlackboardFromRemote(IList<SceneItemBlackboardParam> blackboards, bool isFullUpdate = false)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected I4, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		if (isFullUpdate)
		{
			foreach (SceneItemBBKey item in new List<SceneItemBBKey>(Blackboards.Keys))
			{
				SetBlackboardInner(item, null, fromRemote: true, "ModifyStateFromRemote");
			}
			Blackboards.Clear();
			return;
		}
		foreach (SceneItemBlackboardParam blackboard in blackboards)
		{
			ValueOneofCase valueCase = blackboard.ValueCase;
			SceneItemBBKey key = blackboard.Key;
			TBlackboardValue? value = null;
			switch (valueCase - 3)
			{
			case 0:
				value = blackboard.IntValue;
				break;
			case 4:
				value = blackboard.BooleanValue;
				break;
			case 7:
				value = blackboard.FloatValue;
				break;
			case 5:
				value = blackboard.StringValue;
				break;
			case 1:
			{
				IntArrayBlackboard intValues = blackboard.IntValues;
				if (((intValues != null) ? intValues.Values : null) != null)
				{
					int[] array = new int[blackboard.IntValues.Values.Count];
					blackboard.IntValues.Values.CopyTo(array, 0);
					value = array;
				}
				break;
			}
			case 8:
			{
				FloatArrayBlackboard floatValues = blackboard.FloatValues;
				if (((floatValues != null) ? floatValues.Values : null) != null)
				{
					float[] array2 = new float[blackboard.FloatValues.Values.Count];
					blackboard.FloatValues.Values.CopyTo(array2, 0);
					value = array2;
				}
				break;
			}
			case 2:
				if (blackboard.LongValue != 0L)
				{
					value = blackboard.LongValue;
				}
				break;
			case 3:
			{
				LongArrayBlackboard longValues = blackboard.LongValues;
				if (((longValues != null) ? longValues.Values : null) != null)
				{
					long[] array3 = new long[blackboard.LongValues.Values.Count];
					blackboard.LongValues.Values.CopyTo(array3, 0);
					value = array3;
				}
				break;
			}
			case 9:
				if (blackboard.VectorValue != null)
				{
					value = Vector.Create((IVector)(object)blackboard.VectorValue);
				}
				break;
			case 10:
				if (blackboard.RotatorValue != null)
				{
					value = Rotator.Create((IRotator)(object)blackboard.RotatorValue);
				}
				break;
			}
			SetBlackboardInner(key, value, fromRemote: true, "ModifyStateFromRemote");
		}
	}

	public TBlackboardValue? GetBlackboard(SceneItemBBKey key)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (Blackboards.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public bool ModifyBlackboard(SceneItemBBKey key, TBlackboardValue value, string? reason = null)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (!HasMoveAuthority())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("creatureId", CreatureDataComp?.GetCreatureDataId());
			buffer[1] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[2] = ("pbDataId", CreatureDataComp?.GetPbDataId());
			buffer[3] = ("stateType", key);
			buffer[4] = ("stateId", value);
			buffer[5] = ("reason", reason);
			instance.Error((ELogModule)33, (ELogAuthor)20, "[ModifyState] 尝试设置状态但没有移动控制权", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		SetBlackboardInner(key, value, fromRemote: false, reason);
		UpdateSceneItemBlackboardRequest val = UpdateSceneItemBlackboardRequest.Create();
		val.EntityId = CreatureDataComp?.GetCreatureDataId() ?? 0;
		SceneItemBlackboardParam val2 = SceneItemBlackboardParam.Create();
		val2.Key = key;
		if ((int)key == 0)
		{
			val2.IntValue = value.IntValue;
			val.Params.Add(val2);
			Net.Instance.Call((ERequestMessageId)15059, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
			CollectSampleAndSend(immediately: true);
			return true;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
		buffer2[0] = ("creatureId", CreatureDataComp?.GetCreatureDataId());
		buffer2[1] = ("entityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
		buffer2[2] = ("pbDataId", CreatureDataComp?.GetPbDataId());
		buffer2[3] = ("stateType", key);
		buffer2[4] = ("stateId", value);
		buffer2[5] = ("reason", reason);
		instance2.Error((ELogModule)33, (ELogAuthor)20, "[ModifyState] 未知的黑板值字段", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemMovementSyncComponent sceneItemMovementSyncComponent = (SceneItemMovementSyncComponent)(object)componentTemplate;
		MoveAutonomousId = sceneItemMovementSyncComponent.MoveAutonomousId;
		if (sceneItemMovementSyncComponent.Blackboards != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Blackboards), "Blackboards"))
		{
			return false;
		}
		if (sceneItemMovementSyncComponent.StateEvents != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateEvents), "StateEvents"))
		{
			return false;
		}
		return true;
	}
}
