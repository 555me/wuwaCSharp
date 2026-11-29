using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLookAtPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTargetType.Player;
			}
			return (ECommonTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcLookAtPlayer GetRootAsINpcLookAtPlayer(ByteBuffer _bb)
	{
		return GetRootAsINpcLookAtPlayer(_bb, default);
	}

	public static INpcLookAtPlayer GetRootAsINpcLookAtPlayer(ByteBuffer _bb, INpcLookAtPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLookAtPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcLookAtPlayer> CreateINpcLookAtPlayer(FlatBufferBuilder builder, ECommonTargetType Type = ECommonTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndINpcLookAtPlayer(builder);
	}

	public static void StartINpcLookAtPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<INpcLookAtPlayer> EndINpcLookAtPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcLookAtPlayer>(builder.EndTable());
	}

	public INpcLookAtPlayerT UnPack()
	{
		INpcLookAtPlayerT npcLookAtPlayerT = new INpcLookAtPlayerT();
		UnPackTo(npcLookAtPlayerT);
		return npcLookAtPlayerT;
	}

	public void UnPackTo(INpcLookAtPlayerT _o)
	{
		_o.Type = Type;
	}

	public static Offset<INpcLookAtPlayer> Pack(FlatBufferBuilder builder, INpcLookAtPlayerT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINpcLookAtPlayer(builder, _o.Type);
	}
}
