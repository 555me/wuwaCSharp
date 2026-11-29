using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public struct ICustomTextGm : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGmCommand Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGmCommand.SkipToLevelPlayNode;
			}
			return (EGmCommand)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Text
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

	public static ICustomTextGm GetRootAsICustomTextGm(ByteBuffer _bb)
	{
		return GetRootAsICustomTextGm(_bb, default);
	}

	public static ICustomTextGm GetRootAsICustomTextGm(ByteBuffer _bb, ICustomTextGm obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICustomTextGm __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTextArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICustomTextGm> CreateICustomTextGm(FlatBufferBuilder builder, EGmCommand Type = EGmCommand.SkipToLevelPlayNode, StringOffset TextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddText(builder, TextOffset);
		AddType(builder, Type);
		return EndICustomTextGm(builder);
	}

	public static void StartICustomTextGm(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGmCommand type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddText(FlatBufferBuilder builder, StringOffset textOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, textOffset.Value, 0);
	}

	public static Offset<ICustomTextGm> EndICustomTextGm(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICustomTextGm>(builder.EndTable());
	}

	public ICustomTextGmT UnPack()
	{
		ICustomTextGmT customTextGmT = new ICustomTextGmT();
		UnPackTo(customTextGmT);
		return customTextGmT;
	}

	public void UnPackTo(ICustomTextGmT _o)
	{
		_o.Type = Type;
		_o.Text = Text;
	}

	public static Offset<ICustomTextGm> Pack(FlatBufferBuilder builder, ICustomTextGmT _o)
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
		StringOffset textOffset = ((_o.Text == null) ? default(StringOffset) : builder.CreateString(_o.Text));
		return CreateICustomTextGm(builder, _o.Type, textOffset);
	}
}
