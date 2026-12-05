using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupPerformInitiatorType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupPerformInitiatorType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupPerformInitiatorType.Player;
			}
			return (ENpcGroupPerformInitiatorType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcGroupPerformInitiatorType GetRootAsINpcGroupPerformInitiatorType(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupPerformInitiatorType(_bb, default);
	}

	public static INpcGroupPerformInitiatorType GetRootAsINpcGroupPerformInitiatorType(ByteBuffer _bb, INpcGroupPerformInitiatorType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupPerformInitiatorType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcGroupPerformInitiatorType> CreateINpcGroupPerformInitiatorType(FlatBufferBuilder builder, ENpcGroupPerformInitiatorType Type = ENpcGroupPerformInitiatorType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcGroupPerformInitiatorType(builder);
	}

	public static void StartINpcGroupPerformInitiatorType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupPerformInitiatorType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcGroupPerformInitiatorType> EndINpcGroupPerformInitiatorType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupPerformInitiatorType>(builder.EndTable());
	}

	public INpcGroupPerformInitiatorTypeT UnPack()
	{
		INpcGroupPerformInitiatorTypeT npcGroupPerformInitiatorTypeT = new INpcGroupPerformInitiatorTypeT();
		UnPackTo(npcGroupPerformInitiatorTypeT);
		return npcGroupPerformInitiatorTypeT;
	}

	public void UnPackTo(INpcGroupPerformInitiatorTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcGroupPerformInitiatorType> Pack(FlatBufferBuilder builder, INpcGroupPerformInitiatorTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcGroupPerformInitiatorType(builder, _o.Type);
	}
}
