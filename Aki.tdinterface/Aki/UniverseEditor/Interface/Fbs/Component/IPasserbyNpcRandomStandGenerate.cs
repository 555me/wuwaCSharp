using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcRandomStandGenerate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcGenerateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcGenerateType.RandomStand;
			}
			return (EPasserbyNpcGenerateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcSelfSpawnCenterPos? SpawnCenterPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcSelfSpawnCenterPos).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GroupsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcRandomStandGenerate GetRootAsIPasserbyNpcRandomStandGenerate(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcRandomStandGenerate(_bb, default);
	}

	public static IPasserbyNpcRandomStandGenerate GetRootAsIPasserbyNpcRandomStandGenerate(ByteBuffer _bb, IPasserbyNpcRandomStandGenerate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcRandomStandGenerate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPasserbyNpcRandomGroup? Groups(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IPasserbyNpcRandomGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPasserbyNpcRandomStandGenerate> CreateIPasserbyNpcRandomStandGenerate(FlatBufferBuilder builder, EPasserbyNpcGenerateType Type = EPasserbyNpcGenerateType.RandomStand, Offset<IPasserbyNpcSelfSpawnCenterPos> SpawnCenterPosOffset = default(Offset<IPasserbyNpcSelfSpawnCenterPos>), VectorOffset GroupsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGroups(builder, GroupsOffset);
		AddSpawnCenterPos(builder, SpawnCenterPosOffset);
		AddType(builder, Type);
		return EndIPasserbyNpcRandomStandGenerate(builder);
	}

	public static void StartIPasserbyNpcRandomStandGenerate(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPasserbyNpcGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpawnCenterPos(FlatBufferBuilder builder, Offset<IPasserbyNpcSelfSpawnCenterPos> spawnCenterPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spawnCenterPosOffset.Value, 0);
	}

	public static void AddGroups(FlatBufferBuilder builder, VectorOffset groupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, groupsOffset.Value, 0);
	}

	public static VectorOffset CreateGroupsVector(FlatBufferBuilder builder, Offset<IPasserbyNpcRandomGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupsVectorBlock(FlatBufferBuilder builder, Offset<IPasserbyNpcRandomGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPasserbyNpcRandomGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPasserbyNpcRandomGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPasserbyNpcRandomGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPasserbyNpcRandomGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPasserbyNpcRandomStandGenerate> EndIPasserbyNpcRandomStandGenerate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcRandomStandGenerate>(builder.EndTable());
	}

	public IPasserbyNpcRandomStandGenerateT UnPack()
	{
		IPasserbyNpcRandomStandGenerateT passerbyNpcRandomStandGenerateT = new IPasserbyNpcRandomStandGenerateT();
		UnPackTo(passerbyNpcRandomStandGenerateT);
		return passerbyNpcRandomStandGenerateT;
	}

	public void UnPackTo(IPasserbyNpcRandomStandGenerateT _o)
	{
		_o.Type = Type;
		_o.SpawnCenterPos = (SpawnCenterPos.HasValue ? SpawnCenterPos.Value.UnPack() : null);
		_o.Groups = new List<IPasserbyNpcRandomGroupT>();
		for (int i = 0; i < GroupsLength; i++)
		{
			_o.Groups.Add(Groups(i).HasValue ? Groups(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPasserbyNpcRandomStandGenerate> Pack(FlatBufferBuilder builder, IPasserbyNpcRandomStandGenerateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcSelfSpawnCenterPos> spawnCenterPosOffset = ((_o.SpawnCenterPos == null) ? default(Offset<IPasserbyNpcSelfSpawnCenterPos>) : IPasserbyNpcSelfSpawnCenterPos.Pack(builder, _o.SpawnCenterPos));
		VectorOffset groupsOffset = default;
		if (_o.Groups != null)
		{
			Offset<IPasserbyNpcRandomGroup>[] array = new Offset<IPasserbyNpcRandomGroup>[_o.Groups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPasserbyNpcRandomGroup.Pack(builder, _o.Groups[i]);
			}
			groupsOffset = CreateGroupsVector(builder, array);
		}
		return CreateIPasserbyNpcRandomStandGenerate(builder, _o.Type, spawnCenterPosOffset, groupsOffset);
	}
}
