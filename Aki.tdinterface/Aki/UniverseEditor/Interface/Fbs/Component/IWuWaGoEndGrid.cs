using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoEndGrid : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IWuWaGoGridLinkData? LinkData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoEndGrid GetRootAsIWuWaGoEndGrid(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoEndGrid(_bb, default);
	}

	public static IWuWaGoEndGrid GetRootAsIWuWaGoEndGrid(ByteBuffer _bb, IWuWaGoEndGrid obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoEndGrid __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoEndGrid> CreateIWuWaGoEndGrid(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, IWuWaGoGridLinkDataT LinkData = null)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLinkData(builder, IWuWaGoGridLinkData.Pack(builder, LinkData));
		AddType(builder, Type);
		return EndIWuWaGoEndGrid(builder);
	}

	public static void StartIWuWaGoEndGrid(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> linkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(1, linkDataOffset.Value, 0);
	}

	public static Offset<IWuWaGoEndGrid> EndIWuWaGoEndGrid(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoEndGrid>(builder.EndTable());
	}

	public IWuWaGoEndGridT UnPack()
	{
		IWuWaGoEndGridT wuWaGoEndGridT = new IWuWaGoEndGridT();
		UnPackTo(wuWaGoEndGridT);
		return wuWaGoEndGridT;
	}

	public void UnPackTo(IWuWaGoEndGridT _o)
	{
		_o.Type = Type;
		_o.LinkData = (LinkData.HasValue ? LinkData.Value.UnPack() : null);
	}

	public static Offset<IWuWaGoEndGrid> Pack(FlatBufferBuilder builder, IWuWaGoEndGridT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoEndGrid(builder, _o.Type, _o.LinkData);
	}
}
