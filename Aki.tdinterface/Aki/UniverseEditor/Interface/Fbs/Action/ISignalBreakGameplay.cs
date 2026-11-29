using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISignalBreakGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SignalBreakId
	{
		get
		{
			int num = __p.__offset(6);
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

	public static ISignalBreakGameplay GetRootAsISignalBreakGameplay(ByteBuffer _bb)
	{
		return GetRootAsISignalBreakGameplay(_bb, default);
	}

	public static ISignalBreakGameplay GetRootAsISignalBreakGameplay(ByteBuffer _bb, ISignalBreakGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISignalBreakGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSignalBreakIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSignalBreakIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISignalBreakGameplay> CreateISignalBreakGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, StringOffset SignalBreakIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSignalBreakId(builder, SignalBreakIdOffset);
		AddType(builder, Type);
		return EndISignalBreakGameplay(builder);
	}

	public static void StartISignalBreakGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSignalBreakId(FlatBufferBuilder builder, StringOffset signalBreakIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, signalBreakIdOffset.Value, 0);
	}

	public static Offset<ISignalBreakGameplay> EndISignalBreakGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISignalBreakGameplay>(builder.EndTable());
	}

	public ISignalBreakGameplayT UnPack()
	{
		ISignalBreakGameplayT signalBreakGameplayT = new ISignalBreakGameplayT();
		UnPackTo(signalBreakGameplayT);
		return signalBreakGameplayT;
	}

	public void UnPackTo(ISignalBreakGameplayT _o)
	{
		_o.Type = Type;
		_o.SignalBreakId = SignalBreakId;
	}

	public static Offset<ISignalBreakGameplay> Pack(FlatBufferBuilder builder, ISignalBreakGameplayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset signalBreakIdOffset = ((_o.SignalBreakId == null) ? default(StringOffset) : builder.CreateString(_o.SignalBreakId));
		return CreateISignalBreakGameplay(builder, _o.Type, signalBreakIdOffset);
	}
}
