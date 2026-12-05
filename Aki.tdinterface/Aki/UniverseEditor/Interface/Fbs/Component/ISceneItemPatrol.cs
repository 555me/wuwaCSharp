using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemPatrol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneItemAiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneItemAiType.SceneItemPatrol;
			}
			return (ESceneItemAiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? EnableCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? DisableCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool HideWhenDisable
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISceneItemAiPatrolByGameTime? PatrolType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISceneItemAiPatrolByGameTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemPatrol GetRootAsISceneItemPatrol(ByteBuffer _bb)
	{
		return GetRootAsISceneItemPatrol(_bb, default);
	}

	public static ISceneItemPatrol GetRootAsISceneItemPatrol(ByteBuffer _bb, ISceneItemPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemPatrol> CreateISceneItemPatrol(FlatBufferBuilder builder, ESceneItemAiType Type = ESceneItemAiType.SceneItemPatrol, Offset<IConditionGroup> EnableConditionOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> DisableConditionOffset = default(Offset<IConditionGroup>), bool HideWhenDisable = false, Offset<ISceneItemAiPatrolByGameTime> PatrolTypeOffset = default(Offset<ISceneItemAiPatrolByGameTime>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPatrolType(builder, PatrolTypeOffset);
		AddDisableCondition(builder, DisableConditionOffset);
		AddEnableCondition(builder, EnableConditionOffset);
		AddHideWhenDisable(builder, HideWhenDisable);
		AddType(builder, Type);
		return EndISceneItemPatrol(builder);
	}

	public static void StartISceneItemPatrol(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneItemAiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> enableConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, enableConditionOffset.Value, 0);
	}

	public static void AddDisableCondition(FlatBufferBuilder builder, Offset<IConditionGroup> disableConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, disableConditionOffset.Value, 0);
	}

	public static void AddHideWhenDisable(FlatBufferBuilder builder, bool hideWhenDisable)
	{
		builder.AddBool(3, hideWhenDisable, false);
	}

	public static void AddPatrolType(FlatBufferBuilder builder, Offset<ISceneItemAiPatrolByGameTime> patrolTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, patrolTypeOffset.Value, 0);
	}

	public static Offset<ISceneItemPatrol> EndISceneItemPatrol(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemPatrol>(builder.EndTable());
	}

	public ISceneItemPatrolT UnPack()
	{
		ISceneItemPatrolT sceneItemPatrolT = new ISceneItemPatrolT();
		UnPackTo(sceneItemPatrolT);
		return sceneItemPatrolT;
	}

	public void UnPackTo(ISceneItemPatrolT _o)
	{
		_o.Type = Type;
		_o.EnableCondition = (EnableCondition.HasValue ? EnableCondition.Value.UnPack() : null);
		_o.DisableCondition = (DisableCondition.HasValue ? DisableCondition.Value.UnPack() : null);
		_o.HideWhenDisable = HideWhenDisable;
		_o.PatrolType = (PatrolType.HasValue ? PatrolType.Value.UnPack() : null);
	}

	public static Offset<ISceneItemPatrol> Pack(FlatBufferBuilder builder, ISceneItemPatrolT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> enableConditionOffset = ((_o.EnableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.EnableCondition));
		Offset<IConditionGroup> disableConditionOffset = ((_o.DisableCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.DisableCondition));
		Offset<ISceneItemAiPatrolByGameTime> patrolTypeOffset = ((_o.PatrolType == null) ? default(Offset<ISceneItemAiPatrolByGameTime>) : ISceneItemAiPatrolByGameTime.Pack(builder, _o.PatrolType));
		return CreateISceneItemPatrol(builder, _o.Type, enableConditionOffset, disableConditionOffset, _o.HideWhenDisable, patrolTypeOffset);
	}
}
