using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITriggerComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEntityMatch? Match
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MaxTriggerTimes
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MatchTypeCount
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ActionsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ITriggerExitConfig? ExitConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ITriggerExitConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool ChangeRoleTrigger
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool ClientPrePerformance
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlineDisableTip
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool OnlineAutoExit
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(30);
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

	public static ITriggerComponent GetRootAsITriggerComponent(ByteBuffer _bb)
	{
		return GetRootAsITriggerComponent(_bb, default);
	}

	public static ITriggerComponent GetRootAsITriggerComponent(ByteBuffer _bb, ITriggerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActionInfo? Actions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(18, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITriggerComponent> CreateITriggerComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IEntityMatch> MatchOffset = default(Offset<IEntityMatch>), int MaxTriggerTimes = 0, int MatchTypeCount = 0, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), VectorOffset ActionsOffset = default(VectorOffset), Offset<ITriggerExitConfig> ExitConfigOffset = default(Offset<ITriggerExitConfig>), VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), bool ChangeRoleTrigger = false, bool ClientPrePerformance = false, bool OnlineDisableTip = false, bool OnlineAutoExit = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddExitConfig(builder, ExitConfigOffset);
		AddActions(builder, ActionsOffset);
		AddCondition(builder, ConditionOffset);
		AddMatchTypeCount(builder, MatchTypeCount);
		AddMaxTriggerTimes(builder, MaxTriggerTimes);
		AddMatch(builder, MatchOffset);
		AddNullMask(builder, NullMask);
		AddOnlineAutoExit(builder, OnlineAutoExit);
		AddOnlineDisableTip(builder, OnlineDisableTip);
		AddClientPrePerformance(builder, ClientPrePerformance);
		AddChangeRoleTrigger(builder, ChangeRoleTrigger);
		AddDisabled(builder, Disabled);
		return EndITriggerComponent(builder);
	}

	public static void StartITriggerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMatch(FlatBufferBuilder builder, Offset<IEntityMatch> matchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, matchOffset.Value, 0);
	}

	public static void AddMaxTriggerTimes(FlatBufferBuilder builder, int maxTriggerTimes)
	{
		builder.AddInt(2, maxTriggerTimes, 0);
	}

	public static void AddMatchTypeCount(FlatBufferBuilder builder, int matchTypeCount)
	{
		builder.AddInt(3, matchTypeCount, 0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, conditionOffset.Value, 0);
	}

	public static void AddActions(FlatBufferBuilder builder, VectorOffset actionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, actionsOffset.Value, 0);
	}

	public static VectorOffset CreateActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitConfig(FlatBufferBuilder builder, Offset<ITriggerExitConfig> exitConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, exitConfigOffset.Value, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddChangeRoleTrigger(FlatBufferBuilder builder, bool changeRoleTrigger)
	{
		builder.AddBool(9, changeRoleTrigger, false);
	}

	public static void AddClientPrePerformance(FlatBufferBuilder builder, bool clientPrePerformance)
	{
		builder.AddBool(10, clientPrePerformance, false);
	}

	public static void AddOnlineDisableTip(FlatBufferBuilder builder, bool onlineDisableTip)
	{
		builder.AddBool(11, onlineDisableTip, false);
	}

	public static void AddOnlineAutoExit(FlatBufferBuilder builder, bool onlineAutoExit)
	{
		builder.AddBool(12, onlineAutoExit, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<ITriggerComponent> EndITriggerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerComponent>(builder.EndTable());
	}

	public ITriggerComponentT UnPack()
	{
		ITriggerComponentT triggerComponentT = new ITriggerComponentT();
		UnPackTo(triggerComponentT);
		return triggerComponentT;
	}

	public void UnPackTo(ITriggerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Match = (Match.HasValue ? Match.Value.UnPack() : null);
		_o.MaxTriggerTimes = MaxTriggerTimes;
		_o.MatchTypeCount = MatchTypeCount;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Actions = new List<IActionInfoT>();
		for (int i = 0; i < ActionsLength; i++)
		{
			_o.Actions.Add(Actions(i).HasValue ? Actions(i).Value.UnPack() : null);
		}
		_o.ExitConfig = (ExitConfig.HasValue ? ExitConfig.Value.UnPack() : null);
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int j = 0; j < MatchRoleOptionLength; j++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(j);
			switch (MatchRoleOptionType(j))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(j).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(j).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(j).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(j).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(j).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(j).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.ChangeRoleTrigger = ChangeRoleTrigger;
		_o.ClientPrePerformance = ClientPrePerformance;
		_o.OnlineDisableTip = OnlineDisableTip;
		_o.OnlineAutoExit = OnlineAutoExit;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerComponent> Pack(FlatBufferBuilder builder, ITriggerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityMatch> matchOffset = ((_o.Match == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.Match));
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		VectorOffset actionsOffset = default;
		if (_o.Actions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.Actions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.Actions[i]);
			}
			actionsOffset = CreateActionsVector(builder, array);
		}
		Offset<ITriggerExitConfig> exitConfigOffset = ((_o.ExitConfig == null) ? default(Offset<ITriggerExitConfig>) : ITriggerExitConfig.Pack(builder, _o.ExitConfig));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array2 = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = _o.MatchRoleOption[j].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array2);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array3 = new int[_o.MatchRoleOption.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[k]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array3);
		}
		return CreateITriggerComponent(builder, _o.Disabled, matchOffset, _o.MaxTriggerTimes, _o.MatchTypeCount, conditionOffset, actionsOffset, exitConfigOffset, matchRoleOption_typeOffset, matchRoleOptionOffset, _o.ChangeRoleTrigger, _o.ClientPrePerformance, _o.OnlineDisableTip, _o.OnlineAutoExit, _o.NullMask);
	}
}
