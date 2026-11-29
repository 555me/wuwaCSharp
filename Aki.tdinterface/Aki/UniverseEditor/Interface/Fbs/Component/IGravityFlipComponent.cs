using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGravityFlipComponent : IFlatbufferObject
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

	public int ConfigLength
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

	public EGravityFlipType DefaultGravity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EGravityFlipType.None;
			}
			return (EGravityFlipType)__p.bb.Get(num + __p.bb_pos);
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

	public static IGravityFlipComponent GetRootAsIGravityFlipComponent(ByteBuffer _bb)
	{
		return GetRootAsIGravityFlipComponent(_bb, default);
	}

	public static IGravityFlipComponent GetRootAsIGravityFlipComponent(ByteBuffer _bb, IGravityFlipComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGravityFlipComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IGravityFlipConfig? Config(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IGravityFlipConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGravityFlipComponent> CreateIGravityFlipComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ConfigOffset = default(VectorOffset), EGravityFlipType DefaultGravity = EGravityFlipType.None, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddConfig(builder, ConfigOffset);
		AddNullMask(builder, NullMask);
		AddDefaultGravity(builder, DefaultGravity);
		AddDisabled(builder, Disabled);
		return EndIGravityFlipComponent(builder);
	}

	public static void StartIGravityFlipComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static VectorOffset CreateConfigVector(FlatBufferBuilder builder, Offset<IGravityFlipConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, Offset<IGravityFlipConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IGravityFlipConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IGravityFlipConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IGravityFlipConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IGravityFlipConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDefaultGravity(FlatBufferBuilder builder, EGravityFlipType defaultGravity)
	{
		builder.AddByte(2, (byte)defaultGravity, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IGravityFlipComponent> EndIGravityFlipComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGravityFlipComponent>(builder.EndTable());
	}

	public IGravityFlipComponentT UnPack()
	{
		IGravityFlipComponentT gravityFlipComponentT = new IGravityFlipComponentT();
		UnPackTo(gravityFlipComponentT);
		return gravityFlipComponentT;
	}

	public void UnPackTo(IGravityFlipComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = new List<IGravityFlipConfigT>();
		for (int i = 0; i < ConfigLength; i++)
		{
			_o.Config.Add(Config(i).HasValue ? Config(i).Value.UnPack() : null);
		}
		_o.DefaultGravity = DefaultGravity;
		_o.NullMask = NullMask;
	}

	public static Offset<IGravityFlipComponent> Pack(FlatBufferBuilder builder, IGravityFlipComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			Offset<IGravityFlipConfig>[] array = new Offset<IGravityFlipConfig>[_o.Config.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IGravityFlipConfig.Pack(builder, _o.Config[i]);
			}
			configOffset = CreateConfigVector(builder, array);
		}
		return CreateIGravityFlipComponent(builder, _o.Disabled, configOffset, _o.DefaultGravity, _o.NullMask);
	}
}
