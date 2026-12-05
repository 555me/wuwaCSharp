using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractEntityPartPrefabBind : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEntityPartBindType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEntityPartBindType.Prefab;
			}
			return (EInteractEntityPartBindType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OptionPointsLength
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

	public static IInteractEntityPartPrefabBind GetRootAsIInteractEntityPartPrefabBind(ByteBuffer _bb)
	{
		return GetRootAsIInteractEntityPartPrefabBind(_bb, default);
	}

	public static IInteractEntityPartPrefabBind GetRootAsIInteractEntityPartPrefabBind(ByteBuffer _bb, IInteractEntityPartPrefabBind obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractEntityPartPrefabBind __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInteractEntityPartPrefabOptionPoint? OptionPoints(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInteractEntityPartPrefabOptionPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IInteractEntityPartPrefabBind> CreateIInteractEntityPartPrefabBind(FlatBufferBuilder builder, EInteractEntityPartBindType Type = EInteractEntityPartBindType.Prefab, VectorOffset OptionPointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOptionPoints(builder, OptionPointsOffset);
		AddType(builder, Type);
		return EndIInteractEntityPartPrefabBind(builder);
	}

	public static void StartIInteractEntityPartPrefabBind(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractEntityPartBindType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOptionPoints(FlatBufferBuilder builder, VectorOffset optionPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, optionPointsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionPointsVector(FlatBufferBuilder builder, Offset<IInteractEntityPartPrefabOptionPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPointsVectorBlock(FlatBufferBuilder builder, Offset<IInteractEntityPartPrefabOptionPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IInteractEntityPartPrefabOptionPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IInteractEntityPartPrefabOptionPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IInteractEntityPartPrefabOptionPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IInteractEntityPartPrefabOptionPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IInteractEntityPartPrefabBind> EndIInteractEntityPartPrefabBind(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractEntityPartPrefabBind>(builder.EndTable());
	}

	public IInteractEntityPartPrefabBindT UnPack()
	{
		IInteractEntityPartPrefabBindT interactEntityPartPrefabBindT = new IInteractEntityPartPrefabBindT();
		UnPackTo(interactEntityPartPrefabBindT);
		return interactEntityPartPrefabBindT;
	}

	public void UnPackTo(IInteractEntityPartPrefabBindT _o)
	{
		_o.Type = Type;
		_o.OptionPoints = new List<IInteractEntityPartPrefabOptionPointT>();
		for (int i = 0; i < OptionPointsLength; i++)
		{
			_o.OptionPoints.Add(OptionPoints(i).HasValue ? OptionPoints(i).Value.UnPack() : null);
		}
	}

	public static Offset<IInteractEntityPartPrefabBind> Pack(FlatBufferBuilder builder, IInteractEntityPartPrefabBindT _o)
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
		VectorOffset optionPointsOffset = default;
		if (_o.OptionPoints != null)
		{
			Offset<IInteractEntityPartPrefabOptionPoint>[] array = new Offset<IInteractEntityPartPrefabOptionPoint>[_o.OptionPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IInteractEntityPartPrefabOptionPoint.Pack(builder, _o.OptionPoints[i]);
			}
			optionPointsOffset = CreateOptionPointsVector(builder, array);
		}
		return CreateIInteractEntityPartPrefabBind(builder, _o.Type, optionPointsOffset);
	}
}
