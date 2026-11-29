using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFillType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFillType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFillType.Fixed;
			}
			return (EFillType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFillType GetRootAsIFillType(ByteBuffer _bb)
	{
		return GetRootAsIFillType(_bb, default);
	}

	public static IFillType GetRootAsIFillType(ByteBuffer _bb, IFillType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFillType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFillType> CreateIFillType(FlatBufferBuilder builder, EFillType Type = EFillType.Fixed)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIFillType(builder);
	}

	public static void StartIFillType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EFillType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IFillType> EndIFillType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFillType>(builder.EndTable());
	}

	public IFillTypeT UnPack()
	{
		IFillTypeT fillTypeT = new IFillTypeT();
		UnPackTo(fillTypeT);
		return fillTypeT;
	}

	public void UnPackTo(IFillTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IFillType> Pack(FlatBufferBuilder builder, IFillTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFillType(builder, _o.Type);
	}
}
