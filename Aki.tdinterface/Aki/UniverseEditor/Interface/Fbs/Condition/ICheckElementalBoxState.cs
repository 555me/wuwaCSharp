using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckElementalBoxState : IFlatbufferObject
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

	public TElementalBoxStateTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TElementalBoxStateTarget.NONE;
			}
			return (TElementalBoxStateTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckElementalBoxState GetRootAsICheckElementalBoxState(ByteBuffer _bb)
	{
		return GetRootAsICheckElementalBoxState(_bb, default);
	}

	public static ICheckElementalBoxState GetRootAsICheckElementalBoxState(ByteBuffer _bb, ICheckElementalBoxState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckElementalBoxState __assign(int _i, ByteBuffer _bb)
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

	public IElementalBoxStateFoundationSelfTarget TargetAsIElementalBoxStateFoundationSelfTarget()
	{
		return this.Target<IElementalBoxStateFoundationSelfTarget>().Value;
	}

	public IElementalBoxStateFoundationTarget TargetAsIElementalBoxStateFoundationTarget()
	{
		return this.Target<IElementalBoxStateFoundationTarget>().Value;
	}

	public IElementalBoxStatePlayerTarget TargetAsIElementalBoxStatePlayerTarget()
	{
		return this.Target<IElementalBoxStatePlayerTarget>().Value;
	}

	public IElementalBoxStateSpecifiedTarget TargetAsIElementalBoxStateSpecifiedTarget()
	{
		return this.Target<IElementalBoxStateSpecifiedTarget>().Value;
	}

	public static Offset<ICheckElementalBoxState> CreateICheckElementalBoxState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, TElementalBoxStateTarget Target_type = TElementalBoxStateTarget.NONE, int TargetOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndICheckElementalBoxState(builder);
	}

	public static void StartICheckElementalBoxState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TElementalBoxStateTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static Offset<ICheckElementalBoxState> EndICheckElementalBoxState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckElementalBoxState>(builder.EndTable());
	}

	public ICheckElementalBoxStateT UnPack()
	{
		ICheckElementalBoxStateT checkElementalBoxStateT = new ICheckElementalBoxStateT();
		UnPackTo(checkElementalBoxStateT);
		return checkElementalBoxStateT;
	}

	public void UnPackTo(ICheckElementalBoxStateT _o)
	{
		_o.Type = Type;
		_o.Target = new TElementalBoxStateTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TElementalBoxStateTarget.IElementalBoxStateFoundationSelfTarget:
			_o.Target.Value = (this.Target<IElementalBoxStateFoundationSelfTarget>().HasValue ? this.Target<IElementalBoxStateFoundationSelfTarget>().Value.UnPack() : null);
			break;
		case TElementalBoxStateTarget.IElementalBoxStateFoundationTarget:
			_o.Target.Value = (this.Target<IElementalBoxStateFoundationTarget>().HasValue ? this.Target<IElementalBoxStateFoundationTarget>().Value.UnPack() : null);
			break;
		case TElementalBoxStateTarget.IElementalBoxStatePlayerTarget:
			_o.Target.Value = (this.Target<IElementalBoxStatePlayerTarget>().HasValue ? this.Target<IElementalBoxStatePlayerTarget>().Value.UnPack() : null);
			break;
		case TElementalBoxStateTarget.IElementalBoxStateSpecifiedTarget:
			_o.Target.Value = (this.Target<IElementalBoxStateSpecifiedTarget>().HasValue ? this.Target<IElementalBoxStateSpecifiedTarget>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckElementalBoxState> Pack(FlatBufferBuilder builder, ICheckElementalBoxStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TElementalBoxStateTarget target_type = ((_o.Target != null) ? _o.Target.Type : TElementalBoxStateTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TElementalBoxStateTargetUnion.Pack(builder, _o.Target) : 0);
		return CreateICheckElementalBoxState(builder, _o.Type, target_type, targetOffset);
	}
}
