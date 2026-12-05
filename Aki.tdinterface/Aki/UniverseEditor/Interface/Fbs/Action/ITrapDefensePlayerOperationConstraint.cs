using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITrapDefensePlayerOperationConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrapDefensePlayerOperationType DisableOperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrapDefensePlayerOperationType.NONE;
			}
			return (TTrapDefensePlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsConstrained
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrapDefensePlayerOperationConstraint GetRootAsITrapDefensePlayerOperationConstraint(ByteBuffer _bb)
	{
		return GetRootAsITrapDefensePlayerOperationConstraint(_bb, default);
	}

	public static ITrapDefensePlayerOperationConstraint GetRootAsITrapDefensePlayerOperationConstraint(ByteBuffer _bb, ITrapDefensePlayerOperationConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefensePlayerOperationConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? DisableOperation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITrapDefensePlayerOperationConstructTrap DisableOperationAsITrapDefensePlayerOperationConstructTrap()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationConstructTrap>().Value;
	}

	public ITrapDefensePlayerOperationRecycleTrap DisableOperationAsITrapDefensePlayerOperationRecycleTrap()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationRecycleTrap>().Value;
	}

	public ITrapDefensePlayerOperationSpawnMonster DisableOperationAsITrapDefensePlayerOperationSpawnMonster()
	{
		return this.DisableOperation<ITrapDefensePlayerOperationSpawnMonster>().Value;
	}

	public Span<byte> GetTidPromptTxtBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidPromptTxtArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ITrapDefensePlayerOperationConstraint> CreateITrapDefensePlayerOperationConstraint(FlatBufferBuilder builder, TTrapDefensePlayerOperationType DisableOperation_type = TTrapDefensePlayerOperationType.NONE, int DisableOperationOffset = 0, bool IsConstrained = false, StringOffset TidPromptTxtOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTidPromptTxt(builder, TidPromptTxtOffset);
		AddDisableOperation(builder, DisableOperationOffset);
		AddIsConstrained(builder, IsConstrained);
		AddDisableOperationType(builder, DisableOperation_type);
		return EndITrapDefensePlayerOperationConstraint(builder);
	}

	public static void StartITrapDefensePlayerOperationConstraint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisableOperationType(FlatBufferBuilder builder, TTrapDefensePlayerOperationType disableOperationType)
	{
		builder.AddByte(0, (byte)disableOperationType, (byte)0);
	}

	public static void AddDisableOperation(FlatBufferBuilder builder, int disableOperationOffset)
	{
		builder.AddOffset(1, disableOperationOffset, 0);
	}

	public static void AddIsConstrained(FlatBufferBuilder builder, bool isConstrained)
	{
		builder.AddBool(2, isConstrained, false);
	}

	public static void AddTidPromptTxt(FlatBufferBuilder builder, StringOffset tidPromptTxtOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidPromptTxtOffset.Value, 0);
	}

	public static Offset<ITrapDefensePlayerOperationConstraint> EndITrapDefensePlayerOperationConstraint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefensePlayerOperationConstraint>(builder.EndTable());
	}

	public ITrapDefensePlayerOperationConstraintT UnPack()
	{
		ITrapDefensePlayerOperationConstraintT trapDefensePlayerOperationConstraintT = new ITrapDefensePlayerOperationConstraintT();
		UnPackTo(trapDefensePlayerOperationConstraintT);
		return trapDefensePlayerOperationConstraintT;
	}

	public void UnPackTo(ITrapDefensePlayerOperationConstraintT _o)
	{
		_o.DisableOperation = new TTrapDefensePlayerOperationTypeUnion();
		_o.DisableOperation.Type = DisableOperationType;
		switch (DisableOperationType)
		{
		case TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationConstructTrap:
			_o.DisableOperation.Value = (this.DisableOperation<ITrapDefensePlayerOperationConstructTrap>().HasValue ? this.DisableOperation<ITrapDefensePlayerOperationConstructTrap>().Value.UnPack() : null);
			break;
		case TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationRecycleTrap:
			_o.DisableOperation.Value = (this.DisableOperation<ITrapDefensePlayerOperationRecycleTrap>().HasValue ? this.DisableOperation<ITrapDefensePlayerOperationRecycleTrap>().Value.UnPack() : null);
			break;
		case TTrapDefensePlayerOperationType.ITrapDefensePlayerOperationSpawnMonster:
			_o.DisableOperation.Value = (this.DisableOperation<ITrapDefensePlayerOperationSpawnMonster>().HasValue ? this.DisableOperation<ITrapDefensePlayerOperationSpawnMonster>().Value.UnPack() : null);
			break;
		}
		_o.IsConstrained = IsConstrained;
		_o.TidPromptTxt = TidPromptTxt;
	}

	public static Offset<ITrapDefensePlayerOperationConstraint> Pack(FlatBufferBuilder builder, ITrapDefensePlayerOperationConstraintT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTrapDefensePlayerOperationType disableOperation_type = ((_o.DisableOperation != null) ? _o.DisableOperation.Type : TTrapDefensePlayerOperationType.NONE);
		int disableOperationOffset = ((_o.DisableOperation != null) ? TTrapDefensePlayerOperationTypeUnion.Pack(builder, _o.DisableOperation) : 0);
		StringOffset tidPromptTxtOffset = ((_o.TidPromptTxt == null) ? default(StringOffset) : builder.CreateString(_o.TidPromptTxt));
		return CreateITrapDefensePlayerOperationConstraint(builder, disableOperation_type, disableOperationOffset, _o.IsConstrained, tidPromptTxtOffset);
	}
}
