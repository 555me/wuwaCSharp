using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReignsChangeBackground : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Background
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

	public EReignsBackgroundChangeMode ChangeMode
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EReignsBackgroundChangeMode.Instant;
			}
			return (EReignsBackgroundChangeMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsChangeBackground GetRootAsIReignsChangeBackground(ByteBuffer _bb)
	{
		return GetRootAsIReignsChangeBackground(_bb, default);
	}

	public static IReignsChangeBackground GetRootAsIReignsChangeBackground(ByteBuffer _bb, IReignsChangeBackground obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsChangeBackground __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetBackgroundBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetBackgroundArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IReignsChangeBackground> CreateIReignsChangeBackground(FlatBufferBuilder builder, StringOffset BackgroundOffset = default(StringOffset), EReignsBackgroundChangeMode ChangeMode = EReignsBackgroundChangeMode.Instant)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBackground(builder, BackgroundOffset);
		AddChangeMode(builder, ChangeMode);
		return EndIReignsChangeBackground(builder);
	}

	public static void StartIReignsChangeBackground(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddBackground(FlatBufferBuilder builder, StringOffset backgroundOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, backgroundOffset.Value, 0);
	}

	public static void AddChangeMode(FlatBufferBuilder builder, EReignsBackgroundChangeMode changeMode)
	{
		builder.AddByte(1, (byte)changeMode, (byte)0);
	}

	public static Offset<IReignsChangeBackground> EndIReignsChangeBackground(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsChangeBackground>(builder.EndTable());
	}

	public IReignsChangeBackgroundT UnPack()
	{
		IReignsChangeBackgroundT reignsChangeBackgroundT = new IReignsChangeBackgroundT();
		UnPackTo(reignsChangeBackgroundT);
		return reignsChangeBackgroundT;
	}

	public void UnPackTo(IReignsChangeBackgroundT _o)
	{
		_o.Background = Background;
		_o.ChangeMode = ChangeMode;
	}

	public static Offset<IReignsChangeBackground> Pack(FlatBufferBuilder builder, IReignsChangeBackgroundT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset backgroundOffset = ((_o.Background == null) ? default(StringOffset) : builder.CreateString(_o.Background));
		return CreateIReignsChangeBackground(builder, backgroundOffset, _o.ChangeMode);
	}
}
