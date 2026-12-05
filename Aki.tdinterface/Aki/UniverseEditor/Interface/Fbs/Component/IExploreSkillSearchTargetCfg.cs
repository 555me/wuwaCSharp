using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IExploreSkillSearchTargetCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExploreSkillSearchTargetCfg Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExploreSkillSearchTargetCfg.AngleWeight;
			}
			return (EExploreSkillSearchTargetCfg)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IExploreSkillSearchTargetCfg GetRootAsIExploreSkillSearchTargetCfg(ByteBuffer _bb)
	{
		return GetRootAsIExploreSkillSearchTargetCfg(_bb, default);
	}

	public static IExploreSkillSearchTargetCfg GetRootAsIExploreSkillSearchTargetCfg(ByteBuffer _bb, IExploreSkillSearchTargetCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExploreSkillSearchTargetCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExploreSkillSearchTargetCfg> CreateIExploreSkillSearchTargetCfg(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg Type = EExploreSkillSearchTargetCfg.AngleWeight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIExploreSkillSearchTargetCfg(builder);
	}

	public static void StartIExploreSkillSearchTargetCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EExploreSkillSearchTargetCfg type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IExploreSkillSearchTargetCfg> EndIExploreSkillSearchTargetCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExploreSkillSearchTargetCfg>(builder.EndTable());
	}

	public IExploreSkillSearchTargetCfgT UnPack()
	{
		IExploreSkillSearchTargetCfgT exploreSkillSearchTargetCfgT = new IExploreSkillSearchTargetCfgT();
		UnPackTo(exploreSkillSearchTargetCfgT);
		return exploreSkillSearchTargetCfgT;
	}

	public void UnPackTo(IExploreSkillSearchTargetCfgT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IExploreSkillSearchTargetCfg> Pack(FlatBufferBuilder builder, IExploreSkillSearchTargetCfgT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIExploreSkillSearchTargetCfg(builder, _o.Type);
	}
}
