using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConnectorPathAdvanceInitiator : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActiveState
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

	public int PathsLength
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

	public int TargetEntity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float AdvanceSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public EConnectorPathAdvanceVisualType VisualType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EConnectorPathAdvanceVisualType.VasePlant;
			}
			return (EConnectorPathAdvanceVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConnectorPathAdvanceVasePlantVisual? VisualConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IConnectorPathAdvanceVasePlantVisual).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int KeepConditionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IConnectorPathAdvanceInitiator GetRootAsIConnectorPathAdvanceInitiator(ByteBuffer _bb)
	{
		return GetRootAsIConnectorPathAdvanceInitiator(_bb, default);
	}

	public static IConnectorPathAdvanceInitiator GetRootAsIConnectorPathAdvanceInitiator(ByteBuffer _bb, IConnectorPathAdvanceInitiator obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectorPathAdvanceInitiator __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActiveStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetActiveStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public int Paths(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPathsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPathsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IDynamicEntityMatch? KeepConditions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicEntityMatch).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConnectorPathAdvanceInitiator> CreateIConnectorPathAdvanceInitiator(FlatBufferBuilder builder, StringOffset ActiveStateOffset = default(StringOffset), VectorOffset PathsOffset = default(VectorOffset), int TargetEntity = 0, float AdvanceSpeed = 0f, EConnectorPathAdvanceVisualType VisualType = EConnectorPathAdvanceVisualType.VasePlant, Offset<IConnectorPathAdvanceVasePlantVisual> VisualConfigOffset = default(Offset<IConnectorPathAdvanceVasePlantVisual>), VectorOffset KeepConditionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddKeepConditions(builder, KeepConditionsOffset);
		AddVisualConfig(builder, VisualConfigOffset);
		AddAdvanceSpeed(builder, AdvanceSpeed);
		AddTargetEntity(builder, TargetEntity);
		AddPaths(builder, PathsOffset);
		AddActiveState(builder, ActiveStateOffset);
		AddNullMask(builder, NullMask);
		AddVisualType(builder, VisualType);
		return EndIConnectorPathAdvanceInitiator(builder);
	}

	public static void StartIConnectorPathAdvanceInitiator(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddActiveState(FlatBufferBuilder builder, StringOffset activeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, activeStateOffset.Value, 0);
	}

	public static void AddPaths(FlatBufferBuilder builder, VectorOffset pathsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pathsOffset.Value, 0);
	}

	public static VectorOffset CreatePathsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePathsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePathsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePathsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPathsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetEntity(FlatBufferBuilder builder, int targetEntity)
	{
		builder.AddInt(2, targetEntity, 0);
	}

	public static void AddAdvanceSpeed(FlatBufferBuilder builder, float advanceSpeed)
	{
		builder.AddFloat(3, advanceSpeed, 0.0);
	}

	public static void AddVisualType(FlatBufferBuilder builder, EConnectorPathAdvanceVisualType visualType)
	{
		builder.AddByte(4, (byte)visualType, (byte)0);
	}

	public static void AddVisualConfig(FlatBufferBuilder builder, Offset<IConnectorPathAdvanceVasePlantVisual> visualConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, visualConfigOffset.Value, 0);
	}

	public static void AddKeepConditions(FlatBufferBuilder builder, VectorOffset keepConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, keepConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateKeepConditionsVector(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicEntityMatch>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicEntityMatch>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicEntityMatch>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicEntityMatch>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKeepConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IConnectorPathAdvanceInitiator> EndIConnectorPathAdvanceInitiator(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectorPathAdvanceInitiator>(builder.EndTable());
	}

	public IConnectorPathAdvanceInitiatorT UnPack()
	{
		IConnectorPathAdvanceInitiatorT connectorPathAdvanceInitiatorT = new IConnectorPathAdvanceInitiatorT();
		UnPackTo(connectorPathAdvanceInitiatorT);
		return connectorPathAdvanceInitiatorT;
	}

	public void UnPackTo(IConnectorPathAdvanceInitiatorT _o)
	{
		_o.ActiveState = ActiveState;
		_o.Paths = new List<int>();
		for (int i = 0; i < PathsLength; i++)
		{
			_o.Paths.Add(Paths(i));
		}
		_o.TargetEntity = TargetEntity;
		_o.AdvanceSpeed = AdvanceSpeed;
		_o.VisualType = VisualType;
		_o.VisualConfig = (VisualConfig.HasValue ? VisualConfig.Value.UnPack() : null);
		_o.KeepConditions = new List<IDynamicEntityMatchT>();
		for (int j = 0; j < KeepConditionsLength; j++)
		{
			_o.KeepConditions.Add(KeepConditions(j).HasValue ? KeepConditions(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConnectorPathAdvanceInitiator> Pack(FlatBufferBuilder builder, IConnectorPathAdvanceInitiatorT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset activeStateOffset = ((_o.ActiveState == null) ? default(StringOffset) : builder.CreateString(_o.ActiveState));
		VectorOffset pathsOffset = default;
		if (_o.Paths != null)
		{
			int[] data = _o.Paths.ToArray();
			pathsOffset = CreatePathsVector(builder, data);
		}
		Offset<IConnectorPathAdvanceVasePlantVisual> visualConfigOffset = ((_o.VisualConfig == null) ? default(Offset<IConnectorPathAdvanceVasePlantVisual>) : IConnectorPathAdvanceVasePlantVisual.Pack(builder, _o.VisualConfig));
		VectorOffset keepConditionsOffset = default;
		if (_o.KeepConditions != null)
		{
			Offset<IDynamicEntityMatch>[] array = new Offset<IDynamicEntityMatch>[_o.KeepConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicEntityMatch.Pack(builder, _o.KeepConditions[i]);
			}
			keepConditionsOffset = CreateKeepConditionsVector(builder, array);
		}
		return CreateIConnectorPathAdvanceInitiator(builder, activeStateOffset, pathsOffset, _o.TargetEntity, _o.AdvanceSpeed, _o.VisualType, visualConfigOffset, keepConditionsOffset, _o.NullMask);
	}
}
