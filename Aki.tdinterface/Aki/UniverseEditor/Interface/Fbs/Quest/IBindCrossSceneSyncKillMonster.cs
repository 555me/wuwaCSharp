using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IBindCrossSceneSyncKillMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityBundleIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBindCrossSceneSyncKillMonster GetRootAsIBindCrossSceneSyncKillMonster(ByteBuffer _bb)
	{
		return GetRootAsIBindCrossSceneSyncKillMonster(_bb, default);
	}

	public static IBindCrossSceneSyncKillMonster GetRootAsIBindCrossSceneSyncKillMonster(ByteBuffer _bb, IBindCrossSceneSyncKillMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBindCrossSceneSyncKillMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int EntityBundleIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityBundleIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetEntityBundleIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IBindCrossSceneSyncKillMonster> CreateIBindCrossSceneSyncKillMonster(FlatBufferBuilder builder, VectorOffset EntityBundleIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddEntityBundleIds(builder, EntityBundleIdsOffset);
		return EndIBindCrossSceneSyncKillMonster(builder);
	}

	public static void StartIBindCrossSceneSyncKillMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddEntityBundleIds(FlatBufferBuilder builder, VectorOffset entityBundleIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityBundleIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityBundleIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBundleIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBundleIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityBundleIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityBundleIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IBindCrossSceneSyncKillMonster> EndIBindCrossSceneSyncKillMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBindCrossSceneSyncKillMonster>(builder.EndTable());
	}

	public IBindCrossSceneSyncKillMonsterT UnPack()
	{
		IBindCrossSceneSyncKillMonsterT bindCrossSceneSyncKillMonsterT = new IBindCrossSceneSyncKillMonsterT();
		UnPackTo(bindCrossSceneSyncKillMonsterT);
		return bindCrossSceneSyncKillMonsterT;
	}

	public void UnPackTo(IBindCrossSceneSyncKillMonsterT _o)
	{
		_o.EntityBundleIds = new List<int>();
		for (int i = 0; i < EntityBundleIdsLength; i++)
		{
			_o.EntityBundleIds.Add(EntityBundleIds(i));
		}
	}

	public static Offset<IBindCrossSceneSyncKillMonster> Pack(FlatBufferBuilder builder, IBindCrossSceneSyncKillMonsterT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entityBundleIdsOffset = default;
		if (_o.EntityBundleIds != null)
		{
			int[] data = _o.EntityBundleIds.ToArray();
			entityBundleIdsOffset = CreateEntityBundleIdsVector(builder, data);
		}
		return CreateIBindCrossSceneSyncKillMonster(builder, entityBundleIdsOffset);
	}
}
