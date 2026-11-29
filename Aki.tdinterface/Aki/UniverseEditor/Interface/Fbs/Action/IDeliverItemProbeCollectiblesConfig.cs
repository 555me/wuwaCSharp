using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDeliverItemProbeCollectiblesConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IHandInItemViewStyle? ViewStyle
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IHandInItemViewStyle).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CollectiblesDetectionId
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

	public static IDeliverItemProbeCollectiblesConfig GetRootAsIDeliverItemProbeCollectiblesConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeliverItemProbeCollectiblesConfig(_bb, default);
	}

	public static IDeliverItemProbeCollectiblesConfig GetRootAsIDeliverItemProbeCollectiblesConfig(ByteBuffer _bb, IDeliverItemProbeCollectiblesConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeliverItemProbeCollectiblesConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDeliverItemProbeCollectiblesConfig> CreateIDeliverItemProbeCollectiblesConfig(FlatBufferBuilder builder, Offset<IHandInItemViewStyle> ViewStyleOffset = default(Offset<IHandInItemViewStyle>), int CollectiblesDetectionId = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCollectiblesDetectionId(builder, CollectiblesDetectionId);
		AddViewStyle(builder, ViewStyleOffset);
		return EndIDeliverItemProbeCollectiblesConfig(builder);
	}

	public static void StartIDeliverItemProbeCollectiblesConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddViewStyle(FlatBufferBuilder builder, Offset<IHandInItemViewStyle> viewStyleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, viewStyleOffset.Value, 0);
	}

	public static void AddCollectiblesDetectionId(FlatBufferBuilder builder, int collectiblesDetectionId)
	{
		builder.AddInt(1, collectiblesDetectionId, 0);
	}

	public static Offset<IDeliverItemProbeCollectiblesConfig> EndIDeliverItemProbeCollectiblesConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDeliverItemProbeCollectiblesConfig>(builder.EndTable());
	}

	public IDeliverItemProbeCollectiblesConfigT UnPack()
	{
		IDeliverItemProbeCollectiblesConfigT deliverItemProbeCollectiblesConfigT = new IDeliverItemProbeCollectiblesConfigT();
		UnPackTo(deliverItemProbeCollectiblesConfigT);
		return deliverItemProbeCollectiblesConfigT;
	}

	public void UnPackTo(IDeliverItemProbeCollectiblesConfigT _o)
	{
		_o.ViewStyle = (ViewStyle.HasValue ? ViewStyle.Value.UnPack() : null);
		_o.CollectiblesDetectionId = CollectiblesDetectionId;
	}

	public static Offset<IDeliverItemProbeCollectiblesConfig> Pack(FlatBufferBuilder builder, IDeliverItemProbeCollectiblesConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHandInItemViewStyle> viewStyleOffset = ((_o.ViewStyle == null) ? default(Offset<IHandInItemViewStyle>) : IHandInItemViewStyle.Pack(builder, _o.ViewStyle));
		return CreateIDeliverItemProbeCollectiblesConfig(builder, viewStyleOffset, _o.CollectiblesDetectionId);
	}
}
