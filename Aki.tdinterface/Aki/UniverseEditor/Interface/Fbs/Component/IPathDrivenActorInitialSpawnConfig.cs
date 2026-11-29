using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorInitialSpawnConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool EnableInitialSpawn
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

	public int InitialSpawnHandlesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IPathDrivenActorInitialSpawnConfig GetRootAsIPathDrivenActorInitialSpawnConfig(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorInitialSpawnConfig(_bb, default);
	}

	public static IPathDrivenActorInitialSpawnConfig GetRootAsIPathDrivenActorInitialSpawnConfig(ByteBuffer _bb, IPathDrivenActorInitialSpawnConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorInitialSpawnConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPathDrivenActorInitialSpawnHandle? InitialSpawnHandles(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPathDrivenActorInitialSpawnHandle).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPathDrivenActorInitialSpawnConfig> CreateIPathDrivenActorInitialSpawnConfig(FlatBufferBuilder builder, bool EnableInitialSpawn = false, VectorOffset InitialSpawnHandlesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddInitialSpawnHandles(builder, InitialSpawnHandlesOffset);
		AddNullMask(builder, NullMask);
		AddEnableInitialSpawn(builder, EnableInitialSpawn);
		return EndIPathDrivenActorInitialSpawnConfig(builder);
	}

	public static void StartIPathDrivenActorInitialSpawnConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEnableInitialSpawn(FlatBufferBuilder builder, bool enableInitialSpawn)
	{
		builder.AddBool(0, enableInitialSpawn, false);
	}

	public static void AddInitialSpawnHandles(FlatBufferBuilder builder, VectorOffset initialSpawnHandlesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, initialSpawnHandlesOffset.Value, 0);
	}

	public static VectorOffset CreateInitialSpawnHandlesVector(FlatBufferBuilder builder, Offset<IPathDrivenActorInitialSpawnHandle>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialSpawnHandlesVectorBlock(FlatBufferBuilder builder, Offset<IPathDrivenActorInitialSpawnHandle>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPathDrivenActorInitialSpawnHandle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialSpawnHandlesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPathDrivenActorInitialSpawnHandle>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPathDrivenActorInitialSpawnHandle>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInitialSpawnHandlesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPathDrivenActorInitialSpawnHandle>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInitialSpawnHandlesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPathDrivenActorInitialSpawnConfig> EndIPathDrivenActorInitialSpawnConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorInitialSpawnConfig>(builder.EndTable());
	}

	public IPathDrivenActorInitialSpawnConfigT UnPack()
	{
		IPathDrivenActorInitialSpawnConfigT pathDrivenActorInitialSpawnConfigT = new IPathDrivenActorInitialSpawnConfigT();
		UnPackTo(pathDrivenActorInitialSpawnConfigT);
		return pathDrivenActorInitialSpawnConfigT;
	}

	public void UnPackTo(IPathDrivenActorInitialSpawnConfigT _o)
	{
		_o.EnableInitialSpawn = EnableInitialSpawn;
		_o.InitialSpawnHandles = new List<IPathDrivenActorInitialSpawnHandleT>();
		for (int i = 0; i < InitialSpawnHandlesLength; i++)
		{
			_o.InitialSpawnHandles.Add(InitialSpawnHandles(i).HasValue ? InitialSpawnHandles(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPathDrivenActorInitialSpawnConfig> Pack(FlatBufferBuilder builder, IPathDrivenActorInitialSpawnConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset initialSpawnHandlesOffset = default;
		if (_o.InitialSpawnHandles != null)
		{
			Offset<IPathDrivenActorInitialSpawnHandle>[] array = new Offset<IPathDrivenActorInitialSpawnHandle>[_o.InitialSpawnHandles.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPathDrivenActorInitialSpawnHandle.Pack(builder, _o.InitialSpawnHandles[i]);
			}
			initialSpawnHandlesOffset = CreateInitialSpawnHandlesVector(builder, array);
		}
		return CreateIPathDrivenActorInitialSpawnConfig(builder, _o.EnableInitialSpawn, initialSpawnHandlesOffset, _o.NullMask);
	}
}
