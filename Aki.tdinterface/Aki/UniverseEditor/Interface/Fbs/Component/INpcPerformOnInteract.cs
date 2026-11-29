using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformOnInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Montage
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

	public bool NotInterruptMontageWhenFinishedInteract
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcPerformOnInteract GetRootAsINpcPerformOnInteract(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformOnInteract(_bb, default);
	}

	public static INpcPerformOnInteract GetRootAsINpcPerformOnInteract(ByteBuffer _bb, INpcPerformOnInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformOnInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontageBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMontageArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<INpcPerformOnInteract> CreateINpcPerformOnInteract(FlatBufferBuilder builder, StringOffset MontageOffset = default(StringOffset), bool NotInterruptMontageWhenFinishedInteract = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMontage(builder, MontageOffset);
		AddNullMask(builder, NullMask);
		AddNotInterruptMontageWhenFinishedInteract(builder, NotInterruptMontageWhenFinishedInteract);
		return EndINpcPerformOnInteract(builder);
	}

	public static void StartINpcPerformOnInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageOffset.Value, 0);
	}

	public static void AddNotInterruptMontageWhenFinishedInteract(FlatBufferBuilder builder, bool notInterruptMontageWhenFinishedInteract)
	{
		builder.AddBool(1, notInterruptMontageWhenFinishedInteract, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INpcPerformOnInteract> EndINpcPerformOnInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformOnInteract>(builder.EndTable());
	}

	public INpcPerformOnInteractT UnPack()
	{
		INpcPerformOnInteractT npcPerformOnInteractT = new INpcPerformOnInteractT();
		UnPackTo(npcPerformOnInteractT);
		return npcPerformOnInteractT;
	}

	public void UnPackTo(INpcPerformOnInteractT _o)
	{
		_o.Montage = Montage;
		_o.NotInterruptMontageWhenFinishedInteract = NotInterruptMontageWhenFinishedInteract;
		_o.NullMask = NullMask;
	}

	public static Offset<INpcPerformOnInteract> Pack(FlatBufferBuilder builder, INpcPerformOnInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		return CreateINpcPerformOnInteract(builder, montageOffset, _o.NotInterruptMontageWhenFinishedInteract, _o.NullMask);
	}
}
