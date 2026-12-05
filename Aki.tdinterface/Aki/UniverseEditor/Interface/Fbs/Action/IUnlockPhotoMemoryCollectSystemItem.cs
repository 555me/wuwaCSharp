using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockPhotoMemoryCollectSystemItem : IFlatbufferObject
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

	public int Id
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

	public static IUnlockPhotoMemoryCollectSystemItem GetRootAsIUnlockPhotoMemoryCollectSystemItem(ByteBuffer _bb)
	{
		return GetRootAsIUnlockPhotoMemoryCollectSystemItem(_bb, default);
	}

	public static IUnlockPhotoMemoryCollectSystemItem GetRootAsIUnlockPhotoMemoryCollectSystemItem(ByteBuffer _bb, IUnlockPhotoMemoryCollectSystemItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockPhotoMemoryCollectSystemItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockPhotoMemoryCollectSystemItem> CreateIUnlockPhotoMemoryCollectSystemItem(FlatBufferBuilder builder, EUnlockSystemItemType Type = EUnlockSystemItemType.CookSystem, int Id = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIUnlockPhotoMemoryCollectSystemItem(builder);
	}

	public static void StartIUnlockPhotoMemoryCollectSystemItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockSystemItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static Offset<IUnlockPhotoMemoryCollectSystemItem> EndIUnlockPhotoMemoryCollectSystemItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockPhotoMemoryCollectSystemItem>(builder.EndTable());
	}

	public IUnlockPhotoMemoryCollectSystemItemT UnPack()
	{
		IUnlockPhotoMemoryCollectSystemItemT unlockPhotoMemoryCollectSystemItemT = new IUnlockPhotoMemoryCollectSystemItemT();
		UnPackTo(unlockPhotoMemoryCollectSystemItemT);
		return unlockPhotoMemoryCollectSystemItemT;
	}

	public void UnPackTo(IUnlockPhotoMemoryCollectSystemItemT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<IUnlockPhotoMemoryCollectSystemItem> Pack(FlatBufferBuilder builder, IUnlockPhotoMemoryCollectSystemItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockPhotoMemoryCollectSystemItem(builder, _o.Type, _o.Id);
	}
}
