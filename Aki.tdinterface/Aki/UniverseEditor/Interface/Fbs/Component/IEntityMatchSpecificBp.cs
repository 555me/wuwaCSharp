using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityMatchSpecificBp : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityMatchType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityMatchType.Player;
			}
			return (EEntityMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpecificBpListLength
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

	public static IEntityMatchSpecificBp GetRootAsIEntityMatchSpecificBp(ByteBuffer _bb)
	{
		return GetRootAsIEntityMatchSpecificBp(_bb, default);
	}

	public static IEntityMatchSpecificBp GetRootAsIEntityMatchSpecificBp(ByteBuffer _bb, IEntityMatchSpecificBp obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityMatchSpecificBp __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string SpecificBpList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IEntityMatchSpecificBp> CreateIEntityMatchSpecificBp(FlatBufferBuilder builder, EEntityMatchType Type = EEntityMatchType.Player, VectorOffset SpecificBpListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpecificBpList(builder, SpecificBpListOffset);
		AddType(builder, Type);
		return EndIEntityMatchSpecificBp(builder);
	}

	public static void StartIEntityMatchSpecificBp(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityMatchType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpecificBpList(FlatBufferBuilder builder, VectorOffset specificBpListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, specificBpListOffset.Value, 0);
	}

	public static VectorOffset CreateSpecificBpListVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificBpListVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificBpListVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecificBpListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecificBpListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityMatchSpecificBp> EndIEntityMatchSpecificBp(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityMatchSpecificBp>(builder.EndTable());
	}

	public IEntityMatchSpecificBpT UnPack()
	{
		IEntityMatchSpecificBpT entityMatchSpecificBpT = new IEntityMatchSpecificBpT();
		UnPackTo(entityMatchSpecificBpT);
		return entityMatchSpecificBpT;
	}

	public void UnPackTo(IEntityMatchSpecificBpT _o)
	{
		_o.Type = Type;
		_o.SpecificBpList = new List<string>();
		for (int i = 0; i < SpecificBpListLength; i++)
		{
			_o.SpecificBpList.Add(SpecificBpList(i));
		}
	}

	public static Offset<IEntityMatchSpecificBp> Pack(FlatBufferBuilder builder, IEntityMatchSpecificBpT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset specificBpListOffset = default;
		if (_o.SpecificBpList != null)
		{
			StringOffset[] array = new StringOffset[_o.SpecificBpList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.SpecificBpList[i]);
			}
			specificBpListOffset = CreateSpecificBpListVector(builder, array);
		}
		return CreateIEntityMatchSpecificBp(builder, _o.Type, specificBpListOffset);
	}
}
