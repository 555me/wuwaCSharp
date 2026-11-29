using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsChangePlayerName : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string PlayerNameId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsChangePlayerName GetRootAsIReignsChangePlayerName(ByteBuffer _bb)
	{
		return GetRootAsIReignsChangePlayerName(_bb, default);
	}

	public static IReignsChangePlayerName GetRootAsIReignsChangePlayerName(ByteBuffer _bb, IReignsChangePlayerName obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsChangePlayerName __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPlayerNameIdBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPlayerNameIdArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IReignsChangePlayerName> CreateIReignsChangePlayerName(FlatBufferBuilder builder, StringOffset PlayerNameIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddPlayerNameId(builder, PlayerNameIdOffset);
		return EndIReignsChangePlayerName(builder);
	}

	public static void StartIReignsChangePlayerName(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddPlayerNameId(FlatBufferBuilder builder, StringOffset playerNameIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, playerNameIdOffset.Value, 0);
	}

	public static Offset<IReignsChangePlayerName> EndIReignsChangePlayerName(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsChangePlayerName>(builder.EndTable());
	}

	public IReignsChangePlayerNameT UnPack()
	{
		IReignsChangePlayerNameT reignsChangePlayerNameT = new IReignsChangePlayerNameT();
		UnPackTo(reignsChangePlayerNameT);
		return reignsChangePlayerNameT;
	}

	public void UnPackTo(IReignsChangePlayerNameT _o)
	{
		_o.PlayerNameId = PlayerNameId;
	}

	public static Offset<IReignsChangePlayerName> Pack(FlatBufferBuilder builder, IReignsChangePlayerNameT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset playerNameIdOffset = ((_o.PlayerNameId == null) ? default(StringOffset) : builder.CreateString(_o.PlayerNameId));
		return CreateIReignsChangePlayerName(builder, playerNameIdOffset);
	}
}
