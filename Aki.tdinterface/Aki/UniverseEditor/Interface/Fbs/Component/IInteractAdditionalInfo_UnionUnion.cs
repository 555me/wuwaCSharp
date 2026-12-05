using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractAdditionalInfo_UnionUnion
{
	public IInteractAdditionalInfo_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractAdditionalInfo_UnionUnion()
	{
		Type = IInteractAdditionalInfo_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractAdditionalInfoT AsIInteractAdditionalInfo()
	{
		return As<IInteractAdditionalInfoT>();
	}

	public static IInteractAdditionalInfo_UnionUnion FromIInteractAdditionalInfo(IInteractAdditionalInfoT _iinteractadditionalinfo)
	{
		return new IInteractAdditionalInfo_UnionUnion
		{
			Type = IInteractAdditionalInfo_Union.IInteractAdditionalInfo,
			Value = _iinteractadditionalinfo
		};
	}

	public IFishingPointAdditionalInfoT AsIFishingPointAdditionalInfo()
	{
		return As<IFishingPointAdditionalInfoT>();
	}

	public static IInteractAdditionalInfo_UnionUnion FromIFishingPointAdditionalInfo(IFishingPointAdditionalInfoT _ifishingpointadditionalinfo)
	{
		return new IInteractAdditionalInfo_UnionUnion
		{
			Type = IInteractAdditionalInfo_Union.IFishingPointAdditionalInfo,
			Value = _ifishingpointadditionalinfo
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractAdditionalInfo_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractAdditionalInfo_Union.IInteractAdditionalInfo => IInteractAdditionalInfo.Pack(builder, _o.AsIInteractAdditionalInfo()).Value, 
			IInteractAdditionalInfo_Union.IFishingPointAdditionalInfo => IFishingPointAdditionalInfo.Pack(builder, _o.AsIFishingPointAdditionalInfo()).Value, 
			_ => 0, 
		};
	}
}
