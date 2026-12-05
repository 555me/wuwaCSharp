using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHoldingHandsCharacterType_UnionUnion
{
	public ICheckHoldingHandsCharacterType_Union Type { get; set; }

	public object Value { get; set; }

	public ICheckHoldingHandsCharacterType_UnionUnion()
	{
		Type = ICheckHoldingHandsCharacterType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICheckHoldingHandsCharacterTypeT AsICheckHoldingHandsCharacterType()
	{
		return As<ICheckHoldingHandsCharacterTypeT>();
	}

	public static ICheckHoldingHandsCharacterType_UnionUnion FromICheckHoldingHandsCharacterType(ICheckHoldingHandsCharacterTypeT _icheckholdinghandscharactertype)
	{
		return new ICheckHoldingHandsCharacterType_UnionUnion
		{
			Type = ICheckHoldingHandsCharacterType_Union.ICheckHoldingHandsCharacterType,
			Value = _icheckholdinghandscharactertype
		};
	}

	public ICheckIsPlayerHoldingHandsT AsICheckIsPlayerHoldingHands()
	{
		return As<ICheckIsPlayerHoldingHandsT>();
	}

	public static ICheckHoldingHandsCharacterType_UnionUnion FromICheckIsPlayerHoldingHands(ICheckIsPlayerHoldingHandsT _icheckisplayerholdinghands)
	{
		return new ICheckHoldingHandsCharacterType_UnionUnion
		{
			Type = ICheckHoldingHandsCharacterType_Union.ICheckIsPlayerHoldingHands,
			Value = _icheckisplayerholdinghands
		};
	}

	public ICheckIsEntityHoldingHandsT AsICheckIsEntityHoldingHands()
	{
		return As<ICheckIsEntityHoldingHandsT>();
	}

	public static ICheckHoldingHandsCharacterType_UnionUnion FromICheckIsEntityHoldingHands(ICheckIsEntityHoldingHandsT _icheckisentityholdinghands)
	{
		return new ICheckHoldingHandsCharacterType_UnionUnion
		{
			Type = ICheckHoldingHandsCharacterType_Union.ICheckIsEntityHoldingHands,
			Value = _icheckisentityholdinghands
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICheckHoldingHandsCharacterType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICheckHoldingHandsCharacterType_Union.ICheckHoldingHandsCharacterType => ICheckHoldingHandsCharacterType.Pack(builder, _o.AsICheckHoldingHandsCharacterType()).Value, 
			ICheckHoldingHandsCharacterType_Union.ICheckIsPlayerHoldingHands => ICheckIsPlayerHoldingHands.Pack(builder, _o.AsICheckIsPlayerHoldingHands()).Value, 
			ICheckHoldingHandsCharacterType_Union.ICheckIsEntityHoldingHands => ICheckIsEntityHoldingHands.Pack(builder, _o.AsICheckIsEntityHoldingHands()).Value, 
			_ => 0, 
		};
	}
}
