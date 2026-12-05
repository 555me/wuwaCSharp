using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiAnimConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string UiStartAnimName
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

	public string UiEndAnimName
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

	public static IUiAnimConfig GetRootAsIUiAnimConfig(ByteBuffer _bb)
	{
		return GetRootAsIUiAnimConfig(_bb, default);
	}

	public static IUiAnimConfig GetRootAsIUiAnimConfig(ByteBuffer _bb, IUiAnimConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiAnimConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetUiStartAnimNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetUiStartAnimNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetUiEndAnimNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetUiEndAnimNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IUiAnimConfig> CreateIUiAnimConfig(FlatBufferBuilder builder, StringOffset UiStartAnimNameOffset = default(StringOffset), StringOffset UiEndAnimNameOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddUiEndAnimName(builder, UiEndAnimNameOffset);
		AddUiStartAnimName(builder, UiStartAnimNameOffset);
		return EndIUiAnimConfig(builder);
	}

	public static void StartIUiAnimConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddUiStartAnimName(FlatBufferBuilder builder, StringOffset uiStartAnimNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, uiStartAnimNameOffset.Value, 0);
	}

	public static void AddUiEndAnimName(FlatBufferBuilder builder, StringOffset uiEndAnimNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, uiEndAnimNameOffset.Value, 0);
	}

	public static Offset<IUiAnimConfig> EndIUiAnimConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUiAnimConfig>(builder.EndTable());
	}

	public IUiAnimConfigT UnPack()
	{
		IUiAnimConfigT uiAnimConfigT = new IUiAnimConfigT();
		UnPackTo(uiAnimConfigT);
		return uiAnimConfigT;
	}

	public void UnPackTo(IUiAnimConfigT _o)
	{
		_o.UiStartAnimName = UiStartAnimName;
		_o.UiEndAnimName = UiEndAnimName;
	}

	public static Offset<IUiAnimConfig> Pack(FlatBufferBuilder builder, IUiAnimConfigT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset uiStartAnimNameOffset = ((_o.UiStartAnimName == null) ? default(StringOffset) : builder.CreateString(_o.UiStartAnimName));
		StringOffset uiEndAnimNameOffset = ((_o.UiEndAnimName == null) ? default(StringOffset) : builder.CreateString(_o.UiEndAnimName));
		return CreateIUiAnimConfig(builder, uiStartAnimNameOffset, uiEndAnimNameOffset);
	}
}
