using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILongPressInteractStyleConfigTimeBackInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELongPressInteractStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELongPressInteractStyle.Default;
			}
			return (ELongPressInteractStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TidContent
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

	public float StartProgress
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ILongPressInteractStyleConfigTimeBackInteract GetRootAsILongPressInteractStyleConfigTimeBackInteract(ByteBuffer _bb)
	{
		return GetRootAsILongPressInteractStyleConfigTimeBackInteract(_bb, default);
	}

	public static ILongPressInteractStyleConfigTimeBackInteract GetRootAsILongPressInteractStyleConfigTimeBackInteract(ByteBuffer _bb, ILongPressInteractStyleConfigTimeBackInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILongPressInteractStyleConfigTimeBackInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILongPressInteractStyleConfigTimeBackInteract> CreateILongPressInteractStyleConfigTimeBackInteract(FlatBufferBuilder builder, ELongPressInteractStyle Type = ELongPressInteractStyle.Default, StringOffset TidContentOffset = default(StringOffset), float StartProgress = 0f, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStartProgress(builder, StartProgress);
		AddTidContent(builder, TidContentOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndILongPressInteractStyleConfigTimeBackInteract(builder);
	}

	public static void StartILongPressInteractStyleConfigTimeBackInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ELongPressInteractStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidContentOffset.Value, 0);
	}

	public static void AddStartProgress(FlatBufferBuilder builder, float startProgress)
	{
		builder.AddFloat(2, startProgress, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ILongPressInteractStyleConfigTimeBackInteract> EndILongPressInteractStyleConfigTimeBackInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILongPressInteractStyleConfigTimeBackInteract>(builder.EndTable());
	}

	public ILongPressInteractStyleConfigTimeBackInteractT UnPack()
	{
		ILongPressInteractStyleConfigTimeBackInteractT longPressInteractStyleConfigTimeBackInteractT = new ILongPressInteractStyleConfigTimeBackInteractT();
		UnPackTo(longPressInteractStyleConfigTimeBackInteractT);
		return longPressInteractStyleConfigTimeBackInteractT;
	}

	public void UnPackTo(ILongPressInteractStyleConfigTimeBackInteractT _o)
	{
		_o.Type = Type;
		_o.TidContent = TidContent;
		_o.StartProgress = StartProgress;
		_o.NullMask = NullMask;
	}

	public static Offset<ILongPressInteractStyleConfigTimeBackInteract> Pack(FlatBufferBuilder builder, ILongPressInteractStyleConfigTimeBackInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		return CreateILongPressInteractStyleConfigTimeBackInteract(builder, _o.Type, tidContentOffset, _o.StartProgress, _o.NullMask);
	}
}
