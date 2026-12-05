using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTowerChallengeTitleCurrentFloor : IFlatbufferObject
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

	public static IRoleTowerChallengeTitleCurrentFloor GetRootAsIRoleTowerChallengeTitleCurrentFloor(ByteBuffer _bb)
	{
		return GetRootAsIRoleTowerChallengeTitleCurrentFloor(_bb, default);
	}

	public static IRoleTowerChallengeTitleCurrentFloor GetRootAsIRoleTowerChallengeTitleCurrentFloor(ByteBuffer _bb, IRoleTowerChallengeTitleCurrentFloor obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTowerChallengeTitleCurrentFloor __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTowerChallengeTitleCurrentFloor> CreateIRoleTowerChallengeTitleCurrentFloor(FlatBufferBuilder builder, ERoleTowerChallengeTitleType Type = ERoleTowerChallengeTitleType.KillProgress)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTowerChallengeTitleCurrentFloor(builder);
	}

	public static void StartIRoleTowerChallengeTitleCurrentFloor(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERoleTowerChallengeTitleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTowerChallengeTitleCurrentFloor> EndIRoleTowerChallengeTitleCurrentFloor(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTowerChallengeTitleCurrentFloor>(builder.EndTable());
	}

	public IRoleTowerChallengeTitleCurrentFloorT UnPack()
	{
		IRoleTowerChallengeTitleCurrentFloorT roleTowerChallengeTitleCurrentFloorT = new IRoleTowerChallengeTitleCurrentFloorT();
		UnPackTo(roleTowerChallengeTitleCurrentFloorT);
		return roleTowerChallengeTitleCurrentFloorT;
	}

	public void UnPackTo(IRoleTowerChallengeTitleCurrentFloorT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTowerChallengeTitleCurrentFloor> Pack(FlatBufferBuilder builder, IRoleTowerChallengeTitleCurrentFloorT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTowerChallengeTitleCurrentFloor(builder, _o.Type);
	}
}
