using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ILoopTeleportClientPlayEffectBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELoopTeleportClientEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELoopTeleportClientEffectType.ScreenEffect;
			}
			return (ELoopTeleportClientEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Path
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

	public static ILoopTeleportClientPlayEffectBase GetRootAsILoopTeleportClientPlayEffectBase(ByteBuffer _bb)
	{
		return GetRootAsILoopTeleportClientPlayEffectBase(_bb, default);
	}

	public static ILoopTeleportClientPlayEffectBase GetRootAsILoopTeleportClientPlayEffectBase(ByteBuffer _bb, ILoopTeleportClientPlayEffectBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopTeleportClientPlayEffectBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILoopTeleportClientPlayEffectBase> CreateILoopTeleportClientPlayEffectBase(FlatBufferBuilder builder, ELoopTeleportClientEffectType Type = ELoopTeleportClientEffectType.ScreenEffect, StringOffset PathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPath(builder, PathOffset);
		AddType(builder, Type);
		return EndILoopTeleportClientPlayEffectBase(builder);
	}

	public static void StartILoopTeleportClientPlayEffectBase(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELoopTeleportClientEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathOffset.Value, 0);
	}

	public static Offset<ILoopTeleportClientPlayEffectBase> EndILoopTeleportClientPlayEffectBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILoopTeleportClientPlayEffectBase>(builder.EndTable());
	}

	public ILoopTeleportClientPlayEffectBaseT UnPack()
	{
		ILoopTeleportClientPlayEffectBaseT loopTeleportClientPlayEffectBaseT = new ILoopTeleportClientPlayEffectBaseT();
		UnPackTo(loopTeleportClientPlayEffectBaseT);
		return loopTeleportClientPlayEffectBaseT;
	}

	public void UnPackTo(ILoopTeleportClientPlayEffectBaseT _o)
	{
		_o.Type = Type;
		_o.Path = Path;
	}

	public static Offset<ILoopTeleportClientPlayEffectBase> Pack(FlatBufferBuilder builder, ILoopTeleportClientPlayEffectBaseT _o)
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
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		return CreateILoopTeleportClientPlayEffectBase(builder, _o.Type, pathOffset);
	}
}
