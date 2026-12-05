using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITitlePreState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string TidPreStateTitle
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

	public IConditionGroup? SwitchConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITitlePreState GetRootAsITitlePreState(ByteBuffer _bb)
	{
		return GetRootAsITitlePreState(_bb, default);
	}

	public static ITitlePreState GetRootAsITitlePreState(ByteBuffer _bb, ITitlePreState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITitlePreState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidPreStateTitleBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTidPreStateTitleArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ITitlePreState> CreateITitlePreState(FlatBufferBuilder builder, StringOffset TidPreStateTitleOffset = default(StringOffset), Offset<IConditionGroup> SwitchConditionsOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSwitchConditions(builder, SwitchConditionsOffset);
		AddTidPreStateTitle(builder, TidPreStateTitleOffset);
		return EndITitlePreState(builder);
	}

	public static void StartITitlePreState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTidPreStateTitle(FlatBufferBuilder builder, StringOffset tidPreStateTitleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tidPreStateTitleOffset.Value, 0);
	}

	public static void AddSwitchConditions(FlatBufferBuilder builder, Offset<IConditionGroup> switchConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, switchConditionsOffset.Value, 0);
	}

	public static Offset<ITitlePreState> EndITitlePreState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITitlePreState>(builder.EndTable());
	}

	public ITitlePreStateT UnPack()
	{
		ITitlePreStateT titlePreStateT = new ITitlePreStateT();
		UnPackTo(titlePreStateT);
		return titlePreStateT;
	}

	public void UnPackTo(ITitlePreStateT _o)
	{
		_o.TidPreStateTitle = TidPreStateTitle;
		_o.SwitchConditions = (SwitchConditions.HasValue ? SwitchConditions.Value.UnPack() : null);
	}

	public static Offset<ITitlePreState> Pack(FlatBufferBuilder builder, ITitlePreStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidPreStateTitleOffset = ((_o.TidPreStateTitle == null) ? default(StringOffset) : builder.CreateString(_o.TidPreStateTitle));
		Offset<IConditionGroup> switchConditionsOffset = ((_o.SwitchConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.SwitchConditions));
		return CreateITitlePreState(builder, tidPreStateTitleOffset, switchConditionsOffset);
	}
}
