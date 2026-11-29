using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITeleportSceneEffect : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string WorldEffectPath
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

	public string ScreenEffectPath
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

	public static ITeleportSceneEffect GetRootAsITeleportSceneEffect(ByteBuffer _bb)
	{
		return GetRootAsITeleportSceneEffect(_bb, default);
	}

	public static ITeleportSceneEffect GetRootAsITeleportSceneEffect(ByteBuffer _bb, ITeleportSceneEffect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportSceneEffect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWorldEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetWorldEffectPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetScreenEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetScreenEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITeleportSceneEffect> CreateITeleportSceneEffect(FlatBufferBuilder builder, StringOffset WorldEffectPathOffset = default(StringOffset), StringOffset ScreenEffectPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScreenEffectPath(builder, ScreenEffectPathOffset);
		AddWorldEffectPath(builder, WorldEffectPathOffset);
		return EndITeleportSceneEffect(builder);
	}

	public static void StartITeleportSceneEffect(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddWorldEffectPath(FlatBufferBuilder builder, StringOffset worldEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, worldEffectPathOffset.Value, 0);
	}

	public static void AddScreenEffectPath(FlatBufferBuilder builder, StringOffset screenEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, screenEffectPathOffset.Value, 0);
	}

	public static Offset<ITeleportSceneEffect> EndITeleportSceneEffect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportSceneEffect>(builder.EndTable());
	}

	public ITeleportSceneEffectT UnPack()
	{
		ITeleportSceneEffectT teleportSceneEffectT = new ITeleportSceneEffectT();
		UnPackTo(teleportSceneEffectT);
		return teleportSceneEffectT;
	}

	public void UnPackTo(ITeleportSceneEffectT _o)
	{
		_o.WorldEffectPath = WorldEffectPath;
		_o.ScreenEffectPath = ScreenEffectPath;
	}

	public static Offset<ITeleportSceneEffect> Pack(FlatBufferBuilder builder, ITeleportSceneEffectT _o)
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
		StringOffset worldEffectPathOffset = ((_o.WorldEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.WorldEffectPath));
		StringOffset screenEffectPathOffset = ((_o.ScreenEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.ScreenEffectPath));
		return CreateITeleportSceneEffect(builder, worldEffectPathOffset, screenEffectPathOffset);
	}
}
