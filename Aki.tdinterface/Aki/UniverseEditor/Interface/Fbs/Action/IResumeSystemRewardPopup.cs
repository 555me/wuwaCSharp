using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResumeSystemRewardPopup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IResumeGiantDeliveryRewardPopup? SystemType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IResumeGiantDeliveryRewardPopup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResumeSystemRewardPopup GetRootAsIResumeSystemRewardPopup(ByteBuffer _bb)
	{
		return GetRootAsIResumeSystemRewardPopup(_bb, default);
	}

	public static IResumeSystemRewardPopup GetRootAsIResumeSystemRewardPopup(ByteBuffer _bb, IResumeSystemRewardPopup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResumeSystemRewardPopup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResumeSystemRewardPopup> CreateIResumeSystemRewardPopup(FlatBufferBuilder builder, Offset<IResumeGiantDeliveryRewardPopup> SystemTypeOffset = default(Offset<IResumeGiantDeliveryRewardPopup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSystemType(builder, SystemTypeOffset);
		return EndIResumeSystemRewardPopup(builder);
	}

	public static void StartIResumeSystemRewardPopup(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSystemType(FlatBufferBuilder builder, Offset<IResumeGiantDeliveryRewardPopup> systemTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, systemTypeOffset.Value, 0);
	}

	public static Offset<IResumeSystemRewardPopup> EndIResumeSystemRewardPopup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResumeSystemRewardPopup>(builder.EndTable());
	}

	public IResumeSystemRewardPopupT UnPack()
	{
		IResumeSystemRewardPopupT resumeSystemRewardPopupT = new IResumeSystemRewardPopupT();
		UnPackTo(resumeSystemRewardPopupT);
		return resumeSystemRewardPopupT;
	}

	public void UnPackTo(IResumeSystemRewardPopupT _o)
	{
		_o.SystemType = (SystemType.HasValue ? SystemType.Value.UnPack() : null);
	}

	public static Offset<IResumeSystemRewardPopup> Pack(FlatBufferBuilder builder, IResumeSystemRewardPopupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IResumeGiantDeliveryRewardPopup> systemTypeOffset = ((_o.SystemType == null) ? default(Offset<IResumeGiantDeliveryRewardPopup>) : IResumeGiantDeliveryRewardPopup.Pack(builder, _o.SystemType));
		return CreateIResumeSystemRewardPopup(builder, systemTypeOffset);
	}
}
