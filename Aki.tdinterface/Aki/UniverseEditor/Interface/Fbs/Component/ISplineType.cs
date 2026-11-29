using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISplineType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineType.Common;
			}
			return (ESplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineType GetRootAsISplineType(ByteBuffer _bb)
	{
		return GetRootAsISplineType(_bb, default);
	}

	public static ISplineType GetRootAsISplineType(ByteBuffer _bb, ISplineType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineType> CreateISplineType(FlatBufferBuilder builder, ESplineType Type = ESplineType.Common)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISplineType(builder);
	}

	public static void StartISplineType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISplineType> EndISplineType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineType>(builder.EndTable());
	}

	public ISplineTypeT UnPack()
	{
		ISplineTypeT splineTypeT = new ISplineTypeT();
		UnPackTo(splineTypeT);
		return splineTypeT;
	}

	public void UnPackTo(ISplineTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISplineType> Pack(FlatBufferBuilder builder, ISplineTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineType(builder, _o.Type);
	}
}
