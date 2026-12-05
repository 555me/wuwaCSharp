using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionPerformanceSolarSchool : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelSubType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelSubType.SolarSchool;
			}
			return (EVisualNovelSubType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TVisualNovelTransitionConfig TransitionConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TVisualNovelTransitionConfig.NONE;
			}
			return (TVisualNovelTransitionConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelTransitionPerformanceSolarSchool GetRootAsIVisualNovelTransitionPerformanceSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionPerformanceSolarSchool(_bb, default);
	}

	public static IVisualNovelTransitionPerformanceSolarSchool GetRootAsIVisualNovelTransitionPerformanceSolarSchool(ByteBuffer _bb, IVisualNovelTransitionPerformanceSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionPerformanceSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TransitionConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IVisualNovelTransitionLocation TransitionConfigAsIVisualNovelTransitionLocation()
	{
		return this.TransitionConfig<IVisualNovelTransitionLocation>().Value;
	}

	public IVisualNovelTransitionTime TransitionConfigAsIVisualNovelTransitionTime()
	{
		return this.TransitionConfig<IVisualNovelTransitionTime>().Value;
	}

	public static Offset<IVisualNovelTransitionPerformanceSolarSchool> CreateIVisualNovelTransitionPerformanceSolarSchool(FlatBufferBuilder builder, EVisualNovelSubType Type = EVisualNovelSubType.SolarSchool, TVisualNovelTransitionConfig TransitionConfig_type = TVisualNovelTransitionConfig.NONE, int TransitionConfigOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTransitionConfig(builder, TransitionConfigOffset);
		AddTransitionConfigType(builder, TransitionConfig_type);
		AddType(builder, Type);
		return EndIVisualNovelTransitionPerformanceSolarSchool(builder);
	}

	public static void StartIVisualNovelTransitionPerformanceSolarSchool(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTransitionConfigType(FlatBufferBuilder builder, TVisualNovelTransitionConfig transitionConfigType)
	{
		builder.AddByte(1, (byte)transitionConfigType, (byte)0);
	}

	public static void AddTransitionConfig(FlatBufferBuilder builder, int transitionConfigOffset)
	{
		builder.AddOffset(2, transitionConfigOffset, 0);
	}

	public static Offset<IVisualNovelTransitionPerformanceSolarSchool> EndIVisualNovelTransitionPerformanceSolarSchool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelTransitionPerformanceSolarSchool>(builder.EndTable());
	}

	public IVisualNovelTransitionPerformanceSolarSchoolT UnPack()
	{
		IVisualNovelTransitionPerformanceSolarSchoolT visualNovelTransitionPerformanceSolarSchoolT = new IVisualNovelTransitionPerformanceSolarSchoolT();
		UnPackTo(visualNovelTransitionPerformanceSolarSchoolT);
		return visualNovelTransitionPerformanceSolarSchoolT;
	}

	public void UnPackTo(IVisualNovelTransitionPerformanceSolarSchoolT _o)
	{
		_o.Type = Type;
		_o.TransitionConfig = new TVisualNovelTransitionConfigUnion();
		_o.TransitionConfig.Type = TransitionConfigType;
		switch (TransitionConfigType)
		{
		case TVisualNovelTransitionConfig.IVisualNovelTransitionLocation:
			_o.TransitionConfig.Value = (this.TransitionConfig<IVisualNovelTransitionLocation>().HasValue ? this.TransitionConfig<IVisualNovelTransitionLocation>().Value.UnPack() : null);
			break;
		case TVisualNovelTransitionConfig.IVisualNovelTransitionTime:
			_o.TransitionConfig.Value = (this.TransitionConfig<IVisualNovelTransitionTime>().HasValue ? this.TransitionConfig<IVisualNovelTransitionTime>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IVisualNovelTransitionPerformanceSolarSchool> Pack(FlatBufferBuilder builder, IVisualNovelTransitionPerformanceSolarSchoolT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TVisualNovelTransitionConfig transitionConfig_type = ((_o.TransitionConfig != null) ? _o.TransitionConfig.Type : TVisualNovelTransitionConfig.NONE);
		int transitionConfigOffset = ((_o.TransitionConfig != null) ? TVisualNovelTransitionConfigUnion.Pack(builder, _o.TransitionConfig) : 0);
		return CreateIVisualNovelTransitionPerformanceSolarSchool(builder, _o.Type, transitionConfig_type, transitionConfigOffset);
	}
}
