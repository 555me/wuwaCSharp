using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRepPerfItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string StateTag
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TStateRepPerf ReplacePerformanceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TStateRepPerf.NONE;
			}
			return (TStateRepPerf)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStateRepPerfItem GetRootAsIStateRepPerfItem(ByteBuffer _bb)
	{
		return GetRootAsIStateRepPerfItem(_bb, default);
	}

	public static IStateRepPerfItem GetRootAsIStateRepPerfItem(ByteBuffer _bb, IStateRepPerfItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRepPerfItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateTagBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateTagArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? ReplacePerformance<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IStateRepPerfEffects ReplacePerformanceAsIStateRepPerfEffects()
	{
		return this.ReplacePerformance<IStateRepPerfEffects>().Value;
	}

	public IStateRepPerfMontagePath ReplacePerformanceAsIStateRepPerfMontagePath()
	{
		return this.ReplacePerformance<IStateRepPerfMontagePath>().Value;
	}

	public IStateRepPerfSkillId ReplacePerformanceAsIStateRepPerfSkillId()
	{
		return this.ReplacePerformance<IStateRepPerfSkillId>().Value;
	}

	public static Offset<IStateRepPerfItem> CreateIStateRepPerfItem(FlatBufferBuilder builder, StringOffset StateTagOffset = default(StringOffset), TStateRepPerf ReplacePerformance_type = TStateRepPerf.NONE, int ReplacePerformanceOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddReplacePerformance(builder, ReplacePerformanceOffset);
		AddStateTag(builder, StateTagOffset);
		AddReplacePerformanceType(builder, ReplacePerformance_type);
		return EndIStateRepPerfItem(builder);
	}

	public static void StartIStateRepPerfItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddStateTag(FlatBufferBuilder builder, StringOffset stateTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateTagOffset.Value, 0);
	}

	public static void AddReplacePerformanceType(FlatBufferBuilder builder, TStateRepPerf replacePerformanceType)
	{
		builder.AddByte(1, (byte)replacePerformanceType, (byte)0);
	}

	public static void AddReplacePerformance(FlatBufferBuilder builder, int replacePerformanceOffset)
	{
		builder.AddOffset(2, replacePerformanceOffset, 0);
	}

	public static Offset<IStateRepPerfItem> EndIStateRepPerfItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateRepPerfItem>(builder.EndTable());
	}

	public IStateRepPerfItemT UnPack()
	{
		IStateRepPerfItemT stateRepPerfItemT = new IStateRepPerfItemT();
		UnPackTo(stateRepPerfItemT);
		return stateRepPerfItemT;
	}

	public void UnPackTo(IStateRepPerfItemT _o)
	{
		_o.StateTag = StateTag;
		_o.ReplacePerformance = new TStateRepPerfUnion();
		_o.ReplacePerformance.Type = ReplacePerformanceType;
		switch (ReplacePerformanceType)
		{
		case TStateRepPerf.IStateRepPerfEffects:
			_o.ReplacePerformance.Value = (this.ReplacePerformance<IStateRepPerfEffects>().HasValue ? this.ReplacePerformance<IStateRepPerfEffects>().Value.UnPack() : null);
			break;
		case TStateRepPerf.IStateRepPerfMontagePath:
			_o.ReplacePerformance.Value = (this.ReplacePerformance<IStateRepPerfMontagePath>().HasValue ? this.ReplacePerformance<IStateRepPerfMontagePath>().Value.UnPack() : null);
			break;
		case TStateRepPerf.IStateRepPerfSkillId:
			_o.ReplacePerformance.Value = (this.ReplacePerformance<IStateRepPerfSkillId>().HasValue ? this.ReplacePerformance<IStateRepPerfSkillId>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IStateRepPerfItem> Pack(FlatBufferBuilder builder, IStateRepPerfItemT _o)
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
		StringOffset stateTagOffset = ((_o.StateTag == null) ? default(StringOffset) : builder.CreateString(_o.StateTag));
		TStateRepPerf replacePerformance_type = ((_o.ReplacePerformance != null) ? _o.ReplacePerformance.Type : TStateRepPerf.NONE);
		int replacePerformanceOffset = ((_o.ReplacePerformance != null) ? TStateRepPerfUnion.Pack(builder, _o.ReplacePerformance) : 0);
		return CreateIStateRepPerfItem(builder, stateTagOffset, replacePerformance_type, replacePerformanceOffset);
	}
}
