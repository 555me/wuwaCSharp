using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDragActorPlayComponent : IFlatbufferObject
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

	public int ConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string ExitSendSelfEvent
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

	public static IDragActorPlayComponent GetRootAsIDragActorPlayComponent(ByteBuffer _bb)
	{
		return GetRootAsIDragActorPlayComponent(_bb, default);
	}

	public static IDragActorPlayComponent GetRootAsIDragActorPlayComponent(ByteBuffer _bb, IDragActorPlayComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDragActorPlayComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDragActorPlayConfig? Configs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IDragActorPlayConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetExitSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetExitSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IDragActorPlayComponent> CreateIDragActorPlayComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ConfigsOffset = default(VectorOffset), StringOffset ExitSendSelfEventOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExitSendSelfEvent(builder, ExitSendSelfEventOffset);
		AddConfigs(builder, ConfigsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDragActorPlayComponent(builder);
	}

	public static void StartIDragActorPlayComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfigs(FlatBufferBuilder builder, VectorOffset configsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configsOffset.Value, 0);
	}

	public static VectorOffset CreateConfigsVector(FlatBufferBuilder builder, Offset<IDragActorPlayConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, Offset<IDragActorPlayConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDragActorPlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDragActorPlayConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDragActorPlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDragActorPlayConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitSendSelfEvent(FlatBufferBuilder builder, StringOffset exitSendSelfEventOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, exitSendSelfEventOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IDragActorPlayComponent> EndIDragActorPlayComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDragActorPlayComponent>(builder.EndTable());
	}

	public IDragActorPlayComponentT UnPack()
	{
		IDragActorPlayComponentT dragActorPlayComponentT = new IDragActorPlayComponentT();
		UnPackTo(dragActorPlayComponentT);
		return dragActorPlayComponentT;
	}

	public void UnPackTo(IDragActorPlayComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Configs = new List<IDragActorPlayConfigT>();
		for (int i = 0; i < ConfigsLength; i++)
		{
			_o.Configs.Add(Configs(i).HasValue ? Configs(i).Value.UnPack() : null);
		}
		_o.ExitSendSelfEvent = ExitSendSelfEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<IDragActorPlayComponent> Pack(FlatBufferBuilder builder, IDragActorPlayComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configsOffset = default;
		if (_o.Configs != null)
		{
			Offset<IDragActorPlayConfig>[] array = new Offset<IDragActorPlayConfig>[_o.Configs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDragActorPlayConfig.Pack(builder, _o.Configs[i]);
			}
			configsOffset = CreateConfigsVector(builder, array);
		}
		StringOffset exitSendSelfEventOffset = ((_o.ExitSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.ExitSendSelfEvent));
		return CreateIDragActorPlayComponent(builder, _o.Disabled, configsOffset, exitSendSelfEventOffset, _o.NullMask);
	}
}
