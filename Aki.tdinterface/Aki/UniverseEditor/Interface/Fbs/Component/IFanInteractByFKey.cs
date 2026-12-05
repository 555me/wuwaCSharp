using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFanInteractByFKey : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFanInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFanInteractType.Hit;
			}
			return (EFanInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidInteractOptionText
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

	public static IFanInteractByFKey GetRootAsIFanInteractByFKey(ByteBuffer _bb)
	{
		return GetRootAsIFanInteractByFKey(_bb, default);
	}

	public static IFanInteractByFKey GetRootAsIFanInteractByFKey(ByteBuffer _bb, IFanInteractByFKey obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFanInteractByFKey __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidInteractOptionTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidInteractOptionTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFanInteractByFKey> CreateIFanInteractByFKey(FlatBufferBuilder builder, EFanInteractType Type = EFanInteractType.Hit, StringOffset TidInteractOptionTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTidInteractOptionText(builder, TidInteractOptionTextOffset);
		AddType(builder, Type);
		return EndIFanInteractByFKey(builder);
	}

	public static void StartIFanInteractByFKey(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFanInteractType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidInteractOptionText(FlatBufferBuilder builder, StringOffset tidInteractOptionTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidInteractOptionTextOffset.Value, 0);
	}

	public static Offset<IFanInteractByFKey> EndIFanInteractByFKey(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFanInteractByFKey>(builder.EndTable());
	}

	public IFanInteractByFKeyT UnPack()
	{
		IFanInteractByFKeyT fanInteractByFKeyT = new IFanInteractByFKeyT();
		UnPackTo(fanInteractByFKeyT);
		return fanInteractByFKeyT;
	}

	public void UnPackTo(IFanInteractByFKeyT _o)
	{
		_o.Type = Type;
		_o.TidInteractOptionText = TidInteractOptionText;
	}

	public static Offset<IFanInteractByFKey> Pack(FlatBufferBuilder builder, IFanInteractByFKeyT _o)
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
		StringOffset tidInteractOptionTextOffset = ((_o.TidInteractOptionText == null) ? default(StringOffset) : builder.CreateString(_o.TidInteractOptionText));
		return CreateIFanInteractByFKey(builder, _o.Type, tidInteractOptionTextOffset);
	}
}
