using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerChallengeTitleTypeBase : IFlatbufferObject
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

	public static IRoleTowerChallengeTitleTypeBase GetRootAsIRoleTowerChallengeTitleTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerChallengeTitleTypeBase(_bb, default);
	}

	public static IRoleTowerChallengeTitleTypeBase GetRootAsIRoleTowerChallengeTitleTypeBase(ByteBuffer _bb, IRoleTowerChallengeTitleTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerChallengeTitleTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerChallengeTitleTypeBase> CreateIRoleTowerChallengeTitleTypeBase(FlatBufferBuilder builder, ERoleTowerChallengeTitleType Type = ERoleTowerChallengeTitleType.KillProgress)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerChallengeTitleTypeBase(builder);
	}

	public static void StartIRoleTowerChallengeTitleTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerChallengeTitleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerChallengeTitleTypeBase> EndIRoleTowerChallengeTitleTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerChallengeTitleTypeBase>(builder.EndTable());
	}

	public IRoleTowerChallengeTitleTypeBaseT UnPack()
	{
		IRoleTowerChallengeTitleTypeBaseT roleTowerChallengeTitleTypeBaseT = new IRoleTowerChallengeTitleTypeBaseT();
		UnPackTo(roleTowerChallengeTitleTypeBaseT);
		return roleTowerChallengeTitleTypeBaseT;
	}

	public void UnPackTo(IRoleTowerChallengeTitleTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerChallengeTitleTypeBase> Pack(FlatBufferBuilder builder, IRoleTowerChallengeTitleTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerChallengeTitleTypeBase(builder, _o.Type);
	}
}
