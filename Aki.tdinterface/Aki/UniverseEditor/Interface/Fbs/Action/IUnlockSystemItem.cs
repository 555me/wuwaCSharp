using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockSystemItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TUnlockSystemOption SystemOptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TUnlockSystemOption.NONE;
			}
			return (TUnlockSystemOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockSystemItem GetRootAsIUnlockSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnlockSystemItem(_bb, default);
	}

	public static IUnlockSystemItem GetRootAsIUnlockSystemItem(ByteBuffer _bb, IUnlockSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? SystemOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUnlockAchievementSystemItem SystemOptionAsIUnlockAchievementSystemItem()
	{
		return this.SystemOption<IUnlockAchievementSystemItem>().Value;
	}

	public IUnlockAtlasSystemItem SystemOptionAsIUnlockAtlasSystemItem()
	{
		return this.SystemOption<IUnlockAtlasSystemItem>().Value;
	}

	public IUnLockCookSystemItem SystemOptionAsIUnLockCookSystemItem()
	{
		return this.SystemOption<IUnLockCookSystemItem>().Value;
	}

	public IUnLockDangoCollectSystemItem SystemOptionAsIUnLockDangoCollectSystemItem()
	{
		return this.SystemOption<IUnLockDangoCollectSystemItem>().Value;
	}

	public IUnlockPhotoMemoryCollectSystemItem SystemOptionAsIUnlockPhotoMemoryCollectSystemItem()
	{
		return this.SystemOption<IUnlockPhotoMemoryCollectSystemItem>().Value;
	}

	public static Offset<IUnlockSystemItem> CreateIUnlockSystemItem(FlatBufferBuilder builder, TUnlockSystemOption SystemOption_type = TUnlockSystemOption.NONE, int SystemOptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSystemOption(builder, SystemOptionOffset);
		AddSystemOptionType(builder, SystemOption_type);
		return EndIUnlockSystemItem(builder);
	}

	public static void StartIUnlockSystemItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSystemOptionType(FlatBufferBuilder builder, TUnlockSystemOption systemOptionType)
	{
		builder.AddByte(0, (byte)systemOptionType, (byte)0);
	}

	public static void AddSystemOption(FlatBufferBuilder builder, int systemOptionOffset)
	{
		builder.AddOffset(1, systemOptionOffset, 0);
	}

	public static Offset<IUnlockSystemItem> EndIUnlockSystemItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockSystemItem>(builder.EndTable());
	}

	public IUnlockSystemItemT UnPack()
	{
		IUnlockSystemItemT unlockSystemItemT = new IUnlockSystemItemT();
		UnPackTo(unlockSystemItemT);
		return unlockSystemItemT;
	}

	public void UnPackTo(IUnlockSystemItemT _o)
	{
		_o.SystemOption = new TUnlockSystemOptionUnion();
		_o.SystemOption.Type = SystemOptionType;
		switch (SystemOptionType)
		{
		case TUnlockSystemOption.IUnlockAchievementSystemItem:
			_o.SystemOption.Value = (this.SystemOption<IUnlockAchievementSystemItem>().HasValue ? this.SystemOption<IUnlockAchievementSystemItem>().Value.UnPack() : null);
			break;
		case TUnlockSystemOption.IUnlockAtlasSystemItem:
			_o.SystemOption.Value = (this.SystemOption<IUnlockAtlasSystemItem>().HasValue ? this.SystemOption<IUnlockAtlasSystemItem>().Value.UnPack() : null);
			break;
		case TUnlockSystemOption.IUnLockCookSystemItem:
			_o.SystemOption.Value = (this.SystemOption<IUnLockCookSystemItem>().HasValue ? this.SystemOption<IUnLockCookSystemItem>().Value.UnPack() : null);
			break;
		case TUnlockSystemOption.IUnLockDangoCollectSystemItem:
			_o.SystemOption.Value = (this.SystemOption<IUnLockDangoCollectSystemItem>().HasValue ? this.SystemOption<IUnLockDangoCollectSystemItem>().Value.UnPack() : null);
			break;
		case TUnlockSystemOption.IUnlockPhotoMemoryCollectSystemItem:
			_o.SystemOption.Value = (this.SystemOption<IUnlockPhotoMemoryCollectSystemItem>().HasValue ? this.SystemOption<IUnlockPhotoMemoryCollectSystemItem>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IUnlockSystemItem> Pack(FlatBufferBuilder builder, IUnlockSystemItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TUnlockSystemOption systemOption_type = ((_o.SystemOption != null) ? _o.SystemOption.Type : TUnlockSystemOption.NONE);
		int systemOptionOffset = ((_o.SystemOption != null) ? TUnlockSystemOptionUnion.Pack(builder, _o.SystemOption) : 0);
		return CreateIUnlockSystemItem(builder, systemOption_type, systemOptionOffset);
	}
}
