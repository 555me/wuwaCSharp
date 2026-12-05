using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUnlockSystemItemType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IUnlockSystemItemType GetRootAsIUnlockSystemItemType(ByteBuffer _bb)
	{
		return GetRootAsIUnlockSystemItemType(_bb, default);
	}

	public static IUnlockSystemItemType GetRootAsIUnlockSystemItemType(ByteBuffer _bb, IUnlockSystemItemType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUnlockSystemItemType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUnlockSystemItemType> CreateIUnlockSystemItemType(FlatBufferBuilder builder, EUnlockSystemItemType Type = EUnlockSystemItemType.CookSystem)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIUnlockSystemItemType(builder);
	}

	public static void StartIUnlockSystemItemType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EUnlockSystemItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IUnlockSystemItemType> EndIUnlockSystemItemType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUnlockSystemItemType>(builder.EndTable());
	}

	public IUnlockSystemItemTypeT UnPack()
	{
		IUnlockSystemItemTypeT unlockSystemItemTypeT = new IUnlockSystemItemTypeT();
		UnPackTo(unlockSystemItemTypeT);
		return unlockSystemItemTypeT;
	}

	public void UnPackTo(IUnlockSystemItemTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IUnlockSystemItemType> Pack(FlatBufferBuilder builder, IUnlockSystemItemTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIUnlockSystemItemType(builder, _o.Type);
	}
}
