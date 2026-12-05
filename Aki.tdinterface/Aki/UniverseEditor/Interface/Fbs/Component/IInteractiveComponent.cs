using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractiveComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Content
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

	public string Icon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IInteractiveComponent GetRootAsIInteractiveComponent(ByteBuffer _bb)
	{
		return GetRootAsIInteractiveComponent(_bb, default);
	}

	public static IInteractiveComponent GetRootAsIInteractiveComponent(ByteBuffer _bb, IInteractiveComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractiveComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IInteractiveComponent> CreateIInteractiveComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ContentOffset = default(StringOffset), StringOffset IconOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddIcon(builder, IconOffset);
		AddContent(builder, ContentOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIInteractiveComponent(builder);
	}

	public static void StartIInteractiveComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddContent(FlatBufferBuilder builder, StringOffset contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, StringOffset iconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, iconOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IInteractiveComponent> EndIInteractiveComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractiveComponent>(builder.EndTable());
	}

	public IInteractiveComponentT UnPack()
	{
		IInteractiveComponentT interactiveComponentT = new IInteractiveComponentT();
		UnPackTo(interactiveComponentT);
		return interactiveComponentT;
	}

	public void UnPackTo(IInteractiveComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Content = Content;
		_o.Icon = Icon;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractiveComponent> Pack(FlatBufferBuilder builder, IInteractiveComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset contentOffset = ((_o.Content == null) ? default(StringOffset) : builder.CreateString(_o.Content));
		StringOffset iconOffset = ((_o.Icon == null) ? default(StringOffset) : builder.CreateString(_o.Icon));
		return CreateIInteractiveComponent(builder, _o.Disabled, contentOffset, iconOffset, _o.NullMask);
	}
}
