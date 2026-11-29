using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResumeGiantDeliveryRewardPopup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESystemType.Shop;
			}
			return (ESystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResumeGiantDeliveryRewardPopup GetRootAsIResumeGiantDeliveryRewardPopup(ByteBuffer _bb)
	{
		return GetRootAsIResumeGiantDeliveryRewardPopup(_bb, default);
	}

	public static IResumeGiantDeliveryRewardPopup GetRootAsIResumeGiantDeliveryRewardPopup(ByteBuffer _bb, IResumeGiantDeliveryRewardPopup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResumeGiantDeliveryRewardPopup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResumeGiantDeliveryRewardPopup> CreateIResumeGiantDeliveryRewardPopup(FlatBufferBuilder builder, ESystemType Type = ESystemType.Shop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIResumeGiantDeliveryRewardPopup(builder);
	}

	public static void StartIResumeGiantDeliveryRewardPopup(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IResumeGiantDeliveryRewardPopup> EndIResumeGiantDeliveryRewardPopup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResumeGiantDeliveryRewardPopup>(builder.EndTable());
	}

	public IResumeGiantDeliveryRewardPopupT UnPack()
	{
		IResumeGiantDeliveryRewardPopupT resumeGiantDeliveryRewardPopupT = new IResumeGiantDeliveryRewardPopupT();
		UnPackTo(resumeGiantDeliveryRewardPopupT);
		return resumeGiantDeliveryRewardPopupT;
	}

	public void UnPackTo(IResumeGiantDeliveryRewardPopupT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IResumeGiantDeliveryRewardPopup> Pack(FlatBufferBuilder builder, IResumeGiantDeliveryRewardPopupT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIResumeGiantDeliveryRewardPopup(builder, _o.Type);
	}
}
