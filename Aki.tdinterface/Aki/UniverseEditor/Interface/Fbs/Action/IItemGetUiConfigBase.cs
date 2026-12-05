using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IItemGetUiConfigBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EItemGetUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EItemGetUiType.None;
			}
			return (EItemGetUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IItemGetUiConfigBase GetRootAsIItemGetUiConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIItemGetUiConfigBase(_bb, default);
	}

	public static IItemGetUiConfigBase GetRootAsIItemGetUiConfigBase(ByteBuffer _bb, IItemGetUiConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IItemGetUiConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IItemGetUiConfigBase> CreateIItemGetUiConfigBase(FlatBufferBuilder builder, EItemGetUiType Type = EItemGetUiType.None)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIItemGetUiConfigBase(builder);
	}

	public static void StartIItemGetUiConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EItemGetUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IItemGetUiConfigBase> EndIItemGetUiConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IItemGetUiConfigBase>(builder.EndTable());
	}

	public IItemGetUiConfigBaseT UnPack()
	{
		IItemGetUiConfigBaseT itemGetUiConfigBaseT = new IItemGetUiConfigBaseT();
		UnPackTo(itemGetUiConfigBaseT);
		return itemGetUiConfigBaseT;
	}

	public void UnPackTo(IItemGetUiConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IItemGetUiConfigBase> Pack(FlatBufferBuilder builder, IItemGetUiConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIItemGetUiConfigBase(builder, _o.Type);
	}
}
