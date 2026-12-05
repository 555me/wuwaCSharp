using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityPackageData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PackagedLevelId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PackageEntityId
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

	public int PackageTreeLength
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IEntityPackageData GetRootAsIEntityPackageData(ByteBuffer _bb)
	{
		return GetRootAsIEntityPackageData(_bb, default);
	}

	public static IEntityPackageData GetRootAsIEntityPackageData(ByteBuffer _bb, IEntityPackageData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityPackageData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityPackageNode? PackageTree(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityPackageNode).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityPackageData> CreateIEntityPackageData(FlatBufferBuilder builder, int PackagedLevelId = 0, int PackageEntityId = 0, VectorOffset PackageTreeOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPackageTree(builder, PackageTreeOffset);
		AddPackageEntityId(builder, PackageEntityId);
		AddPackagedLevelId(builder, PackagedLevelId);
		AddNullMask(builder, NullMask);
		return EndIEntityPackageData(builder);
	}

	public static void StartIEntityPackageData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPackagedLevelId(FlatBufferBuilder builder, int packagedLevelId)
	{
		builder.AddInt(0, packagedLevelId, 0);
	}

	public static void AddPackageEntityId(FlatBufferBuilder builder, int packageEntityId)
	{
		builder.AddInt(1, packageEntityId, 0);
	}

	public static void AddPackageTree(FlatBufferBuilder builder, VectorOffset packageTreeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, packageTreeOffset.Value, 0);
	}

	public static VectorOffset CreatePackageTreeVector(FlatBufferBuilder builder, Offset<IEntityPackageNode>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePackageTreeVectorBlock(FlatBufferBuilder builder, Offset<IEntityPackageNode>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityPackageNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePackageTreeVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityPackageNode>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityPackageNode>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePackageTreeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityPackageNode>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPackageTreeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityPackageData> EndIEntityPackageData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityPackageData>(builder.EndTable());
	}

	public IEntityPackageDataT UnPack()
	{
		IEntityPackageDataT entityPackageDataT = new IEntityPackageDataT();
		UnPackTo(entityPackageDataT);
		return entityPackageDataT;
	}

	public void UnPackTo(IEntityPackageDataT _o)
	{
		_o.PackagedLevelId = PackagedLevelId;
		_o.PackageEntityId = PackageEntityId;
		_o.PackageTree = new List<IEntityPackageNodeT>();
		for (int i = 0; i < PackageTreeLength; i++)
		{
			_o.PackageTree.Add(PackageTree(i).HasValue ? PackageTree(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityPackageData> Pack(FlatBufferBuilder builder, IEntityPackageDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset packageTreeOffset = default;
		if (_o.PackageTree != null)
		{
			Offset<IEntityPackageNode>[] array = new Offset<IEntityPackageNode>[_o.PackageTree.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityPackageNode.Pack(builder, _o.PackageTree[i]);
			}
			packageTreeOffset = CreatePackageTreeVector(builder, array);
		}
		return CreateIEntityPackageData(builder, _o.PackagedLevelId, _o.PackageEntityId, packageTreeOffset, _o.NullMask);
	}
}
