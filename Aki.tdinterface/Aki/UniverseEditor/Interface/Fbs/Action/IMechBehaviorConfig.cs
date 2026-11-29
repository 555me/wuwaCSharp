using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechBehaviorConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TMechStuntConfig StuntConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TMechStuntConfig.NONE;
			}
			return (TMechStuntConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? TargetPos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanInterrupt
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IMechBehaviorConfig GetRootAsIMechBehaviorConfig(ByteBuffer _bb)
	{
		return GetRootAsIMechBehaviorConfig(_bb, default);
	}

	public static IMechBehaviorConfig GetRootAsIMechBehaviorConfig(ByteBuffer _bb, IMechBehaviorConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechBehaviorConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StuntConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IMechStuntBurrow StuntConfigAsIMechStuntBurrow()
	{
		return this.StuntConfig<IMechStuntBurrow>().Value;
	}

	public IMechStuntClimbFly StuntConfigAsIMechStuntClimbFly()
	{
		return this.StuntConfig<IMechStuntClimbFly>().Value;
	}

	public IMechStuntDive StuntConfigAsIMechStuntDive()
	{
		return this.StuntConfig<IMechStuntDive>().Value;
	}

	public IMechStuntHighSpeed StuntConfigAsIMechStuntHighSpeed()
	{
		return this.StuntConfig<IMechStuntHighSpeed>().Value;
	}

	public IMechStuntLevelFly StuntConfigAsIMechStuntLevelFly()
	{
		return this.StuntConfig<IMechStuntLevelFly>().Value;
	}

	public IMechStuntWater StuntConfigAsIMechStuntWater()
	{
		return this.StuntConfig<IMechStuntWater>().Value;
	}

	public static Offset<IMechBehaviorConfig> CreateIMechBehaviorConfig(FlatBufferBuilder builder, TMechStuntConfig StuntConfig_type = TMechStuntConfig.NONE, int StuntConfigOffset = 0, Offset<IVectorInfo> TargetPosOffset = default(Offset<IVectorInfo>), bool CanInterrupt = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTargetPos(builder, TargetPosOffset);
		AddStuntConfig(builder, StuntConfigOffset);
		AddNullMask(builder, NullMask);
		AddCanInterrupt(builder, CanInterrupt);
		AddStuntConfigType(builder, StuntConfig_type);
		return EndIMechBehaviorConfig(builder);
	}

	public static void StartIMechBehaviorConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddStuntConfigType(FlatBufferBuilder builder, TMechStuntConfig stuntConfigType)
	{
		builder.AddByte(0, (byte)stuntConfigType, (byte)0);
	}

	public static void AddStuntConfig(FlatBufferBuilder builder, int stuntConfigOffset)
	{
		builder.AddOffset(1, stuntConfigOffset, 0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IVectorInfo> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, targetPosOffset.Value, 0);
	}

	public static void AddCanInterrupt(FlatBufferBuilder builder, bool canInterrupt)
	{
		builder.AddBool(3, canInterrupt, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMechBehaviorConfig> EndIMechBehaviorConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechBehaviorConfig>(builder.EndTable());
	}

	public IMechBehaviorConfigT UnPack()
	{
		IMechBehaviorConfigT mechBehaviorConfigT = new IMechBehaviorConfigT();
		UnPackTo(mechBehaviorConfigT);
		return mechBehaviorConfigT;
	}

	public void UnPackTo(IMechBehaviorConfigT _o)
	{
		_o.StuntConfig = new TMechStuntConfigUnion();
		_o.StuntConfig.Type = StuntConfigType;
		switch (StuntConfigType)
		{
		case TMechStuntConfig.IMechStuntBurrow:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntBurrow>().HasValue ? this.StuntConfig<IMechStuntBurrow>().Value.UnPack() : null);
			break;
		case TMechStuntConfig.IMechStuntClimbFly:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntClimbFly>().HasValue ? this.StuntConfig<IMechStuntClimbFly>().Value.UnPack() : null);
			break;
		case TMechStuntConfig.IMechStuntDive:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntDive>().HasValue ? this.StuntConfig<IMechStuntDive>().Value.UnPack() : null);
			break;
		case TMechStuntConfig.IMechStuntHighSpeed:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntHighSpeed>().HasValue ? this.StuntConfig<IMechStuntHighSpeed>().Value.UnPack() : null);
			break;
		case TMechStuntConfig.IMechStuntLevelFly:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntLevelFly>().HasValue ? this.StuntConfig<IMechStuntLevelFly>().Value.UnPack() : null);
			break;
		case TMechStuntConfig.IMechStuntWater:
			_o.StuntConfig.Value = (this.StuntConfig<IMechStuntWater>().HasValue ? this.StuntConfig<IMechStuntWater>().Value.UnPack() : null);
			break;
		}
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.CanInterrupt = CanInterrupt;
		_o.NullMask = NullMask;
	}

	public static Offset<IMechBehaviorConfig> Pack(FlatBufferBuilder builder, IMechBehaviorConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMechStuntConfig stuntConfig_type = ((_o.StuntConfig != null) ? _o.StuntConfig.Type : TMechStuntConfig.NONE);
		int stuntConfigOffset = ((_o.StuntConfig != null) ? TMechStuntConfigUnion.Pack(builder, _o.StuntConfig) : 0);
		Offset<IVectorInfo> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetPos));
		return CreateIMechBehaviorConfig(builder, stuntConfig_type, stuntConfigOffset, targetPosOffset, _o.CanInterrupt, _o.NullMask);
	}
}
