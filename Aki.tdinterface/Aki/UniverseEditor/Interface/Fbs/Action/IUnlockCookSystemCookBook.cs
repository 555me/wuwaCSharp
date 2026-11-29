using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockCookSystemCookBook : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockCookSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockCookSystemType.UnlockCookBook;
			}
			return (EUnlockCookSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CookBookId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockCookSystemCookBook GetRootAsIUnlockCookSystemCookBook(ByteBuffer _bb)
	{
		return GetRootAsIUnlockCookSystemCookBook(_bb, default);
	}

	public static IUnlockCookSystemCookBook GetRootAsIUnlockCookSystemCookBook(ByteBuffer _bb, IUnlockCookSystemCookBook obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockCookSystemCookBook __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockCookSystemCookBook> CreateIUnlockCookSystemCookBook(FlatBufferBuilder builder, EUnlockCookSystemType Type = EUnlockCookSystemType.UnlockCookBook, int CookBookId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCookBookId(builder, CookBookId);
		AddType(builder, Type);
		return EndIUnlockCookSystemCookBook(builder);
	}

	public static void StartIUnlockCookSystemCookBook(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockCookSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCookBookId(FlatBufferBuilder builder, int cookBookId)
	{
		builder.AddInt(1, cookBookId, 0);
	}

	public static Offset<IUnlockCookSystemCookBook> EndIUnlockCookSystemCookBook(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockCookSystemCookBook>(builder.EndTable());
	}

	public IUnlockCookSystemCookBookT UnPack()
	{
		IUnlockCookSystemCookBookT unlockCookSystemCookBookT = new IUnlockCookSystemCookBookT();
		UnPackTo(unlockCookSystemCookBookT);
		return unlockCookSystemCookBookT;
	}

	public void UnPackTo(IUnlockCookSystemCookBookT _o)
	{
		_o.Type = Type;
		_o.CookBookId = CookBookId;
	}

	public static Offset<IUnlockCookSystemCookBook> Pack(FlatBufferBuilder builder, IUnlockCookSystemCookBookT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockCookSystemCookBook(builder, _o.Type, _o.CookBookId);
	}
}
