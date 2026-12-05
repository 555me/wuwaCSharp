using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActivateSpecifiedPieceConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IJigsawConfig? Jigsaw
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SelfState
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

	public static IActivateSpecifiedPieceConfig GetRootAsIActivateSpecifiedPieceConfig(ByteBuffer _bb)
	{
		return GetRootAsIActivateSpecifiedPieceConfig(_bb, default);
	}

	public static IActivateSpecifiedPieceConfig GetRootAsIActivateSpecifiedPieceConfig(ByteBuffer _bb, IActivateSpecifiedPieceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateSpecifiedPieceConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSelfStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSelfStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IActivateSpecifiedPieceConfig> CreateIActivateSpecifiedPieceConfig(FlatBufferBuilder builder, Offset<IJigsawConfig> JigsawOffset = default(Offset<IJigsawConfig>), StringOffset SelfStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSelfState(builder, SelfStateOffset);
		AddJigsaw(builder, JigsawOffset);
		return EndIActivateSpecifiedPieceConfig(builder);
	}

	public static void StartIActivateSpecifiedPieceConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddJigsaw(FlatBufferBuilder builder, Offset<IJigsawConfig> jigsawOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, jigsawOffset.Value, 0);
	}

	public static void AddSelfState(FlatBufferBuilder builder, StringOffset selfStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, selfStateOffset.Value, 0);
	}

	public static Offset<IActivateSpecifiedPieceConfig> EndIActivateSpecifiedPieceConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActivateSpecifiedPieceConfig>(builder.EndTable());
	}

	public IActivateSpecifiedPieceConfigT UnPack()
	{
		IActivateSpecifiedPieceConfigT activateSpecifiedPieceConfigT = new IActivateSpecifiedPieceConfigT();
		UnPackTo(activateSpecifiedPieceConfigT);
		return activateSpecifiedPieceConfigT;
	}

	public void UnPackTo(IActivateSpecifiedPieceConfigT _o)
	{
		_o.Jigsaw = (Jigsaw.HasValue ? Jigsaw.Value.UnPack() : null);
		_o.SelfState = SelfState;
	}

	public static Offset<IActivateSpecifiedPieceConfig> Pack(FlatBufferBuilder builder, IActivateSpecifiedPieceConfigT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IJigsawConfig> jigsawOffset = ((_o.Jigsaw == null) ? default(Offset<IJigsawConfig>) : IJigsawConfig.Pack(builder, _o.Jigsaw));
		StringOffset selfStateOffset = ((_o.SelfState == null) ? default(StringOffset) : builder.CreateString(_o.SelfState));
		return CreateIActivateSpecifiedPieceConfig(builder, jigsawOffset, selfStateOffset);
	}
}
