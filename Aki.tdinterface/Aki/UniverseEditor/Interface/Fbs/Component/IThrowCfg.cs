using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TThrowMotion MotionConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TThrowMotion.NONE;
			}
			return (TThrowMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IThrowCfg GetRootAsIThrowCfg(ByteBuffer _bb)
	{
		return GetRootAsIThrowCfg(_bb, default);
	}

	public static IThrowCfg GetRootAsIThrowCfg(ByteBuffer _bb, IThrowCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MotionConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircumnutation MotionConfigAsICircumnutation()
	{
		return this.MotionConfig<ICircumnutation>().Value;
	}

	public IProjectileMotion MotionConfigAsIProjectileMotion()
	{
		return this.MotionConfig<IProjectileMotion>().Value;
	}

	public IThrowMotionFreeFall MotionConfigAsIThrowMotionFreeFall()
	{
		return this.MotionConfig<IThrowMotionFreeFall>().Value;
	}

	public IThrowMotionLevitate MotionConfigAsIThrowMotionLevitate()
	{
		return this.MotionConfig<IThrowMotionLevitate>().Value;
	}

	public IThrowMotionTrackTarget MotionConfigAsIThrowMotionTrackTarget()
	{
		return this.MotionConfig<IThrowMotionTrackTarget>().Value;
	}

	public static Offset<IThrowCfg> CreateIThrowCfg(FlatBufferBuilder builder, TThrowMotion MotionConfig_type = TThrowMotion.NONE, int MotionConfigOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMotionConfig(builder, MotionConfigOffset);
		AddMotionConfigType(builder, MotionConfig_type);
		return EndIThrowCfg(builder);
	}

	public static void StartIThrowCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMotionConfigType(FlatBufferBuilder builder, TThrowMotion motionConfigType)
	{
		builder.AddByte(0, (byte)motionConfigType, (byte)0);
	}

	public static void AddMotionConfig(FlatBufferBuilder builder, int motionConfigOffset)
	{
		builder.AddOffset(1, motionConfigOffset, 0);
	}

	public static Offset<IThrowCfg> EndIThrowCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowCfg>(builder.EndTable());
	}

	public IThrowCfgT UnPack()
	{
		IThrowCfgT throwCfgT = new IThrowCfgT();
		UnPackTo(throwCfgT);
		return throwCfgT;
	}

	public void UnPackTo(IThrowCfgT _o)
	{
		_o.MotionConfig = new TThrowMotionUnion();
		_o.MotionConfig.Type = MotionConfigType;
		switch (MotionConfigType)
		{
		case TThrowMotion.ICircumnutation:
			_o.MotionConfig.Value = (this.MotionConfig<ICircumnutation>().HasValue ? this.MotionConfig<ICircumnutation>().Value.UnPack() : null);
			break;
		case TThrowMotion.IProjectileMotion:
			_o.MotionConfig.Value = (this.MotionConfig<IProjectileMotion>().HasValue ? this.MotionConfig<IProjectileMotion>().Value.UnPack() : null);
			break;
		case TThrowMotion.IThrowMotionFreeFall:
			_o.MotionConfig.Value = (this.MotionConfig<IThrowMotionFreeFall>().HasValue ? this.MotionConfig<IThrowMotionFreeFall>().Value.UnPack() : null);
			break;
		case TThrowMotion.IThrowMotionLevitate:
			_o.MotionConfig.Value = (this.MotionConfig<IThrowMotionLevitate>().HasValue ? this.MotionConfig<IThrowMotionLevitate>().Value.UnPack() : null);
			break;
		case TThrowMotion.IThrowMotionTrackTarget:
			_o.MotionConfig.Value = (this.MotionConfig<IThrowMotionTrackTarget>().HasValue ? this.MotionConfig<IThrowMotionTrackTarget>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IThrowCfg> Pack(FlatBufferBuilder builder, IThrowCfgT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TThrowMotion motionConfig_type = ((_o.MotionConfig != null) ? _o.MotionConfig.Type : TThrowMotion.NONE);
		int motionConfigOffset = ((_o.MotionConfig != null) ? TThrowMotionUnion.Pack(builder, _o.MotionConfig) : 0);
		return CreateIThrowCfg(builder, motionConfig_type, motionConfigOffset);
	}
}
