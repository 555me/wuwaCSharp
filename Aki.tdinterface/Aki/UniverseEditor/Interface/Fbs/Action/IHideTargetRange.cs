using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideTargetRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RangeEntity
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

	public THideRangeConfig HideConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THideRangeConfig.NONE;
			}
			return (THideRangeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsHideSimpleNpc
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

	public bool IsHidePasserByNpc
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IHideTargetRange GetRootAsIHideTargetRange(ByteBuffer _bb)
	{
		return GetRootAsIHideTargetRange(_bb, default);
	}

	public static IHideTargetRange GetRootAsIHideTargetRange(ByteBuffer _bb, IHideTargetRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideTargetRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HideConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHideWorldEntityAndLevelPlay HideConfigAsIHideWorldEntityAndLevelPlay()
	{
		return this.HideConfig<IHideWorldEntityAndLevelPlay>().Value;
	}

	public IHideWorldMonsterAndMonsterTreasure HideConfigAsIHideWorldMonsterAndMonsterTreasure()
	{
		return this.HideConfig<IHideWorldMonsterAndMonsterTreasure>().Value;
	}

	public IHideSpecifyEntity HideConfigAsIHideSpecifyEntity()
	{
		return this.HideConfig<IHideSpecifyEntity>().Value;
	}

	public static Offset<IHideTargetRange> CreateIHideTargetRange(FlatBufferBuilder builder, int RangeEntity = 0, THideRangeConfig HideConfig_type = THideRangeConfig.NONE, int HideConfigOffset = 0, bool IsHideSimpleNpc = false, bool IsHidePasserByNpc = false, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddHideConfig(builder, HideConfigOffset);
		AddRangeEntity(builder, RangeEntity);
		AddNullMask(builder, NullMask);
		AddIsHidePasserByNpc(builder, IsHidePasserByNpc);
		AddIsHideSimpleNpc(builder, IsHideSimpleNpc);
		AddHideConfigType(builder, HideConfig_type);
		return EndIHideTargetRange(builder);
	}

	public static void StartIHideTargetRange(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRangeEntity(FlatBufferBuilder builder, int rangeEntity)
	{
		builder.AddInt(0, rangeEntity, 0);
	}

	public static void AddHideConfigType(FlatBufferBuilder builder, THideRangeConfig hideConfigType)
	{
		builder.AddByte(1, (byte)hideConfigType, (byte)0);
	}

	public static void AddHideConfig(FlatBufferBuilder builder, int hideConfigOffset)
	{
		builder.AddOffset(2, hideConfigOffset, 0);
	}

	public static void AddIsHideSimpleNpc(FlatBufferBuilder builder, bool isHideSimpleNpc)
	{
		builder.AddBool(3, isHideSimpleNpc, false);
	}

	public static void AddIsHidePasserByNpc(FlatBufferBuilder builder, bool isHidePasserByNpc)
	{
		builder.AddBool(4, isHidePasserByNpc, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IHideTargetRange> EndIHideTargetRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideTargetRange>(builder.EndTable());
	}

	public IHideTargetRangeT UnPack()
	{
		IHideTargetRangeT hideTargetRangeT = new IHideTargetRangeT();
		UnPackTo(hideTargetRangeT);
		return hideTargetRangeT;
	}

	public void UnPackTo(IHideTargetRangeT _o)
	{
		_o.RangeEntity = RangeEntity;
		_o.HideConfig = new THideRangeConfigUnion();
		_o.HideConfig.Type = HideConfigType;
		switch (HideConfigType)
		{
		case THideRangeConfig.IHideWorldEntityAndLevelPlay:
			_o.HideConfig.Value = (this.HideConfig<IHideWorldEntityAndLevelPlay>().HasValue ? this.HideConfig<IHideWorldEntityAndLevelPlay>().Value.UnPack() : null);
			break;
		case THideRangeConfig.IHideWorldMonsterAndMonsterTreasure:
			_o.HideConfig.Value = (this.HideConfig<IHideWorldMonsterAndMonsterTreasure>().HasValue ? this.HideConfig<IHideWorldMonsterAndMonsterTreasure>().Value.UnPack() : null);
			break;
		case THideRangeConfig.IHideSpecifyEntity:
			_o.HideConfig.Value = (this.HideConfig<IHideSpecifyEntity>().HasValue ? this.HideConfig<IHideSpecifyEntity>().Value.UnPack() : null);
			break;
		}
		_o.IsHideSimpleNpc = IsHideSimpleNpc;
		_o.IsHidePasserByNpc = IsHidePasserByNpc;
		_o.NullMask = NullMask;
	}

	public static Offset<IHideTargetRange> Pack(FlatBufferBuilder builder, IHideTargetRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THideRangeConfig hideConfig_type = ((_o.HideConfig != null) ? _o.HideConfig.Type : THideRangeConfig.NONE);
		int hideConfigOffset = ((_o.HideConfig != null) ? THideRangeConfigUnion.Pack(builder, _o.HideConfig) : 0);
		return CreateIHideTargetRange(builder, _o.RangeEntity, hideConfig_type, hideConfigOffset, _o.IsHideSimpleNpc, _o.IsHidePasserByNpc, _o.NullMask);
	}
}
