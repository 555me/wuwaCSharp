using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionWithCharacterDisplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StyleId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITeleportTransitionWithCharacterDisplay GetRootAsITeleportTransitionWithCharacterDisplay(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionWithCharacterDisplay(_bb, default);
	}

	public static ITeleportTransitionWithCharacterDisplay GetRootAsITeleportTransitionWithCharacterDisplay(ByteBuffer _bb, ITeleportTransitionWithCharacterDisplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionWithCharacterDisplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITeleportTransitionWithCharacterDisplay> CreateITeleportTransitionWithCharacterDisplay(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, int StyleId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStyleId(builder, StyleId);
		AddType(builder, Type);
		return EndITeleportTransitionWithCharacterDisplay(builder);
	}

	public static void StartITeleportTransitionWithCharacterDisplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStyleId(FlatBufferBuilder builder, int styleId)
	{
		builder.AddInt(1, styleId, 0);
	}

	public static Offset<ITeleportTransitionWithCharacterDisplay> EndITeleportTransitionWithCharacterDisplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionWithCharacterDisplay>(builder.EndTable());
	}

	public ITeleportTransitionWithCharacterDisplayT UnPack()
	{
		ITeleportTransitionWithCharacterDisplayT teleportTransitionWithCharacterDisplayT = new ITeleportTransitionWithCharacterDisplayT();
		UnPackTo(teleportTransitionWithCharacterDisplayT);
		return teleportTransitionWithCharacterDisplayT;
	}

	public void UnPackTo(ITeleportTransitionWithCharacterDisplayT _o)
	{
		_o.Type = Type;
		_o.StyleId = StyleId;
	}

	public static Offset<ITeleportTransitionWithCharacterDisplay> Pack(FlatBufferBuilder builder, ITeleportTransitionWithCharacterDisplayT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITeleportTransitionWithCharacterDisplay(builder, _o.Type, _o.StyleId);
	}
}
