using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICurveControlConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECurveControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECurveControlType.ChargeSlash;
			}
			return (ECurveControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICurveControlConfig GetRootAsICurveControlConfig(ByteBuffer _bb)
	{
		return GetRootAsICurveControlConfig(_bb, default);
	}

	public static ICurveControlConfig GetRootAsICurveControlConfig(ByteBuffer _bb, ICurveControlConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICurveControlConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICurveControlConfig> CreateICurveControlConfig(FlatBufferBuilder builder, ECurveControlType Type = ECurveControlType.ChargeSlash)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICurveControlConfig(builder);
	}

	public static void StartICurveControlConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECurveControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICurveControlConfig> EndICurveControlConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICurveControlConfig>(builder.EndTable());
	}

	public ICurveControlConfigT UnPack()
	{
		ICurveControlConfigT curveControlConfigT = new ICurveControlConfigT();
		UnPackTo(curveControlConfigT);
		return curveControlConfigT;
	}

	public void UnPackTo(ICurveControlConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICurveControlConfig> Pack(FlatBufferBuilder builder, ICurveControlConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICurveControlConfig(builder, _o.Type);
	}
}
