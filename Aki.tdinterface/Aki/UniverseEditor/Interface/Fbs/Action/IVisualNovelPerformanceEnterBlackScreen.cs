using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelPerformanceEnterBlackScreen : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVisualNovelPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVisualNovelPerformanceType.Enter;
			}
			return (EVisualNovelPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float StartTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TEaseCurveType EaseCurveType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TEaseCurveType.NONE;
			}
			return (TEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float FadeInTime
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EVisualNovelBlackScreenType ScreenType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EVisualNovelBlackScreenType.Black;
			}
			return (EVisualNovelBlackScreenType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IVisualNovelPerformanceEnterBlackScreen GetRootAsIVisualNovelPerformanceEnterBlackScreen(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelPerformanceEnterBlackScreen(_bb, default);
	}

	public static IVisualNovelPerformanceEnterBlackScreen GetRootAsIVisualNovelPerformanceEnterBlackScreen(ByteBuffer _bb, IVisualNovelPerformanceEnterBlackScreen obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelPerformanceEnterBlackScreen __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EaseCurve<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEaseCurveCustom EaseCurveAsIEaseCurveCustom()
	{
		return this.EaseCurve<IEaseCurveCustom>().Value;
	}

	public IEaseCurvePreset EaseCurveAsIEaseCurvePreset()
	{
		return this.EaseCurve<IEaseCurvePreset>().Value;
	}

	public static Offset<IVisualNovelPerformanceEnterBlackScreen> CreateIVisualNovelPerformanceEnterBlackScreen(FlatBufferBuilder builder, EVisualNovelPerformanceType Type = EVisualNovelPerformanceType.Enter, float StartTime = 0f, TEaseCurveType EaseCurve_type = TEaseCurveType.NONE, int EaseCurveOffset = 0, float FadeInTime = 0f, EVisualNovelBlackScreenType ScreenType = EVisualNovelBlackScreenType.Black, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddFadeInTime(builder, FadeInTime);
		AddEaseCurve(builder, EaseCurveOffset);
		AddStartTime(builder, StartTime);
		AddNullMask(builder, NullMask);
		AddScreenType(builder, ScreenType);
		AddEaseCurveType(builder, EaseCurve_type);
		AddType(builder, Type);
		return EndIVisualNovelPerformanceEnterBlackScreen(builder);
	}

	public static void StartIVisualNovelPerformanceEnterBlackScreen(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStartTime(FlatBufferBuilder builder, float startTime)
	{
		builder.AddFloat(1, startTime, 0.0);
	}

	public static void AddEaseCurveType(FlatBufferBuilder builder, TEaseCurveType easeCurveType)
	{
		builder.AddByte(2, (byte)easeCurveType, (byte)0);
	}

	public static void AddEaseCurve(FlatBufferBuilder builder, int easeCurveOffset)
	{
		builder.AddOffset(3, easeCurveOffset, 0);
	}

	public static void AddFadeInTime(FlatBufferBuilder builder, float fadeInTime)
	{
		builder.AddFloat(4, fadeInTime, 0.0);
	}

	public static void AddScreenType(FlatBufferBuilder builder, EVisualNovelBlackScreenType screenType)
	{
		builder.AddByte(5, (byte)screenType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IVisualNovelPerformanceEnterBlackScreen> EndIVisualNovelPerformanceEnterBlackScreen(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelPerformanceEnterBlackScreen>(builder.EndTable());
	}

	public IVisualNovelPerformanceEnterBlackScreenT UnPack()
	{
		IVisualNovelPerformanceEnterBlackScreenT visualNovelPerformanceEnterBlackScreenT = new IVisualNovelPerformanceEnterBlackScreenT();
		UnPackTo(visualNovelPerformanceEnterBlackScreenT);
		return visualNovelPerformanceEnterBlackScreenT;
	}

	public void UnPackTo(IVisualNovelPerformanceEnterBlackScreenT _o)
	{
		_o.Type = Type;
		_o.StartTime = StartTime;
		_o.EaseCurve = new TEaseCurveTypeUnion();
		_o.EaseCurve.Type = EaseCurveType;
		switch (EaseCurveType)
		{
		case TEaseCurveType.IEaseCurveCustom:
			_o.EaseCurve.Value = (this.EaseCurve<IEaseCurveCustom>().HasValue ? this.EaseCurve<IEaseCurveCustom>().Value.UnPack() : null);
			break;
		case TEaseCurveType.IEaseCurvePreset:
			_o.EaseCurve.Value = (this.EaseCurve<IEaseCurvePreset>().HasValue ? this.EaseCurve<IEaseCurvePreset>().Value.UnPack() : null);
			break;
		}
		_o.FadeInTime = FadeInTime;
		_o.ScreenType = ScreenType;
		_o.NullMask = NullMask;
	}

	public static Offset<IVisualNovelPerformanceEnterBlackScreen> Pack(FlatBufferBuilder builder, IVisualNovelPerformanceEnterBlackScreenT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TEaseCurveType easeCurve_type = ((_o.EaseCurve != null) ? _o.EaseCurve.Type : TEaseCurveType.NONE);
		int easeCurveOffset = ((_o.EaseCurve != null) ? TEaseCurveTypeUnion.Pack(builder, _o.EaseCurve) : 0);
		return CreateIVisualNovelPerformanceEnterBlackScreen(builder, _o.Type, _o.StartTime, easeCurve_type, easeCurveOffset, _o.FadeInTime, _o.ScreenType, _o.NullMask);
	}
}
