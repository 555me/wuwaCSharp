using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVisualNovelActivityActionSolarSchool : IFlatbufferObject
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

	public int SolarSchoolActionId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVisualNovelActivityActionSolarSchool GetRootAsIVisualNovelActivityActionSolarSchool(ByteBuffer _bb)
	{
		return GetRootAsIVisualNovelActivityActionSolarSchool(_bb, default);
	}

	public static IVisualNovelActivityActionSolarSchool GetRootAsIVisualNovelActivityActionSolarSchool(ByteBuffer _bb, IVisualNovelActivityActionSolarSchool obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisualNovelActivityActionSolarSchool __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisualNovelActivityActionSolarSchool> CreateIVisualNovelActivityActionSolarSchool(FlatBufferBuilder builder, EVisualNovelSubType Type = EVisualNovelSubType.SolarSchool, int SolarSchoolActionId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSolarSchoolActionId(builder, SolarSchoolActionId);
		AddType(builder, Type);
		return EndIVisualNovelActivityActionSolarSchool(builder);
	}

	public static void StartIVisualNovelActivityActionSolarSchool(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVisualNovelSubType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSolarSchoolActionId(FlatBufferBuilder builder, int solarSchoolActionId)
	{
		builder.AddInt(1, solarSchoolActionId, 0);
	}

	public static Offset<IVisualNovelActivityActionSolarSchool> EndIVisualNovelActivityActionSolarSchool(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisualNovelActivityActionSolarSchool>(builder.EndTable());
	}

	public IVisualNovelActivityActionSolarSchoolT UnPack()
	{
		IVisualNovelActivityActionSolarSchoolT visualNovelActivityActionSolarSchoolT = new IVisualNovelActivityActionSolarSchoolT();
		UnPackTo(visualNovelActivityActionSolarSchoolT);
		return visualNovelActivityActionSolarSchoolT;
	}

	public void UnPackTo(IVisualNovelActivityActionSolarSchoolT _o)
	{
		_o.Type = Type;
		_o.SolarSchoolActionId = SolarSchoolActionId;
	}

	public static Offset<IVisualNovelActivityActionSolarSchool> Pack(FlatBufferBuilder builder, IVisualNovelActivityActionSolarSchoolT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisualNovelActivityActionSolarSchool(builder, _o.Type, _o.SolarSchoolActionId);
	}
}
