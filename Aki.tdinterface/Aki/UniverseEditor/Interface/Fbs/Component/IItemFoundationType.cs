using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IItemFoundationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemFoundation.CategoryMatching;
			}
			return (EItemFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IItemFoundationType GetRootAsIItemFoundationType(ByteBuffer _bb)
	{
		return GetRootAsIItemFoundationType(_bb, default);
	}

	public static IItemFoundationType GetRootAsIItemFoundationType(ByteBuffer _bb, IItemFoundationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemFoundationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IItemFoundationType> CreateIItemFoundationType(FlatBufferBuilder builder, EItemFoundation Type = EItemFoundation.CategoryMatching)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIItemFoundationType(builder);
	}

	public static void StartIItemFoundationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EItemFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IItemFoundationType> EndIItemFoundationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemFoundationType>(builder.EndTable());
	}

	public IItemFoundationTypeT UnPack()
	{
		IItemFoundationTypeT itemFoundationTypeT = new IItemFoundationTypeT();
		UnPackTo(itemFoundationTypeT);
		return itemFoundationTypeT;
	}

	public void UnPackTo(IItemFoundationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IItemFoundationType> Pack(FlatBufferBuilder builder, IItemFoundationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIItemFoundationType(builder, _o.Type);
	}
}
