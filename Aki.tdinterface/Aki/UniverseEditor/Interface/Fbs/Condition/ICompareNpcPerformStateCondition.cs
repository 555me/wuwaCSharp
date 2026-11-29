using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareNpcPerformStateCondition : IFlatbufferObject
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

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public string State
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

	public static ICompareNpcPerformStateCondition GetRootAsICompareNpcPerformStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareNpcPerformStateCondition(_bb, default);
	}

	public static ICompareNpcPerformStateCondition GetRootAsICompareNpcPerformStateCondition(ByteBuffer _bb, ICompareNpcPerformStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareNpcPerformStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ICompareNpcPerformStateCondition> CreateICompareNpcPerformStateCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, int EntityId = 0, ECompare Compare = ECompare.Eq, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddState(builder, StateOffset);
		AddEntityId(builder, EntityId);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareNpcPerformStateCondition(builder);
	}

	public static void StartICompareNpcPerformStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(2, (byte)compare, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, stateOffset.Value, 0);
	}

	public static Offset<ICompareNpcPerformStateCondition> EndICompareNpcPerformStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareNpcPerformStateCondition>(builder.EndTable());
	}

	public ICompareNpcPerformStateConditionT UnPack()
	{
		ICompareNpcPerformStateConditionT compareNpcPerformStateConditionT = new ICompareNpcPerformStateConditionT();
		UnPackTo(compareNpcPerformStateConditionT);
		return compareNpcPerformStateConditionT;
	}

	public void UnPackTo(ICompareNpcPerformStateConditionT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.Compare = Compare;
		_o.State = State;
	}

	public static Offset<ICompareNpcPerformStateCondition> Pack(FlatBufferBuilder builder, ICompareNpcPerformStateConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateICompareNpcPerformStateCondition(builder, _o.Type, _o.EntityId, _o.Compare, stateOffset);
	}
}
