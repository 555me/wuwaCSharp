using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenModeAdjust : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubScreenOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubScreenOperationType.Init;
			}
			return (ESubScreenOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AdjustConfigsLength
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

	public static ISubScreenModeAdjust GetRootAsISubScreenModeAdjust(ByteBuffer _bb)
	{
		return GetRootAsISubScreenModeAdjust(_bb, default);
	}

	public static ISubScreenModeAdjust GetRootAsISubScreenModeAdjust(ByteBuffer _bb, ISubScreenModeAdjust obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenModeAdjust __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISetSubScreenData? AdjustConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISetSubScreenData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISubScreenModeAdjust> CreateISubScreenModeAdjust(FlatBufferBuilder builder, ESubScreenOperationType Type = ESubScreenOperationType.Init, VectorOffset AdjustConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAdjustConfigs(builder, AdjustConfigsOffset);
		AddType(builder, Type);
		return EndISubScreenModeAdjust(builder);
	}

	public static void StartISubScreenModeAdjust(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESubScreenOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAdjustConfigs(FlatBufferBuilder builder, VectorOffset adjustConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, adjustConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateAdjustConfigsVector(FlatBufferBuilder builder, Offset<ISetSubScreenData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAdjustConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISetSubScreenData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISetSubScreenData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAdjustConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISetSubScreenData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISetSubScreenData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAdjustConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISetSubScreenData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAdjustConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISubScreenModeAdjust> EndISubScreenModeAdjust(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenModeAdjust>(builder.EndTable());
	}

	public ISubScreenModeAdjustT UnPack()
	{
		ISubScreenModeAdjustT subScreenModeAdjustT = new ISubScreenModeAdjustT();
		UnPackTo(subScreenModeAdjustT);
		return subScreenModeAdjustT;
	}

	public void UnPackTo(ISubScreenModeAdjustT _o)
	{
		_o.Type = Type;
		_o.AdjustConfigs = new List<ISetSubScreenDataT>();
		for (int i = 0; i < AdjustConfigsLength; i++)
		{
			_o.AdjustConfigs.Add(AdjustConfigs(i).HasValue ? AdjustConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISubScreenModeAdjust> Pack(FlatBufferBuilder builder, ISubScreenModeAdjustT _o)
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
		VectorOffset adjustConfigsOffset = default;
		if (_o.AdjustConfigs != null)
		{
			Offset<ISetSubScreenData>[] array = new Offset<ISetSubScreenData>[_o.AdjustConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISetSubScreenData.Pack(builder, _o.AdjustConfigs[i]);
			}
			adjustConfigsOffset = CreateAdjustConfigsVector(builder, array);
		}
		return CreateISubScreenModeAdjust(builder, _o.Type, adjustConfigsOffset);
	}
}
