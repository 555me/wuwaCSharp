using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantTriggerStableValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantTriggerType.RoleState;
			}
			return (EGiantTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TGiantStableValue StableValueOptionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TGiantStableValue.NONE;
			}
			return (TGiantStableValue)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantTriggerStableValue GetRootAsIGiantTriggerStableValue(ByteBuffer _bb)
	{
		return GetRootAsIGiantTriggerStableValue(_bb, default);
	}

	public static IGiantTriggerStableValue GetRootAsIGiantTriggerStableValue(ByteBuffer _bb, IGiantTriggerStableValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantTriggerStableValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StableValueOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGiantStableValueRegion StableValueOptionAsIGiantStableValueRegion()
	{
		return this.StableValueOption<IGiantStableValueRegion>().Value;
	}

	public IGiantStableValueTotal StableValueOptionAsIGiantStableValueTotal()
	{
		return this.StableValueOption<IGiantStableValueTotal>().Value;
	}

	public static Offset<IGiantTriggerStableValue> CreateIGiantTriggerStableValue(FlatBufferBuilder builder, EGiantTriggerType Type = EGiantTriggerType.RoleState, TGiantStableValue StableValueOption_type = TGiantStableValue.NONE, int StableValueOptionOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStableValueOption(builder, StableValueOptionOffset);
		AddStableValueOptionType(builder, StableValueOption_type);
		AddType(builder, Type);
		return EndIGiantTriggerStableValue(builder);
	}

	public static void StartIGiantTriggerStableValue(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStableValueOptionType(FlatBufferBuilder builder, TGiantStableValue stableValueOptionType)
	{
		builder.AddByte(1, (byte)stableValueOptionType, (byte)0);
	}

	public static void AddStableValueOption(FlatBufferBuilder builder, int stableValueOptionOffset)
	{
		builder.AddOffset(2, stableValueOptionOffset, 0);
	}

	public static Offset<IGiantTriggerStableValue> EndIGiantTriggerStableValue(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantTriggerStableValue>(builder.EndTable());
	}

	public IGiantTriggerStableValueT UnPack()
	{
		IGiantTriggerStableValueT giantTriggerStableValueT = new IGiantTriggerStableValueT();
		UnPackTo(giantTriggerStableValueT);
		return giantTriggerStableValueT;
	}

	public void UnPackTo(IGiantTriggerStableValueT _o)
	{
		_o.Type = Type;
		_o.StableValueOption = new TGiantStableValueUnion();
		_o.StableValueOption.Type = StableValueOptionType;
		switch (StableValueOptionType)
		{
		case TGiantStableValue.IGiantStableValueRegion:
			_o.StableValueOption.Value = (this.StableValueOption<IGiantStableValueRegion>().HasValue ? this.StableValueOption<IGiantStableValueRegion>().Value.UnPack() : null);
			break;
		case TGiantStableValue.IGiantStableValueTotal:
			_o.StableValueOption.Value = (this.StableValueOption<IGiantStableValueTotal>().HasValue ? this.StableValueOption<IGiantStableValueTotal>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IGiantTriggerStableValue> Pack(FlatBufferBuilder builder, IGiantTriggerStableValueT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TGiantStableValue stableValueOption_type = ((_o.StableValueOption != null) ? _o.StableValueOption.Type : TGiantStableValue.NONE);
		int stableValueOptionOffset = ((_o.StableValueOption != null) ? TGiantStableValueUnion.Pack(builder, _o.StableValueOption) : 0);
		return CreateIGiantTriggerStableValue(builder, _o.Type, stableValueOption_type, stableValueOptionOffset);
	}
}
