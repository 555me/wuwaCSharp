using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IConditionReturnPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TFastReturnPos PosType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFastReturnPos.NONE;
			}
			return (TFastReturnPos)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionReturnPos GetRootAsIConditionReturnPos(ByteBuffer _bb)
	{
		return GetRootAsIConditionReturnPos(_bb, default);
	}

	public static IConditionReturnPos GetRootAsIConditionReturnPos(ByteBuffer _bb, IConditionReturnPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionReturnPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pos<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFastReturnEntityPos PosAsIFastReturnEntityPos()
	{
		return this.Pos<IFastReturnEntityPos>().Value;
	}

	public IFastReturnGravityEntityPos PosAsIFastReturnGravityEntityPos()
	{
		return this.Pos<IFastReturnGravityEntityPos>().Value;
	}

	public static Offset<IConditionReturnPos> CreateIConditionReturnPos(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TFastReturnPos Pos_type = TFastReturnPos.NONE, int PosOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPos(builder, PosOffset);
		AddCondition(builder, ConditionOffset);
		AddPosType(builder, Pos_type);
		return EndIConditionReturnPos(builder);
	}

	public static void StartIConditionReturnPos(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddPosType(FlatBufferBuilder builder, TFastReturnPos posType)
	{
		builder.AddByte(1, (byte)posType, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, int posOffset)
	{
		builder.AddOffset(2, posOffset, 0);
	}

	public static Offset<IConditionReturnPos> EndIConditionReturnPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionReturnPos>(builder.EndTable());
	}

	public IConditionReturnPosT UnPack()
	{
		IConditionReturnPosT conditionReturnPosT = new IConditionReturnPosT();
		UnPackTo(conditionReturnPosT);
		return conditionReturnPosT;
	}

	public void UnPackTo(IConditionReturnPosT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Pos = new TFastReturnPosUnion();
		_o.Pos.Type = PosType;
		switch (PosType)
		{
		case TFastReturnPos.IFastReturnEntityPos:
			_o.Pos.Value = (this.Pos<IFastReturnEntityPos>().HasValue ? this.Pos<IFastReturnEntityPos>().Value.UnPack() : null);
			break;
		case TFastReturnPos.IFastReturnGravityEntityPos:
			_o.Pos.Value = (this.Pos<IFastReturnGravityEntityPos>().HasValue ? this.Pos<IFastReturnGravityEntityPos>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IConditionReturnPos> Pack(FlatBufferBuilder builder, IConditionReturnPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TFastReturnPos pos_type = ((_o.Pos != null) ? _o.Pos.Type : TFastReturnPos.NONE);
		int posOffset = ((_o.Pos != null) ? TFastReturnPosUnion.Pack(builder, _o.Pos) : 0);
		return CreateIConditionReturnPos(builder, conditionOffset, pos_type, posOffset);
	}
}
