using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IConstraintValueType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConstraintValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConstraintValueType.Max;
			}
			return (EConstraintValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConstraintValueType GetRootAsIConstraintValueType(ByteBuffer _bb)
	{
		return GetRootAsIConstraintValueType(_bb, default);
	}

	public static IConstraintValueType GetRootAsIConstraintValueType(ByteBuffer _bb, IConstraintValueType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConstraintValueType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConstraintValueType> CreateIConstraintValueType(FlatBufferBuilder builder, EConstraintValueType Type = EConstraintValueType.Max)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIConstraintValueType(builder);
	}

	public static void StartIConstraintValueType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EConstraintValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IConstraintValueType> EndIConstraintValueType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConstraintValueType>(builder.EndTable());
	}

	public IConstraintValueTypeT UnPack()
	{
		IConstraintValueTypeT constraintValueTypeT = new IConstraintValueTypeT();
		UnPackTo(constraintValueTypeT);
		return constraintValueTypeT;
	}

	public void UnPackTo(IConstraintValueTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IConstraintValueType> Pack(FlatBufferBuilder builder, IConstraintValueTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIConstraintValueType(builder, _o.Type);
	}
}
