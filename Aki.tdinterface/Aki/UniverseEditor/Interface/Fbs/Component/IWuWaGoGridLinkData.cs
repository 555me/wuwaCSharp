using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoGridLinkData : IFlatbufferObject
{
	private Struct __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoGridLinkType GridLinkType => (EWuWaGoGridLinkType)__p.bb.Get(__p.bb_pos);

	public EWuWaGoGridRotationType RotationType => (EWuWaGoGridRotationType)__p.bb.Get(__p.bb_pos + 1);

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Struct(_i, _bb);
	}

	public IWuWaGoGridLinkData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoGridLinkData> CreateIWuWaGoGridLinkData(FlatBufferBuilder builder, EWuWaGoGridLinkType GridLinkType, EWuWaGoGridRotationType RotationType)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		builder.Prep(1, 2);
		builder.PutByte((byte)RotationType);
		builder.PutByte((byte)GridLinkType);
		return new Offset<IWuWaGoGridLinkData>(builder.Offset);
	}

	public IWuWaGoGridLinkDataT UnPack()
	{
		IWuWaGoGridLinkDataT wuWaGoGridLinkDataT = new IWuWaGoGridLinkDataT();
		UnPackTo(wuWaGoGridLinkDataT);
		return wuWaGoGridLinkDataT;
	}

	public void UnPackTo(IWuWaGoGridLinkDataT _o)
	{
		_o.GridLinkType = GridLinkType;
		_o.RotationType = RotationType;
	}

	public static Offset<IWuWaGoGridLinkData> Pack(FlatBufferBuilder builder, IWuWaGoGridLinkDataT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWuWaGoGridLinkData(builder, _o.GridLinkType, _o.RotationType);
	}
}
