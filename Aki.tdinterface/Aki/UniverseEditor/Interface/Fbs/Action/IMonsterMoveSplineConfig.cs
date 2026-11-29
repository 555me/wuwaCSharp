using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMonsterMoveSplineConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TargetEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public bool IsStrict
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

	public static IMonsterMoveSplineConfig GetRootAsIMonsterMoveSplineConfig(ByteBuffer _bb)
	{
		return GetRootAsIMonsterMoveSplineConfig(_bb, default);
	}

	public static IMonsterMoveSplineConfig GetRootAsIMonsterMoveSplineConfig(ByteBuffer _bb, IMonsterMoveSplineConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterMoveSplineConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMonsterMoveSplineConfig> CreateIMonsterMoveSplineConfig(FlatBufferBuilder builder, int TargetEntityId = 0, int SplineEntityId = 0, bool IsStrict = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSplineEntityId(builder, SplineEntityId);
		AddTargetEntityId(builder, TargetEntityId);
		AddNullMask(builder, NullMask);
		AddIsStrict(builder, IsStrict);
		return EndIMonsterMoveSplineConfig(builder);
	}

	public static void StartIMonsterMoveSplineConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTargetEntityId(FlatBufferBuilder builder, int targetEntityId)
	{
		builder.AddInt(0, targetEntityId, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddIsStrict(FlatBufferBuilder builder, bool isStrict)
	{
		builder.AddBool(2, isStrict, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IMonsterMoveSplineConfig> EndIMonsterMoveSplineConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterMoveSplineConfig>(builder.EndTable());
	}

	public IMonsterMoveSplineConfigT UnPack()
	{
		IMonsterMoveSplineConfigT monsterMoveSplineConfigT = new IMonsterMoveSplineConfigT();
		UnPackTo(monsterMoveSplineConfigT);
		return monsterMoveSplineConfigT;
	}

	public void UnPackTo(IMonsterMoveSplineConfigT _o)
	{
		_o.TargetEntityId = TargetEntityId;
		_o.SplineEntityId = SplineEntityId;
		_o.IsStrict = IsStrict;
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterMoveSplineConfig> Pack(FlatBufferBuilder builder, IMonsterMoveSplineConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIMonsterMoveSplineConfig(builder, _o.TargetEntityId, _o.SplineEntityId, _o.IsStrict, _o.NullMask);
	}
}
