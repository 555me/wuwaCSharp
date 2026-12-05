using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRefactorActorRef2Entities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorsLength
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

	public int EntityIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRefactorActorRef2Entities GetRootAsIRefactorActorRef2Entities(ByteBuffer _bb)
	{
		return GetRootAsIRefactorActorRef2Entities(_bb, default);
	}

	public static IRefactorActorRef2Entities GetRootAsIRefactorActorRef2Entities(ByteBuffer _bb, IRefactorActorRef2Entities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefactorActorRef2Entities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IActorRef? Actors(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IRefactorActorRef2Entities> CreateIRefactorActorRef2Entities(FlatBufferBuilder builder, VectorOffset ActorsOffset = default(VectorOffset), VectorOffset EntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntityIds(builder, EntityIdsOffset);
		AddActors(builder, ActorsOffset);
		return EndIRefactorActorRef2Entities(builder);
	}

	public static void StartIRefactorActorRef2Entities(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddActors(FlatBufferBuilder builder, VectorOffset actorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actorsOffset.Value, 0);
	}

	public static VectorOffset CreateActorsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IRefactorActorRef2Entities> EndIRefactorActorRef2Entities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefactorActorRef2Entities>(builder.EndTable());
	}

	public IRefactorActorRef2EntitiesT UnPack()
	{
		IRefactorActorRef2EntitiesT refactorActorRef2EntitiesT = new IRefactorActorRef2EntitiesT();
		UnPackTo(refactorActorRef2EntitiesT);
		return refactorActorRef2EntitiesT;
	}

	public void UnPackTo(IRefactorActorRef2EntitiesT _o)
	{
		_o.Actors = new List<IActorRefT>();
		for (int i = 0; i < ActorsLength; i++)
		{
			_o.Actors.Add(Actors(i).HasValue ? Actors(i).Value.UnPack() : null);
		}
		_o.EntityIds = new List<int>();
		for (int j = 0; j < EntityIdsLength; j++)
		{
			_o.EntityIds.Add(EntityIds(j));
		}
	}

	public static Offset<IRefactorActorRef2Entities> Pack(FlatBufferBuilder builder, IRefactorActorRef2EntitiesT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actorsOffset = default;
		if (_o.Actors != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.Actors.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.Actors[i]);
			}
			actorsOffset = CreateActorsVector(builder, array);
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data);
		}
		return CreateIRefactorActorRef2Entities(builder, actorsOffset, entityIdsOffset);
	}
}
