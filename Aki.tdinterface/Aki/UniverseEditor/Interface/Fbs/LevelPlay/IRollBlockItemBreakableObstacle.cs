using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockItemBreakableObstacle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockItemType.BreakableObstacle;
			}
			return (ERollBlockItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Key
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

	public IRollBlockPath? Path
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IRollBlockPath).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockItemBreakableObstacle GetRootAsIRollBlockItemBreakableObstacle(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockItemBreakableObstacle(_bb, default);
	}

	public static IRollBlockItemBreakableObstacle GetRootAsIRollBlockItemBreakableObstacle(ByteBuffer _bb, IRollBlockItemBreakableObstacle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockItemBreakableObstacle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockItemBreakableObstacle> CreateIRollBlockItemBreakableObstacle(FlatBufferBuilder builder, ERollBlockItemType Type = ERollBlockItemType.BreakableObstacle, int Key = 0, Offset<IRollBlockPath> PathOffset = default(Offset<IRollBlockPath>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPath(builder, PathOffset);
		AddKey(builder, Key);
		AddType(builder, Type);
		return EndIRollBlockItemBreakableObstacle(builder);
	}

	public static void StartIRollBlockItemBreakableObstacle(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddKey(FlatBufferBuilder builder, int key)
	{
		builder.AddInt(1, key, 0);
	}

	public static void AddPath(FlatBufferBuilder builder, Offset<IRollBlockPath> pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pathOffset.Value, 0);
	}

	public static Offset<IRollBlockItemBreakableObstacle> EndIRollBlockItemBreakableObstacle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockItemBreakableObstacle>(builder.EndTable());
	}

	public IRollBlockItemBreakableObstacleT UnPack()
	{
		IRollBlockItemBreakableObstacleT rollBlockItemBreakableObstacleT = new IRollBlockItemBreakableObstacleT();
		UnPackTo(rollBlockItemBreakableObstacleT);
		return rollBlockItemBreakableObstacleT;
	}

	public void UnPackTo(IRollBlockItemBreakableObstacleT _o)
	{
		_o.Type = Type;
		_o.Key = Key;
		_o.Path = (Path.HasValue ? Path.Value.UnPack() : null);
	}

	public static Offset<IRollBlockItemBreakableObstacle> Pack(FlatBufferBuilder builder, IRollBlockItemBreakableObstacleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IRollBlockPath> pathOffset = ((_o.Path == null) ? default(Offset<IRollBlockPath>) : IRollBlockPath.Pack(builder, _o.Path));
		return CreateIRollBlockItemBreakableObstacle(builder, _o.Type, _o.Key, pathOffset);
	}
}
