using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemMovementComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISplineMove? Patrol
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMovementPlatformConfig? PlatformConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IMovementPlatformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemMovementComponent GetRootAsISceneItemMovementComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneItemMovementComponent(_bb, default);
	}

	public static ISceneItemMovementComponent GetRootAsISceneItemMovementComponent(ByteBuffer _bb, ISceneItemMovementComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemMovementComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemMovementComponent> CreateISceneItemMovementComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ISplineMove> PatrolOffset = default(Offset<ISplineMove>), Offset<IMovementPlatformConfig> PlatformConfigOffset = default(Offset<IMovementPlatformConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPlatformConfig(builder, PlatformConfigOffset);
		AddPatrol(builder, PatrolOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISceneItemMovementComponent(builder);
	}

	public static void StartISceneItemMovementComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddPatrol(FlatBufferBuilder builder, Offset<ISplineMove> patrolOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, patrolOffset.Value, 0);
	}

	public static void AddPlatformConfig(FlatBufferBuilder builder, Offset<IMovementPlatformConfig> platformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, platformConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISceneItemMovementComponent> EndISceneItemMovementComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemMovementComponent>(builder.EndTable());
	}

	public ISceneItemMovementComponentT UnPack()
	{
		ISceneItemMovementComponentT sceneItemMovementComponentT = new ISceneItemMovementComponentT();
		UnPackTo(sceneItemMovementComponentT);
		return sceneItemMovementComponentT;
	}

	public void UnPackTo(ISceneItemMovementComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Patrol = (Patrol.HasValue ? Patrol.Value.UnPack() : null);
		_o.PlatformConfig = (PlatformConfig.HasValue ? PlatformConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemMovementComponent> Pack(FlatBufferBuilder builder, ISceneItemMovementComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISplineMove> patrolOffset = ((_o.Patrol == null) ? default(Offset<ISplineMove>) : ISplineMove.Pack(builder, _o.Patrol));
		Offset<IMovementPlatformConfig> platformConfigOffset = ((_o.PlatformConfig == null) ? default(Offset<IMovementPlatformConfig>) : IMovementPlatformConfig.Pack(builder, _o.PlatformConfig));
		return CreateISceneItemMovementComponent(builder, _o.Disabled, patrolOffset, platformConfigOffset, _o.NullMask);
	}
}
