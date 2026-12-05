using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IReignsPropertyConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int BaseValue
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

	public int MaxValue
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

	public bool IsDefaultEnable
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsPropertyConfig GetRootAsIReignsPropertyConfig(ByteBuffer _bb)
	{
		return GetRootAsIReignsPropertyConfig(_bb, default);
	}

	public static IReignsPropertyConfig GetRootAsIReignsPropertyConfig(ByteBuffer _bb, IReignsPropertyConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsPropertyConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IReignsPropertyConfig> CreateIReignsPropertyConfig(FlatBufferBuilder builder, int Id = 0, int BaseValue = 0, int MaxValue = 0, bool IsDefaultEnable = false)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMaxValue(builder, MaxValue);
		AddBaseValue(builder, BaseValue);
		AddId(builder, Id);
		AddIsDefaultEnable(builder, IsDefaultEnable);
		return EndIReignsPropertyConfig(builder);
	}

	public static void StartIReignsPropertyConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddBaseValue(FlatBufferBuilder builder, int baseValue)
	{
		builder.AddInt(1, baseValue, 0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, int maxValue)
	{
		builder.AddInt(2, maxValue, 0);
	}

	public static void AddIsDefaultEnable(FlatBufferBuilder builder, bool isDefaultEnable)
	{
		builder.AddBool(3, isDefaultEnable, false);
	}

	public static Offset<IReignsPropertyConfig> EndIReignsPropertyConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsPropertyConfig>(builder.EndTable());
	}

	public IReignsPropertyConfigT UnPack()
	{
		IReignsPropertyConfigT reignsPropertyConfigT = new IReignsPropertyConfigT();
		UnPackTo(reignsPropertyConfigT);
		return reignsPropertyConfigT;
	}

	public void UnPackTo(IReignsPropertyConfigT _o)
	{
		_o.Id = Id;
		_o.BaseValue = BaseValue;
		_o.MaxValue = MaxValue;
		_o.IsDefaultEnable = IsDefaultEnable;
	}

	public static Offset<IReignsPropertyConfig> Pack(FlatBufferBuilder builder, IReignsPropertyConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIReignsPropertyConfig(builder, _o.Id, _o.BaseValue, _o.MaxValue, _o.IsDefaultEnable);
	}
}
