using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneItemNewSplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENewSplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return (ENewSplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsLookDir
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ISceneItemNewSplineMoveTarget GetRootAsISceneItemNewSplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsISceneItemNewSplineMoveTarget(_bb, default);
	}

	public static ISceneItemNewSplineMoveTarget GetRootAsISceneItemNewSplineMoveTarget(ByteBuffer _bb, ISceneItemNewSplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemNewSplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneItemNewSplineMoveTarget> CreateISceneItemNewSplineMoveTarget(FlatBufferBuilder builder, ENewSplineMoveTargetType Type = ENewSplineMoveTargetType.Player, int EntityId = 0, bool IsLookDir = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddIsLookDir(builder, IsLookDir);
		AddType(builder, Type);
		return EndISceneItemNewSplineMoveTarget(builder);
	}

	public static void StartISceneItemNewSplineMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ENewSplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddIsLookDir(FlatBufferBuilder builder, bool isLookDir)
	{
		builder.AddBool(2, isLookDir, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ISceneItemNewSplineMoveTarget> EndISceneItemNewSplineMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemNewSplineMoveTarget>(builder.EndTable());
	}

	public ISceneItemNewSplineMoveTargetT UnPack()
	{
		ISceneItemNewSplineMoveTargetT sceneItemNewSplineMoveTargetT = new ISceneItemNewSplineMoveTargetT();
		UnPackTo(sceneItemNewSplineMoveTargetT);
		return sceneItemNewSplineMoveTargetT;
	}

	public void UnPackTo(ISceneItemNewSplineMoveTargetT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.IsLookDir = IsLookDir;
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemNewSplineMoveTarget> Pack(FlatBufferBuilder builder, ISceneItemNewSplineMoveTargetT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneItemNewSplineMoveTarget(builder, _o.Type, _o.EntityId, _o.IsLookDir, _o.NullMask);
	}
}
