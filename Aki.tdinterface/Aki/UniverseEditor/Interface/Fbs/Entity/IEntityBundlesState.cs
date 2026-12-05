using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityBundlesState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntitiesLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BundleId
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IEntityBundlesState GetRootAsIEntityBundlesState(ByteBuffer _bb)
	{
		return GetRootAsIEntityBundlesState(_bb, default);
	}

	public static IEntityBundlesState GetRootAsIEntityBundlesState(ByteBuffer _bb, IEntityBundlesState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityBundlesState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityState? Entities(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityBundlesState> CreateIEntityBundlesState(FlatBufferBuilder builder, VectorOffset EntitiesOffset = default(VectorOffset), int BundleId = 0, byte NullMask = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBundleId(builder, BundleId);
		AddEntities(builder, EntitiesOffset);
		AddNullMask(builder, NullMask);
		return EndIEntityBundlesState(builder);
	}

	public static void StartIEntityBundlesState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entitiesOffset.Value, 0);
	}

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, Offset<IEntityState>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, Offset<IEntityState>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityState>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityState>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityState>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBundleId(FlatBufferBuilder builder, int bundleId)
	{
		builder.AddInt(1, bundleId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IEntityBundlesState> EndIEntityBundlesState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityBundlesState>(builder.EndTable());
	}

	public IEntityBundlesStateT UnPack()
	{
		IEntityBundlesStateT entityBundlesStateT = new IEntityBundlesStateT();
		UnPackTo(entityBundlesStateT);
		return entityBundlesStateT;
	}

	public void UnPackTo(IEntityBundlesStateT _o)
	{
		_o.Entities = new List<IEntityStateT>();
		for (int i = 0; i < EntitiesLength; i++)
		{
			_o.Entities.Add(Entities(i).HasValue ? Entities(i).Value.UnPack() : null);
		}
		_o.BundleId = BundleId;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityBundlesState> Pack(FlatBufferBuilder builder, IEntityBundlesStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entitiesOffset = default;
		if (_o.Entities != null)
		{
			Offset<IEntityState>[] array = new Offset<IEntityState>[_o.Entities.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityState.Pack(builder, _o.Entities[i]);
			}
			entitiesOffset = CreateEntitiesVector(builder, array);
		}
		return CreateIEntityBundlesState(builder, entitiesOffset, _o.BundleId, _o.NullMask);
	}
}
