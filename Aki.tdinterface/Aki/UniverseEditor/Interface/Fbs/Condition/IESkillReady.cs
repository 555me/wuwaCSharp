using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IESkillReady : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESkillReadyType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESkillReadyType.UltimateSkill;
			}
			return (ESkillReadyType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IESkillReady GetRootAsIESkillReady(ByteBuffer _bb)
	{
		return GetRootAsIESkillReady(_bb, default);
	}

	public static IESkillReady GetRootAsIESkillReady(ByteBuffer _bb, IESkillReady obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IESkillReady __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IESkillReady> CreateIESkillReady(FlatBufferBuilder builder, ESkillReadyType Type = ESkillReadyType.UltimateSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIESkillReady(builder);
	}

	public static void StartIESkillReady(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillReadyType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IESkillReady> EndIESkillReady(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IESkillReady>(builder.EndTable());
	}

	public IESkillReadyT UnPack()
	{
		IESkillReadyT iESkillReadyT = new IESkillReadyT();
		UnPackTo(iESkillReadyT);
		return iESkillReadyT;
	}

	public void UnPackTo(IESkillReadyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IESkillReady> Pack(FlatBufferBuilder builder, IESkillReadyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIESkillReady(builder, _o.Type);
	}
}
