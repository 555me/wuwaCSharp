using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIgnoresCollisionCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int IgnoreEntitysLength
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

	public int IgnoreActorsLength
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

	public static IIgnoresCollisionCfg GetRootAsIIgnoresCollisionCfg(ByteBuffer _bb)
	{
		return GetRootAsIIgnoresCollisionCfg(_bb, default);
	}

	public static IIgnoresCollisionCfg GetRootAsIIgnoresCollisionCfg(ByteBuffer _bb, IIgnoresCollisionCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIgnoresCollisionCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int IgnoreEntitys(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIgnoreEntitysBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetIgnoreEntitysArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public IActorRef? IgnoreActors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActorRef).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IIgnoresCollisionCfg> CreateIIgnoresCollisionCfg(FlatBufferBuilder builder, VectorOffset IgnoreEntitysOffset = default(VectorOffset), VectorOffset IgnoreActorsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIgnoreActors(builder, IgnoreActorsOffset);
		AddIgnoreEntitys(builder, IgnoreEntitysOffset);
		return EndIIgnoresCollisionCfg(builder);
	}

	public static void StartIIgnoresCollisionCfg(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddIgnoreEntitys(FlatBufferBuilder builder, VectorOffset ignoreEntitysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, ignoreEntitysOffset.Value, 0);
	}

	public static VectorOffset CreateIgnoreEntitysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreEntitysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIgnoreEntitysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddIgnoreActors(FlatBufferBuilder builder, VectorOffset ignoreActorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, ignoreActorsOffset.Value, 0);
	}

	public static VectorOffset CreateIgnoreActorsVector(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreActorsVectorBlock(FlatBufferBuilder builder, Offset<IActorRef>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActorRef>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActorRef>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIgnoreActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActorRef>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIgnoreActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IIgnoresCollisionCfg> EndIIgnoresCollisionCfg(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IIgnoresCollisionCfg>(builder.EndTable());
	}

	public IIgnoresCollisionCfgT UnPack()
	{
		IIgnoresCollisionCfgT ignoresCollisionCfgT = new IIgnoresCollisionCfgT();
		UnPackTo(ignoresCollisionCfgT);
		return ignoresCollisionCfgT;
	}

	public void UnPackTo(IIgnoresCollisionCfgT _o)
	{
		_o.IgnoreEntitys = new List<int>();
		for (int i = 0; i < IgnoreEntitysLength; i++)
		{
			_o.IgnoreEntitys.Add(IgnoreEntitys(i));
		}
		_o.IgnoreActors = new List<IActorRefT>();
		for (int j = 0; j < IgnoreActorsLength; j++)
		{
			_o.IgnoreActors.Add(IgnoreActors(j).HasValue ? IgnoreActors(j).Value.UnPack() : null);
		}
	}

	public static Offset<IIgnoresCollisionCfg> Pack(FlatBufferBuilder builder, IIgnoresCollisionCfgT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset ignoreEntitysOffset = default;
		if (_o.IgnoreEntitys != null)
		{
			int[] data = _o.IgnoreEntitys.ToArray();
			ignoreEntitysOffset = CreateIgnoreEntitysVector(builder, data);
		}
		VectorOffset ignoreActorsOffset = default;
		if (_o.IgnoreActors != null)
		{
			Offset<IActorRef>[] array = new Offset<IActorRef>[_o.IgnoreActors.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActorRef.Pack(builder, _o.IgnoreActors[i]);
			}
			ignoreActorsOffset = CreateIgnoreActorsVector(builder, array);
		}
		return CreateIIgnoresCollisionCfg(builder, ignoreEntitysOffset, ignoreActorsOffset);
	}
}
