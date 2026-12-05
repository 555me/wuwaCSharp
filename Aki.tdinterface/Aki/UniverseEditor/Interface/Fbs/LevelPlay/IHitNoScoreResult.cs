using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IHitNoScoreResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitNoScoreResult GetRootAsIHitNoScoreResult(ByteBuffer _bb)
	{
		return GetRootAsIHitNoScoreResult(_bb, default);
	}

	public static IHitNoScoreResult GetRootAsIHitNoScoreResult(ByteBuffer _bb, IHitNoScoreResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitNoScoreResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitNoScoreResult> CreateIHitNoScoreResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitNoScoreResult(builder);
	}

	public static void StartIHitNoScoreResult(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitNoScoreResult> EndIHitNoScoreResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitNoScoreResult>(builder.EndTable());
	}

	public IHitNoScoreResultT UnPack()
	{
		IHitNoScoreResultT hitNoScoreResultT = new IHitNoScoreResultT();
		UnPackTo(hitNoScoreResultT);
		return hitNoScoreResultT;
	}

	public void UnPackTo(IHitNoScoreResultT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitNoScoreResult> Pack(FlatBufferBuilder builder, IHitNoScoreResultT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitNoScoreResult(builder, _o.Type);
	}
}
