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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ICheckIsCharacterHoldingHands> CreateICheckIsCharacterHoldingHands(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TCheckHoldingHandsCharacter Target_type = TCheckHoldingHandsCharacter.NONE, int TargetOffset = 0, bool IsHoldingHands = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTarget(builder, TargetOffset);
		AddIsHoldingHands(builder, IsHoldingHands);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICheckIsCharacterHoldingHands(builder);
	}

	public static void StartICheckIsCharacterHoldingHands(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCheckHoldingHandsCharacter targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddIsHoldingHands(FlatBufferBuilder builder, bool isHoldingHands)
	{
		builder.AddBool(3, isHoldingHands, false);
	}

	public static Offset<ICheckIsCharacterHoldingHands> EndICheckIsCharacterHoldingHands(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsCharacterHoldingHands>(builder.EndTable());
	}

	public ICheckIsCharacterHoldingHandsT UnPack()
	{
		ICheckIsCharacterHoldingHandsT checkIsCharacterHoldingHandsT = new ICheckIsCharacterHoldingHandsT();
		UnPackTo(checkIsCharacterHoldingHandsT);
		return checkIsCharacterHoldingHandsT;
	}

	public void UnPackTo(ICheckIsCharacterHoldingHandsT _o)
	{
		_o.Type = Type;
		_o.Target = new TCheckHoldingHandsCharacterUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCheckHoldingHandsCharacter.ICheckIsEntityHoldingHands:
			_o.Target.Value = (this.Target<ICheckIsEntityHoldingHands>().HasValue ? this.Target<ICheckIsEntityHoldingHands>().Value.UnPack() : null);
			break;
		case TCheckHoldingHandsCharacter.ICheckIsPlayerHoldingHands:
			_o.Target.Value = (this.Target<ICheckIsPlayerHoldingHands>().HasValue ? this.Target<ICheckIsPlayerHoldingHands>().Value.UnPack() : null);
			break;
		}
		_o.IsHoldingHands = IsHoldingHands;
	}

	public static Offset<ICheckIsCharacterHoldingHands> Pack(FlatBufferBuilder builder, ICheckIsCharacterHoldingHandsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCheckHoldingHandsCharacter target_type = ((_o.Target != null) ? _o.Target.Type : TCheckHoldingHandsCharacter.NONE);
		int targetOffset = ((_o.Target != null) ? TCheckHoldingHandsCharacterUnion.Pack(builder, _o.Target) : 0);
		return CreateICheckIsCharacterHoldingHands(builder, _o.Type, target_type, targetOffset, _o.IsHoldingHands);
	}
}
