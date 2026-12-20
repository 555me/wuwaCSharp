using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsCharacterHoldingHands : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCheckHoldingHandsCharacter TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckHoldingHandsCharacter.NONE;
			}
			return (TCheckHoldingHandsCharacter)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsHoldingHands
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static ICheckIsCharacterHoldingHands GetRootAsICheckIsCharacterHoldingHands(ByteBuffer _bb)
	{
		return GetRootAsICheckIsCharacterHoldingHands(_bb, default);
	}

	public static ICheckIsCharacterHoldingHands GetRootAsICheckIsCharacterHoldingHands(ByteBuffer _bb, ICheckIsCharacterHoldingHands obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsCharacterHoldingHands __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckIsEntityHoldingHands TargetAsICheckIsEntityHoldingHands()
	{
		return this.Target<ICheckIsEntityHoldingHands>().Value;
	}

	public ICheckIsPlayerHoldingHands TargetAsICheckIsPlayerHoldingHands()
	{
		return this.Target<ICheckIsPlayerHoldingHands>().Value;
	}
}
