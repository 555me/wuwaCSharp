using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcGroupSequenceStaticEntityBinding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcGroupSequenceBindingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcGroupSequenceBindingType.StaticEntity;
			}
			return (ENpcGroupSequenceBindingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ActorsLength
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

	public static INpcGroupSequenceStaticEntityBinding GetRootAsINpcGroupSequenceStaticEntityBinding(ByteBuffer _bb)
	{
		return GetRootAsINpcGroupSequenceStaticEntityBinding(_bb, default);
	}

	public static INpcGroupSequenceStaticEntityBinding GetRootAsINpcGroupSequenceStaticEntityBinding(ByteBuffer _bb, INpcGroupSequenceStaticEntityBinding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcGroupSequenceStaticEntityBinding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Actors(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetActorsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetActorsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<INpcGroupSequenceStaticEntityBinding> CreateINpcGroupSequenceStaticEntityBinding(FlatBufferBuilder builder, ENpcGroupSequenceBindingType Type = ENpcGroupSequenceBindingType.StaticEntity, VectorOffset ActorsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddActors(builder, ActorsOffset);
		AddType(builder, Type);
		return EndINpcGroupSequenceStaticEntityBinding(builder);
	}

	public static void StartINpcGroupSequenceStaticEntityBinding(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ENpcGroupSequenceBindingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActors(FlatBufferBuilder builder, VectorOffset actorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorsOffset.Value, 0);
	}

	public static VectorOffset CreateActorsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<INpcGroupSequenceStaticEntityBinding> EndINpcGroupSequenceStaticEntityBinding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcGroupSequenceStaticEntityBinding>(builder.EndTable());
	}

	public INpcGroupSequenceStaticEntityBindingT UnPack()
	{
		INpcGroupSequenceStaticEntityBindingT npcGroupSequenceStaticEntityBindingT = new INpcGroupSequenceStaticEntityBindingT();
		UnPackTo(npcGroupSequenceStaticEntityBindingT);
		return npcGroupSequenceStaticEntityBindingT;
	}

	public void UnPackTo(INpcGroupSequenceStaticEntityBindingT _o)
	{
		_o.Type = Type;
		_o.Actors = new List<int>();
		for (int i = 0; i < ActorsLength; i++)
		{
			_o.Actors.Add(Actors(i));
		}
	}

	public static Offset<INpcGroupSequenceStaticEntityBinding> Pack(FlatBufferBuilder builder, INpcGroupSequenceStaticEntityBindingT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset actorsOffset = default;
		if (_o.Actors != null)
		{
			int[] data = _o.Actors.ToArray();
			actorsOffset = CreateActorsVector(builder, data);
		}
		return CreateINpcGroupSequenceStaticEntityBinding(builder, _o.Type, actorsOffset);
	}
}
