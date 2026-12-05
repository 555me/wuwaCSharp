using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILinearOverRangeCameraShake : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraShakeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraShakeType.Constant;
			}
			return (ECameraShakeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CenterEntityId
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

	public int MinRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MaxRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILinearOverRangeCameraShake GetRootAsILinearOverRangeCameraShake(ByteBuffer _bb)
	{
		return GetRootAsILinearOverRangeCameraShake(_bb, default);
	}

	public static ILinearOverRangeCameraShake GetRootAsILinearOverRangeCameraShake(ByteBuffer _bb, ILinearOverRangeCameraShake obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILinearOverRangeCameraShake __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILinearOverRangeCameraShake> CreateILinearOverRangeCameraShake(FlatBufferBuilder builder, ECameraShakeType Type = ECameraShakeType.Constant, int CenterEntityId = 0, int MinRange = 0, int MaxRange = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMaxRange(builder, MaxRange);
		AddMinRange(builder, MinRange);
		AddCenterEntityId(builder, CenterEntityId);
		AddType(builder, Type);
		return EndILinearOverRangeCameraShake(builder);
	}

	public static void StartILinearOverRangeCameraShake(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECameraShakeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterEntityId(FlatBufferBuilder builder, int centerEntityId)
	{
		builder.AddInt(1, centerEntityId, 0);
	}

	public static void AddMinRange(FlatBufferBuilder builder, int minRange)
	{
		builder.AddInt(2, minRange, 0);
	}

	public static void AddMaxRange(FlatBufferBuilder builder, int maxRange)
	{
		builder.AddInt(3, maxRange, 0);
	}

	public static Offset<ILinearOverRangeCameraShake> EndILinearOverRangeCameraShake(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILinearOverRangeCameraShake>(builder.EndTable());
	}

	public ILinearOverRangeCameraShakeT UnPack()
	{
		ILinearOverRangeCameraShakeT linearOverRangeCameraShakeT = new ILinearOverRangeCameraShakeT();
		UnPackTo(linearOverRangeCameraShakeT);
		return linearOverRangeCameraShakeT;
	}

	public void UnPackTo(ILinearOverRangeCameraShakeT _o)
	{
		_o.Type = Type;
		_o.CenterEntityId = CenterEntityId;
		_o.MinRange = MinRange;
		_o.MaxRange = MaxRange;
	}

	public static Offset<ILinearOverRangeCameraShake> Pack(FlatBufferBuilder builder, ILinearOverRangeCameraShakeT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILinearOverRangeCameraShake(builder, _o.Type, _o.CenterEntityId, _o.MinRange, _o.MaxRange);
	}
}
