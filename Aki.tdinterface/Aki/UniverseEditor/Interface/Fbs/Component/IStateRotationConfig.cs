using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStateRotationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string State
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IStartRotationConfig? StartRotationConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IStartRotationConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string RotatePoint
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int RotationConfigLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int KeyRotatorConfigLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int AxisAngleMethodConfigLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool KeepLastRotation
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IStateRotationConfig GetRootAsIStateRotationConfig(ByteBuffer _bb)
	{
		return GetRootAsIStateRotationConfig(_bb, default);
	}

	public static IStateRotationConfig GetRootAsIStateRotationConfig(ByteBuffer _bb, IStateRotationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStateRotationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetRotatePointBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRotatePointArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public IRotationConfig? RotationConfig(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IRotationConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IKeyRotatorConfig? KeyRotatorConfig(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IKeyRotatorConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IAxisAngleMethodConfig? AxisAngleMethodConfig(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IAxisAngleMethodConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IStateRotationConfig> CreateIStateRotationConfig(FlatBufferBuilder builder, StringOffset StateOffset = default(StringOffset), bool IsLoop = false, Offset<IStartRotationConfig> StartRotationConfigOffset = default(Offset<IStartRotationConfig>), StringOffset RotatePointOffset = default(StringOffset), VectorOffset RotationConfigOffset = default(VectorOffset), VectorOffset KeyRotatorConfigOffset = default(VectorOffset), VectorOffset AxisAngleMethodConfigOffset = default(VectorOffset), bool KeepLastRotation = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddAxisAngleMethodConfig(builder, AxisAngleMethodConfigOffset);
		AddKeyRotatorConfig(builder, KeyRotatorConfigOffset);
		AddRotationConfig(builder, RotationConfigOffset);
		AddRotatePoint(builder, RotatePointOffset);
		AddStartRotationConfig(builder, StartRotationConfigOffset);
		AddState(builder, StateOffset);
		AddNullMask(builder, NullMask);
		AddKeepLastRotation(builder, KeepLastRotation);
		AddIsLoop(builder, IsLoop);
		return EndIStateRotationConfig(builder);
	}

	public static void StartIStateRotationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stateOffset.Value, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(1, isLoop, false);
	}

	public static void AddStartRotationConfig(FlatBufferBuilder builder, Offset<IStartRotationConfig> startRotationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, startRotationConfigOffset.Value, 0);
	}

	public static void AddRotatePoint(FlatBufferBuilder builder, StringOffset rotatePointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotatePointOffset.Value, 0);
	}

	public static void AddRotationConfig(FlatBufferBuilder builder, VectorOffset rotationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotationConfigOffset.Value, 0);
	}

	public static VectorOffset CreateRotationConfigVector(FlatBufferBuilder builder, Offset<IRotationConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationConfigVectorBlock(FlatBufferBuilder builder, Offset<IRotationConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IRotationConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IRotationConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IRotationConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRotationConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IRotationConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRotationConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeyRotatorConfig(FlatBufferBuilder builder, VectorOffset keyRotatorConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, keyRotatorConfigOffset.Value, 0);
	}

	public static VectorOffset CreateKeyRotatorConfigVector(FlatBufferBuilder builder, Offset<IKeyRotatorConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyRotatorConfigVectorBlock(FlatBufferBuilder builder, Offset<IKeyRotatorConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IKeyRotatorConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyRotatorConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IKeyRotatorConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IKeyRotatorConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeyRotatorConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IKeyRotatorConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKeyRotatorConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAxisAngleMethodConfig(FlatBufferBuilder builder, VectorOffset axisAngleMethodConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, axisAngleMethodConfigOffset.Value, 0);
	}

	public static VectorOffset CreateAxisAngleMethodConfigVector(FlatBufferBuilder builder, Offset<IAxisAngleMethodConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAxisAngleMethodConfigVectorBlock(FlatBufferBuilder builder, Offset<IAxisAngleMethodConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAxisAngleMethodConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAxisAngleMethodConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAxisAngleMethodConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAxisAngleMethodConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAxisAngleMethodConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAxisAngleMethodConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAxisAngleMethodConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddKeepLastRotation(FlatBufferBuilder builder, bool keepLastRotation)
	{
		builder.AddBool(7, keepLastRotation, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IStateRotationConfig> EndIStateRotationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStateRotationConfig>(builder.EndTable());
	}

	public IStateRotationConfigT UnPack()
	{
		IStateRotationConfigT stateRotationConfigT = new IStateRotationConfigT();
		UnPackTo(stateRotationConfigT);
		return stateRotationConfigT;
	}

	public void UnPackTo(IStateRotationConfigT _o)
	{
		_o.State = State;
		_o.IsLoop = IsLoop;
		_o.StartRotationConfig = (StartRotationConfig.HasValue ? StartRotationConfig.Value.UnPack() : null);
		_o.RotatePoint = RotatePoint;
		_o.RotationConfig = new List<IRotationConfigT>();
		for (int i = 0; i < RotationConfigLength; i++)
		{
			_o.RotationConfig.Add(RotationConfig(i).HasValue ? RotationConfig(i).Value.UnPack() : null);
		}
		_o.KeyRotatorConfig = new List<IKeyRotatorConfigT>();
		for (int j = 0; j < KeyRotatorConfigLength; j++)
		{
			_o.KeyRotatorConfig.Add(KeyRotatorConfig(j).HasValue ? KeyRotatorConfig(j).Value.UnPack() : null);
		}
		_o.AxisAngleMethodConfig = new List<IAxisAngleMethodConfigT>();
		for (int k = 0; k < AxisAngleMethodConfigLength; k++)
		{
			_o.AxisAngleMethodConfig.Add(AxisAngleMethodConfig(k).HasValue ? AxisAngleMethodConfig(k).Value.UnPack() : null);
		}
		_o.KeepLastRotation = KeepLastRotation;
		_o.NullMask = NullMask;
	}

	public static Offset<IStateRotationConfig> Pack(FlatBufferBuilder builder, IStateRotationConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		Offset<IStartRotationConfig> startRotationConfigOffset = ((_o.StartRotationConfig == null) ? default(Offset<IStartRotationConfig>) : IStartRotationConfig.Pack(builder, _o.StartRotationConfig));
		StringOffset rotatePointOffset = ((_o.RotatePoint == null) ? default(StringOffset) : builder.CreateString(_o.RotatePoint));
		VectorOffset rotationConfigOffset = default;
		if (_o.RotationConfig != null)
		{
			Offset<IRotationConfig>[] array = new Offset<IRotationConfig>[_o.RotationConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IRotationConfig.Pack(builder, _o.RotationConfig[i]);
			}
			rotationConfigOffset = CreateRotationConfigVector(builder, array);
		}
		VectorOffset keyRotatorConfigOffset = default;
		if (_o.KeyRotatorConfig != null)
		{
			Offset<IKeyRotatorConfig>[] array2 = new Offset<IKeyRotatorConfig>[_o.KeyRotatorConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IKeyRotatorConfig.Pack(builder, _o.KeyRotatorConfig[j]);
			}
			keyRotatorConfigOffset = CreateKeyRotatorConfigVector(builder, array2);
		}
		VectorOffset axisAngleMethodConfigOffset = default;
		if (_o.AxisAngleMethodConfig != null)
		{
			Offset<IAxisAngleMethodConfig>[] array3 = new Offset<IAxisAngleMethodConfig>[_o.AxisAngleMethodConfig.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IAxisAngleMethodConfig.Pack(builder, _o.AxisAngleMethodConfig[k]);
			}
			axisAngleMethodConfigOffset = CreateAxisAngleMethodConfigVector(builder, array3);
		}
		return CreateIStateRotationConfig(builder, stateOffset, _o.IsLoop, startRotationConfigOffset, rotatePointOffset, rotationConfigOffset, keyRotatorConfigOffset, axisAngleMethodConfigOffset, _o.KeepLastRotation, _o.NullMask);
	}
}
