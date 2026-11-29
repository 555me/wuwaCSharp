using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISplineMoveMontageType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveMontageType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveMontageType.ThreeStageMontage;
			}
			return (ESplineMoveMontageType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineMoveMontageType GetRootAsISplineMoveMontageType(ByteBuffer _bb)
	{
		return GetRootAsISplineMoveMontageType(_bb, default);
	}

	public static ISplineMoveMontageType GetRootAsISplineMoveMontageType(ByteBuffer _bb, ISplineMoveMontageType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineMoveMontageType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineMoveMontageType> CreateISplineMoveMontageType(FlatBufferBuilder builder, ESplineMoveMontageType Type = ESplineMoveMontageType.ThreeStageMontage)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISplineMoveMontageType(builder);
	}

	public static void StartISplineMoveMontageType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveMontageType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISplineMoveMontageType> EndISplineMoveMontageType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineMoveMontageType>(builder.EndTable());
	}

	public ISplineMoveMontageTypeT UnPack()
	{
		ISplineMoveMontageTypeT splineMoveMontageTypeT = new ISplineMoveMontageTypeT();
		UnPackTo(splineMoveMontageTypeT);
		return splineMoveMontageTypeT;
	}

	public void UnPackTo(ISplineMoveMontageTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISplineMoveMontageType> Pack(FlatBufferBuilder builder, ISplineMoveMontageTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineMoveMontageType(builder, _o.Type);
	}
}
