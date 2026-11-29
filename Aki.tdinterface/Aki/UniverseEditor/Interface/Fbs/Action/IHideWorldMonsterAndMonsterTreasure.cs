using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideWorldMonsterAndMonsterTreasure : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHideType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return (EHideType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHideWorldMonsterAndMonsterTreasure GetRootAsIHideWorldMonsterAndMonsterTreasure(ByteBuffer _bb)
	{
		return GetRootAsIHideWorldMonsterAndMonsterTreasure(_bb, default);
	}

	public static IHideWorldMonsterAndMonsterTreasure GetRootAsIHideWorldMonsterAndMonsterTreasure(ByteBuffer _bb, IHideWorldMonsterAndMonsterTreasure obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideWorldMonsterAndMonsterTreasure __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasure> CreateIHideWorldMonsterAndMonsterTreasure(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHideWorldMonsterAndMonsterTreasure(builder);
	}

	public static void StartIHideWorldMonsterAndMonsterTreasure(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasure> EndIHideWorldMonsterAndMonsterTreasure(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideWorldMonsterAndMonsterTreasure>(builder.EndTable());
	}

	public IHideWorldMonsterAndMonsterTreasureT UnPack()
	{
		IHideWorldMonsterAndMonsterTreasureT hideWorldMonsterAndMonsterTreasureT = new IHideWorldMonsterAndMonsterTreasureT();
		UnPackTo(hideWorldMonsterAndMonsterTreasureT);
		return hideWorldMonsterAndMonsterTreasureT;
	}

	public void UnPackTo(IHideWorldMonsterAndMonsterTreasureT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasure> Pack(FlatBufferBuilder builder, IHideWorldMonsterAndMonsterTreasureT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHideWorldMonsterAndMonsterTreasure(builder, _o.Type);
	}
}
