using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillLonelyDollPollutant : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return (EExploreSkillInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillLonelyDollPollutant GetRootAsIExploreSkillLonelyDollPollutant(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillLonelyDollPollutant(_bb, default);
	}

	public static IExploreSkillLonelyDollPollutant GetRootAsIExploreSkillLonelyDollPollutant(ByteBuffer _bb, IExploreSkillLonelyDollPollutant obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillLonelyDollPollutant __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillLonelyDollPollutant> CreateIExploreSkillLonelyDollPollutant(FlatBufferBuilder builder, EExploreSkillInteractType Type = EExploreSkillInteractType.PullGiant)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExploreSkillLonelyDollPollutant(builder);
	}

	public static void StartIExploreSkillLonelyDollPollutant(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExploreSkillLonelyDollPollutant> EndIExploreSkillLonelyDollPollutant(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillLonelyDollPollutant>(builder.EndTable());
	}

	public IExploreSkillLonelyDollPollutantT UnPack()
	{
		IExploreSkillLonelyDollPollutantT exploreSkillLonelyDollPollutantT = new IExploreSkillLonelyDollPollutantT();
		UnPackTo(exploreSkillLonelyDollPollutantT);
		return exploreSkillLonelyDollPollutantT;
	}

	public void UnPackTo(IExploreSkillLonelyDollPollutantT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExploreSkillLonelyDollPollutant> Pack(FlatBufferBuilder builder, IExploreSkillLonelyDollPollutantT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreSkillLonelyDollPollutant(builder, _o.Type);
	}
}
