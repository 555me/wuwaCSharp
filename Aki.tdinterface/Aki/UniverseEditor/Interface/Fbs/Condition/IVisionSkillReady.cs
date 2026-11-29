using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct IVisionSkillReady : IFlatbufferObject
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

	public static IVisionSkillReady GetRootAsIVisionSkillReady(ByteBuffer _bb)
	{
		return GetRootAsIVisionSkillReady(_bb, default);
	}

	public static IVisionSkillReady GetRootAsIVisionSkillReady(ByteBuffer _bb, IVisionSkillReady obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisionSkillReady __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IVisionSkillReady> CreateIVisionSkillReady(FlatBufferBuilder builder, ESkillReadyType Type = ESkillReadyType.UltimateSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIVisionSkillReady(builder);
	}

	public static void StartIVisionSkillReady(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESkillReadyType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IVisionSkillReady> EndIVisionSkillReady(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisionSkillReady>(builder.EndTable());
	}

	public IVisionSkillReadyT UnPack()
	{
		IVisionSkillReadyT visionSkillReadyT = new IVisionSkillReadyT();
		UnPackTo(visionSkillReadyT);
		return visionSkillReadyT;
	}

	public void UnPackTo(IVisionSkillReadyT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IVisionSkillReady> Pack(FlatBufferBuilder builder, IVisionSkillReadyT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIVisionSkillReady(builder, _o.Type);
	}
}
