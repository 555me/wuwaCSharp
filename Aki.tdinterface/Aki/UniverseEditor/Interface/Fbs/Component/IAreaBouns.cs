using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAreaBouns : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWorldLevelBonus Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWorldLevelBonus.WorldLevelTable;
			}
			return (EWorldLevelBonus)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAreaBouns GetRootAsIAreaBouns(ByteBuffer _bb)
	{
		return GetRootAsIAreaBouns(_bb, default);
	}

	public static IAreaBouns GetRootAsIAreaBouns(ByteBuffer _bb, IAreaBouns obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAreaBouns __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAreaBouns> CreateIAreaBouns(FlatBufferBuilder builder, EWorldLevelBonus Type = EWorldLevelBonus.WorldLevelTable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAreaBouns(builder);
	}

	public static void StartIAreaBouns(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWorldLevelBonus type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAreaBouns> EndIAreaBouns(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAreaBouns>(builder.EndTable());
	}

	public IAreaBounsT UnPack()
	{
		IAreaBounsT areaBounsT = new IAreaBounsT();
		UnPackTo(areaBounsT);
		return areaBounsT;
	}

	public void UnPackTo(IAreaBounsT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAreaBouns> Pack(FlatBufferBuilder builder, IAreaBounsT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAreaBouns(builder, _o.Type);
	}
}
