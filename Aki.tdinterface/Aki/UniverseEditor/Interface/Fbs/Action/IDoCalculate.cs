using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDoCalculate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TVarValue Var1Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Op
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TVarValue Var2Type
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TVarValue.NONE;
			}
			return (TVarValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Result
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IDoCalculate GetRootAsIDoCalculate(ByteBuffer _bb)
	{
		return GetRootAsIDoCalculate(_bb, default);
	}

	public static IDoCalculate GetRootAsIDoCalculate(ByteBuffer _bb, IDoCalculate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoCalculate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Var1<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue Var1AsBooleanValue()
	{
		return this.Var1<BooleanValue>().Value;
	}

	public IntValue Var1AsIntValue()
	{
		return this.Var1<IntValue>().Value;
	}

	public FloatValue Var1AsFloatValue()
	{
		return this.Var1<FloatValue>().Value;
	}

	public StringValue Var1AsStringValue()
	{
		return this.Var1<StringValue>().Value;
	}

	public QuestStateValue Var1AsQuestStateValue()
	{
		return this.Var1<QuestStateValue>().Value;
	}

	public EntityValue Var1AsEntityValue()
	{
		return this.Var1<EntityValue>().Value;
	}

	public QuestValue Var1AsQuestValue()
	{
		return this.Var1<QuestValue>().Value;
	}

	public PrefabValue Var1AsPrefabValue()
	{
		return this.Var1<PrefabValue>().Value;
	}

	public TransformValue Var1AsTransformValue()
	{
		return this.Var1<TransformValue>().Value;
	}

	public Span<byte> GetOpBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetOpArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? Var2<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public BooleanValue Var2AsBooleanValue()
	{
		return this.Var2<BooleanValue>().Value;
	}

	public IntValue Var2AsIntValue()
	{
		return this.Var2<IntValue>().Value;
	}

	public FloatValue Var2AsFloatValue()
	{
		return this.Var2<FloatValue>().Value;
	}

	public StringValue Var2AsStringValue()
	{
		return this.Var2<StringValue>().Value;
	}

	public QuestStateValue Var2AsQuestStateValue()
	{
		return this.Var2<QuestStateValue>().Value;
	}

	public EntityValue Var2AsEntityValue()
	{
		return this.Var2<EntityValue>().Value;
	}

	public QuestValue Var2AsQuestValue()
	{
		return this.Var2<QuestValue>().Value;
	}

	public PrefabValue Var2AsPrefabValue()
	{
		return this.Var2<PrefabValue>().Value;
	}

	public TransformValue Var2AsTransformValue()
	{
		return this.Var2<TransformValue>().Value;
	}

	public Span<byte> GetResultBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetResultArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IDoCalculate> CreateIDoCalculate(FlatBufferBuilder builder, TVarValue Var1_type = TVarValue.NONE, int Var1Offset = 0, StringOffset OpOffset = default(StringOffset), TVarValue Var2_type = TVarValue.NONE, int Var2Offset = 0, StringOffset ResultOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddResult(builder, ResultOffset);
		AddVar2(builder, Var2Offset);
		AddOp(builder, OpOffset);
		AddVar1(builder, Var1Offset);
		AddVar2Type(builder, Var2_type);
		AddVar1Type(builder, Var1_type);
		return EndIDoCalculate(builder);
	}

	public static void StartIDoCalculate(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddVar1Type(FlatBufferBuilder builder, TVarValue var1Type)
	{
		builder.AddByte(0, (byte)var1Type, (byte)0);
	}

	public static void AddVar1(FlatBufferBuilder builder, int var1Offset)
	{
		builder.AddOffset(1, var1Offset, 0);
	}

	public static void AddOp(FlatBufferBuilder builder, StringOffset opOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, opOffset.Value, 0);
	}

	public static void AddVar2Type(FlatBufferBuilder builder, TVarValue var2Type)
	{
		builder.AddByte(3, (byte)var2Type, (byte)0);
	}

	public static void AddVar2(FlatBufferBuilder builder, int var2Offset)
	{
		builder.AddOffset(4, var2Offset, 0);
	}

	public static void AddResult(FlatBufferBuilder builder, StringOffset resultOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, resultOffset.Value, 0);
	}

	public static Offset<IDoCalculate> EndIDoCalculate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDoCalculate>(builder.EndTable());
	}

	public IDoCalculateT UnPack()
	{
		IDoCalculateT doCalculateT = new IDoCalculateT();
		UnPackTo(doCalculateT);
		return doCalculateT;
	}

	public void UnPackTo(IDoCalculateT _o)
	{
		_o.Var1 = new TVarValueUnion();
		_o.Var1.Type = Var1Type;
		switch (Var1Type)
		{
		case TVarValue.BooleanValue:
			_o.Var1.Value = (this.Var1<BooleanValue>().HasValue ? this.Var1<BooleanValue>().Value.UnPack() : null);
			break;
		case TVarValue.IntValue:
			_o.Var1.Value = (this.Var1<IntValue>().HasValue ? this.Var1<IntValue>().Value.UnPack() : null);
			break;
		case TVarValue.FloatValue:
			_o.Var1.Value = (this.Var1<FloatValue>().HasValue ? this.Var1<FloatValue>().Value.UnPack() : null);
			break;
		case TVarValue.StringValue:
			_o.Var1.Value = (this.Var1<StringValue>().HasValue ? this.Var1<StringValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestStateValue:
			_o.Var1.Value = (this.Var1<QuestStateValue>().HasValue ? this.Var1<QuestStateValue>().Value.UnPack() : null);
			break;
		case TVarValue.EntityValue:
			_o.Var1.Value = (this.Var1<EntityValue>().HasValue ? this.Var1<EntityValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestValue:
			_o.Var1.Value = (this.Var1<QuestValue>().HasValue ? this.Var1<QuestValue>().Value.UnPack() : null);
			break;
		case TVarValue.PrefabValue:
			_o.Var1.Value = (this.Var1<PrefabValue>().HasValue ? this.Var1<PrefabValue>().Value.UnPack() : null);
			break;
		case TVarValue.TransformValue:
			_o.Var1.Value = (this.Var1<TransformValue>().HasValue ? this.Var1<TransformValue>().Value.UnPack() : null);
			break;
		}
		_o.Op = Op;
		_o.Var2 = new TVarValueUnion();
		_o.Var2.Type = Var2Type;
		switch (Var2Type)
		{
		case TVarValue.BooleanValue:
			_o.Var2.Value = (this.Var2<BooleanValue>().HasValue ? this.Var2<BooleanValue>().Value.UnPack() : null);
			break;
		case TVarValue.IntValue:
			_o.Var2.Value = (this.Var2<IntValue>().HasValue ? this.Var2<IntValue>().Value.UnPack() : null);
			break;
		case TVarValue.FloatValue:
			_o.Var2.Value = (this.Var2<FloatValue>().HasValue ? this.Var2<FloatValue>().Value.UnPack() : null);
			break;
		case TVarValue.StringValue:
			_o.Var2.Value = (this.Var2<StringValue>().HasValue ? this.Var2<StringValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestStateValue:
			_o.Var2.Value = (this.Var2<QuestStateValue>().HasValue ? this.Var2<QuestStateValue>().Value.UnPack() : null);
			break;
		case TVarValue.EntityValue:
			_o.Var2.Value = (this.Var2<EntityValue>().HasValue ? this.Var2<EntityValue>().Value.UnPack() : null);
			break;
		case TVarValue.QuestValue:
			_o.Var2.Value = (this.Var2<QuestValue>().HasValue ? this.Var2<QuestValue>().Value.UnPack() : null);
			break;
		case TVarValue.PrefabValue:
			_o.Var2.Value = (this.Var2<PrefabValue>().HasValue ? this.Var2<PrefabValue>().Value.UnPack() : null);
			break;
		case TVarValue.TransformValue:
			_o.Var2.Value = (this.Var2<TransformValue>().HasValue ? this.Var2<TransformValue>().Value.UnPack() : null);
			break;
		}
		_o.Result = Result;
	}

	public static Offset<IDoCalculate> Pack(FlatBufferBuilder builder, IDoCalculateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVarValue var1_type = ((_o.Var1 != null) ? _o.Var1.Type : TVarValue.NONE);
		int var1Offset = ((_o.Var1 != null) ? TVarValueUnion.Pack(builder, _o.Var1) : 0);
		StringOffset opOffset = ((_o.Op == null) ? default(StringOffset) : builder.CreateString(_o.Op));
		TVarValue var2_type = ((_o.Var2 != null) ? _o.Var2.Type : TVarValue.NONE);
		int var2Offset = ((_o.Var2 != null) ? TVarValueUnion.Pack(builder, _o.Var2) : 0);
		StringOffset resultOffset = ((_o.Result == null) ? default(StringOffset) : builder.CreateString(_o.Result));
		return CreateIDoCalculate(builder, var1_type, var1Offset, opOffset, var2_type, var2Offset, resultOffset);
	}
}
