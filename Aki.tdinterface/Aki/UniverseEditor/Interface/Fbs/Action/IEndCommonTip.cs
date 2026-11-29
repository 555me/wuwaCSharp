using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEndCommonTip : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Token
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

	public static IEndCommonTip GetRootAsIEndCommonTip(ByteBuffer _bb)
	{
		return GetRootAsIEndCommonTip(_bb, default);
	}

	public static IEndCommonTip GetRootAsIEndCommonTip(ByteBuffer _bb, IEndCommonTip obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEndCommonTip __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTokenBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTokenArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IEndCommonTip> CreateIEndCommonTip(FlatBufferBuilder builder, StringOffset TokenOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddToken(builder, TokenOffset);
		return EndIEndCommonTip(builder);
	}

	public static void StartIEndCommonTip(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddToken(FlatBufferBuilder builder, StringOffset tokenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tokenOffset.Value, 0);
	}

	public static Offset<IEndCommonTip> EndIEndCommonTip(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEndCommonTip>(builder.EndTable());
	}

	public IEndCommonTipT UnPack()
	{
		IEndCommonTipT endCommonTipT = new IEndCommonTipT();
		UnPackTo(endCommonTipT);
		return endCommonTipT;
	}

	public void UnPackTo(IEndCommonTipT _o)
	{
		_o.Token = Token;
	}

	public static Offset<IEndCommonTip> Pack(FlatBufferBuilder builder, IEndCommonTipT _o)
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
		StringOffset tokenOffset = ((_o.Token == null) ? default(StringOffset) : builder.CreateString(_o.Token));
		return CreateIEndCommonTip(builder, tokenOffset);
	}
}
