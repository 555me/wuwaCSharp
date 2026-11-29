using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextGuideUiScaleConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MinDist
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

	public int MaxDist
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

	public float MinScale
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxScale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ESceneTextGuideUiScaleType ScaleType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return ESceneTextGuideUiScaleType.FarBigNearSmall;
			}
			return (ESceneTextGuideUiScaleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneTextGuideUiScaleConfig GetRootAsISceneTextGuideUiScaleConfig(ByteBuffer _bb)
	{
		return GetRootAsISceneTextGuideUiScaleConfig(_bb, default);
	}

	public static ISceneTextGuideUiScaleConfig GetRootAsISceneTextGuideUiScaleConfig(ByteBuffer _bb, ISceneTextGuideUiScaleConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextGuideUiScaleConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneTextGuideUiScaleConfig> CreateISceneTextGuideUiScaleConfig(FlatBufferBuilder builder, int MinDist = 0, int MaxDist = 0, float MinScale = 0f, float MaxScale = 0f, ESceneTextGuideUiScaleType ScaleType = ESceneTextGuideUiScaleType.FarBigNearSmall)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMaxScale(builder, MaxScale);
		AddMinScale(builder, MinScale);
		AddMaxDist(builder, MaxDist);
		AddMinDist(builder, MinDist);
		AddScaleType(builder, ScaleType);
		return EndISceneTextGuideUiScaleConfig(builder);
	}

	public static void StartISceneTextGuideUiScaleConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddMinDist(FlatBufferBuilder builder, int minDist)
	{
		builder.AddInt(0, minDist, 0);
	}

	public static void AddMaxDist(FlatBufferBuilder builder, int maxDist)
	{
		builder.AddInt(1, maxDist, 0);
	}

	public static void AddMinScale(FlatBufferBuilder builder, float minScale)
	{
		builder.AddFloat(2, minScale, 0.0);
	}

	public static void AddMaxScale(FlatBufferBuilder builder, float maxScale)
	{
		builder.AddFloat(3, maxScale, 0.0);
	}

	public static void AddScaleType(FlatBufferBuilder builder, ESceneTextGuideUiScaleType scaleType)
	{
		builder.AddByte(4, (byte)scaleType, (byte)0);
	}

	public static Offset<ISceneTextGuideUiScaleConfig> EndISceneTextGuideUiScaleConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextGuideUiScaleConfig>(builder.EndTable());
	}

	public ISceneTextGuideUiScaleConfigT UnPack()
	{
		ISceneTextGuideUiScaleConfigT sceneTextGuideUiScaleConfigT = new ISceneTextGuideUiScaleConfigT();
		UnPackTo(sceneTextGuideUiScaleConfigT);
		return sceneTextGuideUiScaleConfigT;
	}

	public void UnPackTo(ISceneTextGuideUiScaleConfigT _o)
	{
		_o.MinDist = MinDist;
		_o.MaxDist = MaxDist;
		_o.MinScale = MinScale;
		_o.MaxScale = MaxScale;
		_o.ScaleType = ScaleType;
	}

	public static Offset<ISceneTextGuideUiScaleConfig> Pack(FlatBufferBuilder builder, ISceneTextGuideUiScaleConfigT _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISceneTextGuideUiScaleConfig(builder, _o.MinDist, _o.MaxDist, _o.MinScale, _o.MaxScale, _o.ScaleType);
	}
}
