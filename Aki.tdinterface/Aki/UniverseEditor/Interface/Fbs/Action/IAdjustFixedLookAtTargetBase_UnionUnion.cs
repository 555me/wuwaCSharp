using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustFixedLookAtTargetBase_UnionUnion
{
	public IAdjustFixedLookAtTargetBase_Union Type { get; set; }

	public object Value { get; set; }

	public IAdjustFixedLookAtTargetBase_UnionUnion()
	{
		Type = IAdjustFixedLookAtTargetBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAdjustFixedLookAtTargetBaseT AsIAdjustFixedLookAtTargetBase()
	{
		return As<IAdjustFixedLookAtTargetBaseT>();
	}

	public static IAdjustFixedLookAtTargetBase_UnionUnion FromIAdjustFixedLookAtTargetBase(IAdjustFixedLookAtTargetBaseT _iadjustfixedlookattargetbase)
	{
		return new IAdjustFixedLookAtTargetBase_UnionUnion
		{
			Type = IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetBase,
			Value = _iadjustfixedlookattargetbase
		};
	}

	public IAdjustFixedLookAtTargetRangeEntityT AsIAdjustFixedLookAtTargetRangeEntity()
	{
		return As<IAdjustFixedLookAtTargetRangeEntityT>();
	}

	public static IAdjustFixedLookAtTargetBase_UnionUnion FromIAdjustFixedLookAtTargetRangeEntity(IAdjustFixedLookAtTargetRangeEntityT _iadjustfixedlookattargetrangeentity)
	{
		return new IAdjustFixedLookAtTargetBase_UnionUnion
		{
			Type = IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetRangeEntity,
			Value = _iadjustfixedlookattargetrangeentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAdjustFixedLookAtTargetBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetBase => IAdjustFixedLookAtTargetBase.Pack(builder, _o.AsIAdjustFixedLookAtTargetBase()).Value, 
			IAdjustFixedLookAtTargetBase_Union.IAdjustFixedLookAtTargetRangeEntity => IAdjustFixedLookAtTargetRangeEntity.Pack(builder, _o.AsIAdjustFixedLookAtTargetRangeEntity()).Value, 
			_ => 0, 
		};
	}
}
