using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResumeSystemRewardPopupType_UnionUnion
{
	public IResumeSystemRewardPopupType_Union Type { get; set; }

	public object Value { get; set; }

	public IResumeSystemRewardPopupType_UnionUnion()
	{
		Type = IResumeSystemRewardPopupType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResumeSystemRewardPopupTypeT AsIResumeSystemRewardPopupType()
	{
		return As<IResumeSystemRewardPopupTypeT>();
	}

	public static IResumeSystemRewardPopupType_UnionUnion FromIResumeSystemRewardPopupType(IResumeSystemRewardPopupTypeT _iresumesystemrewardpopuptype)
	{
		return new IResumeSystemRewardPopupType_UnionUnion
		{
			Type = IResumeSystemRewardPopupType_Union.IResumeSystemRewardPopupType,
			Value = _iresumesystemrewardpopuptype
		};
	}

	public IResumeGiantDeliveryRewardPopupT AsIResumeGiantDeliveryRewardPopup()
	{
		return As<IResumeGiantDeliveryRewardPopupT>();
	}

	public static IResumeSystemRewardPopupType_UnionUnion FromIResumeGiantDeliveryRewardPopup(IResumeGiantDeliveryRewardPopupT _iresumegiantdeliveryrewardpopup)
	{
		return new IResumeSystemRewardPopupType_UnionUnion
		{
			Type = IResumeSystemRewardPopupType_Union.IResumeGiantDeliveryRewardPopup,
			Value = _iresumegiantdeliveryrewardpopup
		};
	}

	public static int Pack(FlatBufferBuilder builder, IResumeSystemRewardPopupType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IResumeSystemRewardPopupType_Union.IResumeSystemRewardPopupType => IResumeSystemRewardPopupType.Pack(builder, _o.AsIResumeSystemRewardPopupType()).Value, 
			IResumeSystemRewardPopupType_Union.IResumeGiantDeliveryRewardPopup => IResumeGiantDeliveryRewardPopup.Pack(builder, _o.AsIResumeGiantDeliveryRewardPopup()).Value, 
			_ => 0, 
		};
	}
}
