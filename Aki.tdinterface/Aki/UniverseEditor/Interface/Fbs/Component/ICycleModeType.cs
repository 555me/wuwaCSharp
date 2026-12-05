using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICycleModeType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPatrolCycleMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPatrolCycleMode.Loop;
			}
			return (EPatrolCycleMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICycleModeType GetRootAsICycleModeType(ByteBuffer _bb)
	{
		return GetRootAsICycleModeType(_bb, default);
	}

	public static ICycleModeType GetRootAsICycleModeType(ByteBuffer _bb, ICycleModeType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICycleModeType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICycleModeType> CreateICycleModeType(FlatBufferBuilder builder, EPatrolCycleMode Type = EPatrolCycleMode.Loop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICycleModeType(builder);
	}

	public static void StartICycleModeType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPatrolCycleMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICycleModeType> EndICycleModeType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICycleModeType>(builder.EndTable());
	}

	public ICycleModeTypeT UnPack()
	{
		ICycleModeTypeT cycleModeTypeT = new ICycleModeTypeT();
		UnPackTo(cycleModeTypeT);
		return cycleModeTypeT;
	}

	public void UnPackTo(ICycleModeTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICycleModeType> Pack(FlatBufferBuilder builder, ICycleModeTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICycleModeType(builder, _o.Type);
	}
}
