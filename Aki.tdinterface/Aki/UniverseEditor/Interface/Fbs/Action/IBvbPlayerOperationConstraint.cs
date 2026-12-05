using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBvbPlayerOperationConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TBvbPlayerOperationType EnableOperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TBvbPlayerOperationType.NONE;
			}
			return (TBvbPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsTheLast
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidPromptTxt
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbPlayerOperationConstraint GetRootAsIBvbPlayerOperationConstraint(ByteBuffer _bb)
	{
		return GetRootAsIBvbPlayerOperationConstraint(_bb, default);
	}

	public static IBvbPlayerOperationConstraint GetRootAsIBvbPlayerOperationConstraint(ByteBuffer _bb, IBvbPlayerOperationConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbPlayerOperationConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EnableOperation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBvbChangeBoardCard EnableOperationAsIBvbChangeBoardCard()
	{
		return this.EnableOperation<IBvbChangeBoardCard>().Value;
	}

	public IBvbChangeHandCard EnableOperationAsIBvbChangeHandCard()
	{
		return this.EnableOperation<IBvbChangeHandCard>().Value;
	}

	public IBvbDeploy EnableOperationAsIBvbDeploy()
	{
		return this.EnableOperation<IBvbDeploy>().Value;
	}

	public IBvbEndTurn EnableOperationAsIBvbEndTurn()
	{
		return this.EnableOperation<IBvbEndTurn>().Value;
	}

	public IBvbEvolution EnableOperationAsIBvbEvolution()
	{
		return this.EnableOperation<IBvbEvolution>().Value;
	}

	public IBvbRecycleBoardCard EnableOperationAsIBvbRecycleBoardCard()
	{
		return this.EnableOperation<IBvbRecycleBoardCard>().Value;
	}

	public IBvbRecycleHandCard EnableOperationAsIBvbRecycleHandCard()
	{
		return this.EnableOperation<IBvbRecycleHandCard>().Value;
	}

	public IBvbSelectCard EnableOperationAsIBvbSelectCard()
	{
		return this.EnableOperation<IBvbSelectCard>().Value;
	}

	public IBvbUseFieldCardSkill EnableOperationAsIBvbUseFieldCardSkill()
	{
		return this.EnableOperation<IBvbUseFieldCardSkill>().Value;
	}

	public IBvbUseItemCardSkill EnableOperationAsIBvbUseItemCardSkill()
	{
		return this.EnableOperation<IBvbUseItemCardSkill>().Value;
	}

	public Span<byte> GetTidPromptTxtBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidPromptTxtArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IBvbPlayerOperationConstraint> CreateIBvbPlayerOperationConstraint(FlatBufferBuilder builder, TBvbPlayerOperationType EnableOperation_type = TBvbPlayerOperationType.NONE, int EnableOperationOffset = 0, bool IsTheLast = false, StringOffset TidPromptTxtOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTidPromptTxt(builder, TidPromptTxtOffset);
		AddEnableOperation(builder, EnableOperationOffset);
		AddNullMask(builder, NullMask);
		AddIsTheLast(builder, IsTheLast);
		AddEnableOperationType(builder, EnableOperation_type);
		return EndIBvbPlayerOperationConstraint(builder);
	}

	public static void StartIBvbPlayerOperationConstraint(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEnableOperationType(FlatBufferBuilder builder, TBvbPlayerOperationType enableOperationType)
	{
		builder.AddByte(0, (byte)enableOperationType, (byte)0);
	}

	public static void AddEnableOperation(FlatBufferBuilder builder, int enableOperationOffset)
	{
		builder.AddOffset(1, enableOperationOffset, 0);
	}

	public static void AddIsTheLast(FlatBufferBuilder builder, bool isTheLast)
	{
		builder.AddBool(2, isTheLast, false);
	}

	public static void AddTidPromptTxt(FlatBufferBuilder builder, StringOffset tidPromptTxtOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidPromptTxtOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IBvbPlayerOperationConstraint> EndIBvbPlayerOperationConstraint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbPlayerOperationConstraint>(builder.EndTable());
	}

	public IBvbPlayerOperationConstraintT UnPack()
	{
		IBvbPlayerOperationConstraintT bvbPlayerOperationConstraintT = new IBvbPlayerOperationConstraintT();
		UnPackTo(bvbPlayerOperationConstraintT);
		return bvbPlayerOperationConstraintT;
	}

	public void UnPackTo(IBvbPlayerOperationConstraintT _o)
	{
		_o.EnableOperation = new TBvbPlayerOperationTypeUnion();
		_o.EnableOperation.Type = EnableOperationType;
		switch (EnableOperationType)
		{
		case TBvbPlayerOperationType.IBvbChangeBoardCard:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbChangeBoardCard>().HasValue ? this.EnableOperation<IBvbChangeBoardCard>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbChangeHandCard:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbChangeHandCard>().HasValue ? this.EnableOperation<IBvbChangeHandCard>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbDeploy:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbDeploy>().HasValue ? this.EnableOperation<IBvbDeploy>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbEndTurn:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbEndTurn>().HasValue ? this.EnableOperation<IBvbEndTurn>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbEvolution:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbEvolution>().HasValue ? this.EnableOperation<IBvbEvolution>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbRecycleBoardCard:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbRecycleBoardCard>().HasValue ? this.EnableOperation<IBvbRecycleBoardCard>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbRecycleHandCard:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbRecycleHandCard>().HasValue ? this.EnableOperation<IBvbRecycleHandCard>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbSelectCard:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbSelectCard>().HasValue ? this.EnableOperation<IBvbSelectCard>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbUseFieldCardSkill:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbUseFieldCardSkill>().HasValue ? this.EnableOperation<IBvbUseFieldCardSkill>().Value.UnPack() : null);
			break;
		case TBvbPlayerOperationType.IBvbUseItemCardSkill:
			_o.EnableOperation.Value = (this.EnableOperation<IBvbUseItemCardSkill>().HasValue ? this.EnableOperation<IBvbUseItemCardSkill>().Value.UnPack() : null);
			break;
		}
		_o.IsTheLast = IsTheLast;
		_o.TidPromptTxt = TidPromptTxt;
		_o.NullMask = NullMask;
	}

	public static Offset<IBvbPlayerOperationConstraint> Pack(FlatBufferBuilder builder, IBvbPlayerOperationConstraintT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TBvbPlayerOperationType enableOperation_type = ((_o.EnableOperation != null) ? _o.EnableOperation.Type : TBvbPlayerOperationType.NONE);
		int enableOperationOffset = ((_o.EnableOperation != null) ? TBvbPlayerOperationTypeUnion.Pack(builder, _o.EnableOperation) : 0);
		StringOffset tidPromptTxtOffset = ((_o.TidPromptTxt == null) ? default(StringOffset) : builder.CreateString(_o.TidPromptTxt));
		return CreateIBvbPlayerOperationConstraint(builder, enableOperation_type, enableOperationOffset, _o.IsTheLast, tidPromptTxtOffset, _o.NullMask);
	}
}
