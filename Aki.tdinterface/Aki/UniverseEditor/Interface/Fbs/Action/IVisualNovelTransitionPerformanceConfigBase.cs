using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelTransitionPerformanceConfigBase : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelTransitionPerformanceConfigBase GetRootAsIVisualNovelTransitionPerformanceConfigBase(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelTransitionPerformanceConfigBase(_bb, default);
	}

	public static IVisualNovelTransitionPerformanceConfigBase GetRootAsIVisualNovelTransitionPerformanceConfigBase(ByteBuffer _bb, IVisualNovelTransitionPerformanceConfigBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelTransitionPerformanceConfigBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelTransitionPerformanceConfigBase> CreateIVisualNovelTransitionPerformanceConfigBase(FlatBufferBuilder builder, EVisualNovelSubType Type = EVisualNovelSubType.SolarSchool)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisualNovelTransitionPerformanceConfigBase(builder);
	}

	public static void StartIVisualNovelTransitionPerformanceConfigBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisualNovelTransitionPerformanceConfigBase> EndIVisualNovelTransitionPerformanceConfigBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelTransitionPerformanceConfigBase>(builder.EndTable());
	}

	public IVisualNovelTransitionPerformanceConfigBaseT UnPack()
	{
		IVisualNovelTransitionPerformanceConfigBaseT visualNovelTransitionPerformanceConfigBaseT = new IVisualNovelTransitionPerformanceConfigBaseT();
		UnPackTo(visualNovelTransitionPerformanceConfigBaseT);
		return visualNovelTransitionPerformanceConfigBaseT;
	}

	public void UnPackTo(IVisualNovelTransitionPerformanceConfigBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisualNovelTransitionPerformanceConfigBase> Pack(FlatBufferBuilder builder, IVisualNovelTransitionPerformanceConfigBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelTransitionPerformanceConfigBase(builder, _o.Type);
	}
}
