using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareEntitySelfStateCondition : IFlatbufferObject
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

	public string State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareEntitySelfStateCondition GetRootAsICompareEntitySelfStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareEntitySelfStateCondition(_bb, default);
	}

	public static ICompareEntitySelfStateCondition GetRootAsICompareEntitySelfStateCondition(ByteBuffer _bb, ICompareEntitySelfStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareEntitySelfStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICompareEntitySelfStateCondition> CreateICompareEntitySelfStateCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, StringOffset StateOffset = default(StringOffset), ECompare Compare = ECompare.Eq)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddState(builder, StateOffset);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareEntitySelfStateCondition(builder);
	}

	public static void StartICompareEntitySelfStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static Offset<ICompareEntitySelfStateCondition> EndICompareEntitySelfStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareEntitySelfStateCondition>(builder.EndTable());
	}

	public ICompareEntitySelfStateConditionT UnPack()
	{
		ICompareEntitySelfStateConditionT compareEntitySelfStateConditionT = new ICompareEntitySelfStateConditionT();
		UnPackTo(compareEntitySelfStateConditionT);
		return compareEntitySelfStateConditionT;
	}

	public void UnPackTo(ICompareEntitySelfStateConditionT _o)
	{
		_o.Type = Type;
		_o.State = State;
		_o.Compare = Compare;
	}

	public static Offset<ICompareEntitySelfStateCondition> Pack(FlatBufferBuilder builder, ICompareEntitySelfStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateICompareEntitySelfStateCondition(builder, _o.Type, stateOffset, _o.Compare);
	}
}
