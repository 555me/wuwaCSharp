using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeliverItemProbeCollectibleViewStyle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDeliverItemProbeCollectibleViewStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
			}
			return (EDeliverItemProbeCollectibleViewStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDeliverItemProbeCollectibleViewStyle GetRootAsIDeliverItemProbeCollectibleViewStyle(ByteBuffer _bb)
	{
		return GetRootAsIDeliverItemProbeCollectibleViewStyle(_bb, default);
	}

	public static IDeliverItemProbeCollectibleViewStyle GetRootAsIDeliverItemProbeCollectibleViewStyle(ByteBuffer _bb, IDeliverItemProbeCollectibleViewStyle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeliverItemProbeCollectibleViewStyle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeliverItemProbeCollectibleViewStyle> CreateIDeliverItemProbeCollectibleViewStyle(FlatBufferBuilder builder, EDeliverItemProbeCollectibleViewStyle Type = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDeliverItemProbeCollectibleViewStyle(builder);
	}

	public static void StartIDeliverItemProbeCollectibleViewStyle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDeliverItemProbeCollectibleViewStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDeliverItemProbeCollectibleViewStyle> EndIDeliverItemProbeCollectibleViewStyle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeliverItemProbeCollectibleViewStyle>(builder.EndTable());
	}

	public IDeliverItemProbeCollectibleViewStyleT UnPack()
	{
		IDeliverItemProbeCollectibleViewStyleT deliverItemProbeCollectibleViewStyleT = new IDeliverItemProbeCollectibleViewStyleT();
		UnPackTo(deliverItemProbeCollectibleViewStyleT);
		return deliverItemProbeCollectibleViewStyleT;
	}

	public void UnPackTo(IDeliverItemProbeCollectibleViewStyleT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDeliverItemProbeCollectibleViewStyle> Pack(FlatBufferBuilder builder, IDeliverItemProbeCollectibleViewStyleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDeliverItemProbeCollectibleViewStyle(builder, _o.Type);
	}
}
