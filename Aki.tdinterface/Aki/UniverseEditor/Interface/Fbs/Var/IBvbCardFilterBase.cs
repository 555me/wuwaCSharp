using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbCardFilterBase GetRootAsIBvbCardFilterBase(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterBase(_bb, default);
	}

	public static IBvbCardFilterBase GetRootAsIBvbCardFilterBase(ByteBuffer _bb, IBvbCardFilterBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterBase> CreateIBvbCardFilterBase(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIBvbCardFilterBase(builder);
	}

	public static void StartIBvbCardFilterBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IBvbCardFilterBase> EndIBvbCardFilterBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterBase>(builder.EndTable());
	}

	public IBvbCardFilterBaseT UnPack()
	{
		IBvbCardFilterBaseT bvbCardFilterBaseT = new IBvbCardFilterBaseT();
		UnPackTo(bvbCardFilterBaseT);
		return bvbCardFilterBaseT;
	}

	public void UnPackTo(IBvbCardFilterBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IBvbCardFilterBase> Pack(FlatBufferBuilder builder, IBvbCardFilterBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterBase(builder, _o.Type);
	}
}
