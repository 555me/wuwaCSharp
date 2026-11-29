using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerChallengeTitlePhantomExp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoleTowerChallengeTitleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoleTowerChallengeTitleType.KillProgress;
			}
			return (ERoleTowerChallengeTitleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTowerChallengeTitlePhantomExp GetRootAsIRoleTowerChallengeTitlePhantomExp(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerChallengeTitlePhantomExp(_bb, default);
	}

	public static IRoleTowerChallengeTitlePhantomExp GetRootAsIRoleTowerChallengeTitlePhantomExp(ByteBuffer _bb, IRoleTowerChallengeTitlePhantomExp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerChallengeTitlePhantomExp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerChallengeTitlePhantomExp> CreateIRoleTowerChallengeTitlePhantomExp(FlatBufferBuilder builder, ERoleTowerChallengeTitleType Type = ERoleTowerChallengeTitleType.KillProgress)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerChallengeTitlePhantomExp(builder);
	}

	public static void StartIRoleTowerChallengeTitlePhantomExp(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerChallengeTitleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerChallengeTitlePhantomExp> EndIRoleTowerChallengeTitlePhantomExp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerChallengeTitlePhantomExp>(builder.EndTable());
	}

	public IRoleTowerChallengeTitlePhantomExpT UnPack()
	{
		IRoleTowerChallengeTitlePhantomExpT roleTowerChallengeTitlePhantomExpT = new IRoleTowerChallengeTitlePhantomExpT();
		UnPackTo(roleTowerChallengeTitlePhantomExpT);
		return roleTowerChallengeTitlePhantomExpT;
	}

	public void UnPackTo(IRoleTowerChallengeTitlePhantomExpT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerChallengeTitlePhantomExp> Pack(FlatBufferBuilder builder, IRoleTowerChallengeTitlePhantomExpT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerChallengeTitlePhantomExp(builder, _o.Type);
	}
}
