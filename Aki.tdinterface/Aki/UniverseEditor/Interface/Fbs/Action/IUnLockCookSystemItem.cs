using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnLockCookSystemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUnlockSystemItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUnlockSystemItemType.CookSystem;
			}
			return (EUnlockSystemItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IUnlockCookSystemCookBook? UnlockOption
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IUnlockCookSystemCookBook).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnLockCookSystemItem GetRootAsIUnLockCookSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnLockCookSystemItem(_bb, default);
	}

	public static IUnLockCookSystemItem GetRootAsIUnLockCookSystemItem(ByteBuffer _bb, IUnLockCookSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnLockCookSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnLockCookSystemItem> CreateIUnLockCookSystemItem(FlatBufferBuilder builder, EUnlockSystemItemType Type = EUnlockSystemItemType.CookSystem, Offset<IUnlockCookSystemCookBook> UnlockOptionOffset = default(Offset<IUnlockCookSystemCookBook>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUnlockOption(builder, UnlockOptionOffset);
		AddType(builder, Type);
		return EndIUnLockCookSystemItem(builder);
	}

	public static void StartIUnLockCookSystemItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockSystemItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddUnlockOption(FlatBufferBuilder builder, Offset<IUnlockCookSystemCookBook> unlockOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, unlockOptionOffset.Value, 0);
	}

	public static Offset<IUnLockCookSystemItem> EndIUnLockCookSystemItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnLockCookSystemItem>(builder.EndTable());
	}

	public IUnLockCookSystemItemT UnPack()
	{
		IUnLockCookSystemItemT unLockCookSystemItemT = new IUnLockCookSystemItemT();
		UnPackTo(unLockCookSystemItemT);
		return unLockCookSystemItemT;
	}

	public void UnPackTo(IUnLockCookSystemItemT _o)
	{
		_o.Type = Type;
		_o.UnlockOption = (UnlockOption.HasValue ? UnlockOption.Value.UnPack() : null);
	}

	public static Offset<IUnLockCookSystemItem> Pack(FlatBufferBuilder builder, IUnLockCookSystemItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IUnlockCookSystemCookBook> unlockOptionOffset = ((_o.UnlockOption == null) ? default(Offset<IUnlockCookSystemCookBook>) : IUnlockCookSystemCookBook.Pack(builder, _o.UnlockOption));
		return CreateIUnLockCookSystemItem(builder, _o.Type, unlockOptionOffset);
	}
}
