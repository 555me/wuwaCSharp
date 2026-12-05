using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IConditionRequestData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RequestId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string Uid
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

	public TConditionDebugData ConditionGroupType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TConditionDebugData.NONE;
			}
			return (TConditionDebugData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConditionRequestData GetRootAsIConditionRequestData(ByteBuffer _bb)
	{
		return GetRootAsIConditionRequestData(_bb, default);
	}

	public static IConditionRequestData GetRootAsIConditionRequestData(ByteBuffer _bb, IConditionRequestData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionRequestData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUidBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetUidArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? ConditionGroup<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBaseAccessQuestDebugData ConditionGroupAsIBaseAccessQuestDebugData()
	{
		return this.ConditionGroup<IBaseAccessQuestDebugData>().Value;
	}

	public ICondition2DebugData ConditionGroupAsICondition2DebugData()
	{
		return this.ConditionGroup<ICondition2DebugData>().Value;
	}

	public static Offset<IConditionRequestData> CreateIConditionRequestData(FlatBufferBuilder builder, int RequestId = 0, StringOffset UidOffset = default(StringOffset), TConditionDebugData ConditionGroup_type = TConditionDebugData.NONE, int ConditionGroupOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConditionGroup(builder, ConditionGroupOffset);
		AddUid(builder, UidOffset);
		AddRequestId(builder, RequestId);
		AddConditionGroupType(builder, ConditionGroup_type);
		return EndIConditionRequestData(builder);
	}

	public static void StartIConditionRequestData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRequestId(FlatBufferBuilder builder, int requestId)
	{
		builder.AddInt(0, requestId, 0);
	}

	public static void AddUid(FlatBufferBuilder builder, StringOffset uidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, uidOffset.Value, 0);
	}

	public static void AddConditionGroupType(FlatBufferBuilder builder, TConditionDebugData conditionGroupType)
	{
		builder.AddByte(2, (byte)conditionGroupType, (byte)0);
	}

	public static void AddConditionGroup(FlatBufferBuilder builder, int conditionGroupOffset)
	{
		builder.AddOffset(3, conditionGroupOffset, 0);
	}

	public static Offset<IConditionRequestData> EndIConditionRequestData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionRequestData>(builder.EndTable());
	}

	public IConditionRequestDataT UnPack()
	{
		IConditionRequestDataT conditionRequestDataT = new IConditionRequestDataT();
		UnPackTo(conditionRequestDataT);
		return conditionRequestDataT;
	}

	public void UnPackTo(IConditionRequestDataT _o)
	{
		_o.RequestId = RequestId;
		_o.Uid = Uid;
		_o.ConditionGroup = new TConditionDebugDataUnion();
		_o.ConditionGroup.Type = ConditionGroupType;
		switch (ConditionGroupType)
		{
		case TConditionDebugData.IBaseAccessQuestDebugData:
			_o.ConditionGroup.Value = (this.ConditionGroup<IBaseAccessQuestDebugData>().HasValue ? this.ConditionGroup<IBaseAccessQuestDebugData>().Value.UnPack() : null);
			break;
		case TConditionDebugData.ICondition2DebugData:
			_o.ConditionGroup.Value = (this.ConditionGroup<ICondition2DebugData>().HasValue ? this.ConditionGroup<ICondition2DebugData>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IConditionRequestData> Pack(FlatBufferBuilder builder, IConditionRequestDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset uidOffset = ((_o.Uid == null) ? default(StringOffset) : builder.CreateString(_o.Uid));
		TConditionDebugData conditionGroup_type = ((_o.ConditionGroup != null) ? _o.ConditionGroup.Type : TConditionDebugData.NONE);
		int conditionGroupOffset = ((_o.ConditionGroup != null) ? TConditionDebugDataUnion.Pack(builder, _o.ConditionGroup) : 0);
		return CreateIConditionRequestData(builder, _o.RequestId, uidOffset, conditionGroup_type, conditionGroupOffset);
	}
}
