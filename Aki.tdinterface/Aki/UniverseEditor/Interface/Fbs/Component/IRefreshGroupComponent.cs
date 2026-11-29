using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefreshGroupComponent : IFlatbufferObject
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

	public int EntityIdsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TRefreshContent RefreshContentType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TRefreshContent.NONE;
			}
			return (TRefreshContent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRefreshRule RefreshRuleType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TRefreshRule.NONE;
			}
			return (TRefreshRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IStateChangeConfig? StateChangeConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IStateChangeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IRefreshGroupComponent GetRootAsIRefreshGroupComponent(ByteBuffer _bb)
	{
		return GetRootAsIRefreshGroupComponent(_bb, default);
	}

	public static IRefreshGroupComponent GetRootAsIRefreshGroupComponent(ByteBuffer _bb, IRefreshGroupComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefreshGroupComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public TTable? RefreshContent<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAllRefreshContent RefreshContentAsIAllRefreshContent()
	{
		return this.RefreshContent<IAllRefreshContent>().Value;
	}

	public IRandomEntityRefreshContent RefreshContentAsIRandomEntityRefreshContent()
	{
		return this.RefreshContent<IRandomEntityRefreshContent>().Value;
	}

	public TTable? RefreshRule<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICdRefreshRule RefreshRuleAsICdRefreshRule()
	{
		return this.RefreshRule<ICdRefreshRule>().Value;
	}

	public IFixedDateTimeRefreshRule RefreshRuleAsIFixedDateTimeRefreshRule()
	{
		return this.RefreshRule<IFixedDateTimeRefreshRule>().Value;
	}

	public IRandomNpcRule RefreshRuleAsIRandomNpcRule()
	{
		return this.RefreshRule<IRandomNpcRule>().Value;
	}

	public static Offset<IRefreshGroupComponent> CreateIRefreshGroupComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset EntityIdsOffset = default(VectorOffset), TRefreshContent RefreshContent_type = TRefreshContent.NONE, int RefreshContentOffset = 0, TRefreshRule RefreshRule_type = TRefreshRule.NONE, int RefreshRuleOffset = 0, Offset<IStateChangeConfig> StateChangeConfigOffset = default(Offset<IStateChangeConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddStateChangeConfig(builder, StateChangeConfigOffset);
		AddRefreshRule(builder, RefreshRuleOffset);
		AddRefreshContent(builder, RefreshContentOffset);
		AddEntityIds(builder, EntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddRefreshRuleType(builder, RefreshRule_type);
		AddRefreshContentType(builder, RefreshContent_type);
		AddDisabled(builder, Disabled);
		return EndIRefreshGroupComponent(builder);
	}

	public static void StartIRefreshGroupComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRefreshContentType(FlatBufferBuilder builder, TRefreshContent refreshContentType)
	{
		builder.AddByte(2, (byte)refreshContentType, (byte)0);
	}

	public static void AddRefreshContent(FlatBufferBuilder builder, int refreshContentOffset)
	{
		builder.AddOffset(3, refreshContentOffset, 0);
	}

	public static void AddRefreshRuleType(FlatBufferBuilder builder, TRefreshRule refreshRuleType)
	{
		builder.AddByte(4, (byte)refreshRuleType, (byte)0);
	}

	public static void AddRefreshRule(FlatBufferBuilder builder, int refreshRuleOffset)
	{
		builder.AddOffset(5, refreshRuleOffset, 0);
	}

	public static void AddStateChangeConfig(FlatBufferBuilder builder, Offset<IStateChangeConfig> stateChangeConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, stateChangeConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IRefreshGroupComponent> EndIRefreshGroupComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefreshGroupComponent>(builder.EndTable());
	}

	public IRefreshGroupComponentT UnPack()
	{
		IRefreshGroupComponentT refreshGroupComponentT = new IRefreshGroupComponentT();
		UnPackTo(refreshGroupComponentT);
		return refreshGroupComponentT;
	}

	public void UnPackTo(IRefreshGroupComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EntityIds = new List<int>();
		for (int i = 0; i < EntityIdsLength; i++)
		{
			_o.EntityIds.Add(EntityIds(i));
		}
		_o.RefreshContent = new TRefreshContentUnion();
		_o.RefreshContent.Type = RefreshContentType;
		switch (RefreshContentType)
		{
		case TRefreshContent.IAllRefreshContent:
			_o.RefreshContent.Value = (this.RefreshContent<IAllRefreshContent>().HasValue ? this.RefreshContent<IAllRefreshContent>().Value.UnPack() : null);
			break;
		case TRefreshContent.IRandomEntityRefreshContent:
			_o.RefreshContent.Value = (this.RefreshContent<IRandomEntityRefreshContent>().HasValue ? this.RefreshContent<IRandomEntityRefreshContent>().Value.UnPack() : null);
			break;
		}
		_o.RefreshRule = new TRefreshRuleUnion();
		_o.RefreshRule.Type = RefreshRuleType;
		switch (RefreshRuleType)
		{
		case TRefreshRule.ICdRefreshRule:
			_o.RefreshRule.Value = (this.RefreshRule<ICdRefreshRule>().HasValue ? this.RefreshRule<ICdRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IFixedDateTimeRefreshRule:
			_o.RefreshRule.Value = (this.RefreshRule<IFixedDateTimeRefreshRule>().HasValue ? this.RefreshRule<IFixedDateTimeRefreshRule>().Value.UnPack() : null);
			break;
		case TRefreshRule.IRandomNpcRule:
			_o.RefreshRule.Value = (this.RefreshRule<IRandomNpcRule>().HasValue ? this.RefreshRule<IRandomNpcRule>().Value.UnPack() : null);
			break;
		}
		_o.StateChangeConfig = (StateChangeConfig.HasValue ? StateChangeConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IRefreshGroupComponent> Pack(FlatBufferBuilder builder, IRefreshGroupComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		TRefreshContent refreshContent_type = ((_o.RefreshContent != null) ? _o.RefreshContent.Type : TRefreshContent.NONE);
		int refreshContentOffset = ((_o.RefreshContent != null) ? TRefreshContentUnion.Pack(builder, _o.RefreshContent) : 0);
		TRefreshRule refreshRule_type = ((_o.RefreshRule != null) ? _o.RefreshRule.Type : TRefreshRule.NONE);
		int refreshRuleOffset = ((_o.RefreshRule != null) ? TRefreshRuleUnion.Pack(builder, _o.RefreshRule) : 0);
		Offset<IStateChangeConfig> stateChangeConfigOffset = ((_o.StateChangeConfig == null) ? default(Offset<IStateChangeConfig>) : IStateChangeConfig.Pack(builder, _o.StateChangeConfig));
		return CreateIRefreshGroupComponent(builder, _o.Disabled, entityIdsOffset, refreshContent_type, refreshContentOffset, refreshRule_type, refreshRuleOffset, stateChangeConfigOffset, _o.NullMask);
	}
}
