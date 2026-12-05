using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INoiseRemovalComponent : IFlatbufferObject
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

	public int NodesLength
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

	public string CompleteState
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

	public TNoiseRemovalBoarder NoiseRemovalBoarderType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TNoiseRemovalBoarder.NONE;
			}
			return (TNoiseRemovalBoarder)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RotationAngle
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static INoiseRemovalComponent GetRootAsINoiseRemovalComponent(ByteBuffer _bb)
	{
		return GetRootAsINoiseRemovalComponent(_bb, default);
	}

	public static INoiseRemovalComponent GetRootAsINoiseRemovalComponent(ByteBuffer _bb, INoiseRemovalComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INoiseRemovalComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public INoiseRemovalNode? Nodes(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(INoiseRemovalNode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetCompleteStateBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCompleteStateArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? NoiseRemovalBoarder<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INoiseRemovalBoxBoarder NoiseRemovalBoarderAsINoiseRemovalBoxBoarder()
	{
		return this.NoiseRemovalBoarder<INoiseRemovalBoxBoarder>().Value;
	}

	public INoiseRemovalSphereBoarder NoiseRemovalBoarderAsINoiseRemovalSphereBoarder()
	{
		return this.NoiseRemovalBoarder<INoiseRemovalSphereBoarder>().Value;
	}

	public static Offset<INoiseRemovalComponent> CreateINoiseRemovalComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset NodesOffset = default(VectorOffset), StringOffset CompleteStateOffset = default(StringOffset), TNoiseRemovalBoarder NoiseRemovalBoarder_type = TNoiseRemovalBoarder.NONE, int NoiseRemovalBoarderOffset = 0, int RotationAngle = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRotationAngle(builder, RotationAngle);
		AddNoiseRemovalBoarder(builder, NoiseRemovalBoarderOffset);
		AddCompleteState(builder, CompleteStateOffset);
		AddNodes(builder, NodesOffset);
		AddNullMask(builder, NullMask);
		AddNoiseRemovalBoarderType(builder, NoiseRemovalBoarder_type);
		AddDisabled(builder, Disabled);
		return EndINoiseRemovalComponent(builder);
	}

	public static void StartINoiseRemovalComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddNodes(FlatBufferBuilder builder, VectorOffset nodesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nodesOffset.Value, 0);
	}

	public static VectorOffset CreateNodesVector(FlatBufferBuilder builder, Offset<INoiseRemovalNode>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, Offset<INoiseRemovalNode>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<INoiseRemovalNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<INoiseRemovalNode>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<INoiseRemovalNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNodesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<INoiseRemovalNode>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNodesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCompleteState(FlatBufferBuilder builder, StringOffset completeStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, completeStateOffset.Value, 0);
	}

	public static void AddNoiseRemovalBoarderType(FlatBufferBuilder builder, TNoiseRemovalBoarder noiseRemovalBoarderType)
	{
		builder.AddByte(3, (byte)noiseRemovalBoarderType, (byte)0);
	}

	public static void AddNoiseRemovalBoarder(FlatBufferBuilder builder, int noiseRemovalBoarderOffset)
	{
		builder.AddOffset(4, noiseRemovalBoarderOffset, 0);
	}

	public static void AddRotationAngle(FlatBufferBuilder builder, int rotationAngle)
	{
		builder.AddInt(5, rotationAngle, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<INoiseRemovalComponent> EndINoiseRemovalComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INoiseRemovalComponent>(builder.EndTable());
	}

	public INoiseRemovalComponentT UnPack()
	{
		INoiseRemovalComponentT noiseRemovalComponentT = new INoiseRemovalComponentT();
		UnPackTo(noiseRemovalComponentT);
		return noiseRemovalComponentT;
	}

	public void UnPackTo(INoiseRemovalComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Nodes = new List<INoiseRemovalNodeT>();
		for (int i = 0; i < NodesLength; i++)
		{
			_o.Nodes.Add(Nodes(i).HasValue ? Nodes(i).Value.UnPack() : null);
		}
		_o.CompleteState = CompleteState;
		_o.NoiseRemovalBoarder = new TNoiseRemovalBoarderUnion();
		_o.NoiseRemovalBoarder.Type = NoiseRemovalBoarderType;
		switch (NoiseRemovalBoarderType)
		{
		case TNoiseRemovalBoarder.INoiseRemovalBoxBoarder:
			_o.NoiseRemovalBoarder.Value = (this.NoiseRemovalBoarder<INoiseRemovalBoxBoarder>().HasValue ? this.NoiseRemovalBoarder<INoiseRemovalBoxBoarder>().Value.UnPack() : null);
			break;
		case TNoiseRemovalBoarder.INoiseRemovalSphereBoarder:
			_o.NoiseRemovalBoarder.Value = (this.NoiseRemovalBoarder<INoiseRemovalSphereBoarder>().HasValue ? this.NoiseRemovalBoarder<INoiseRemovalSphereBoarder>().Value.UnPack() : null);
			break;
		}
		_o.RotationAngle = RotationAngle;
		_o.NullMask = NullMask;
	}

	public static Offset<INoiseRemovalComponent> Pack(FlatBufferBuilder builder, INoiseRemovalComponentT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset nodesOffset = default;
		if (_o.Nodes != null)
		{
			Offset<INoiseRemovalNode>[] array = new Offset<INoiseRemovalNode>[_o.Nodes.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = INoiseRemovalNode.Pack(builder, _o.Nodes[i]);
			}
			nodesOffset = CreateNodesVector(builder, array);
		}
		StringOffset completeStateOffset = ((_o.CompleteState == null) ? default(StringOffset) : builder.CreateString(_o.CompleteState));
		TNoiseRemovalBoarder noiseRemovalBoarder_type = ((_o.NoiseRemovalBoarder != null) ? _o.NoiseRemovalBoarder.Type : TNoiseRemovalBoarder.NONE);
		int noiseRemovalBoarderOffset = ((_o.NoiseRemovalBoarder != null) ? TNoiseRemovalBoarderUnion.Pack(builder, _o.NoiseRemovalBoarder) : 0);
		return CreateINoiseRemovalComponent(builder, _o.Disabled, nodesOffset, completeStateOffset, noiseRemovalBoarder_type, noiseRemovalBoarderOffset, _o.RotationAngle, _o.NullMask);
	}
}
