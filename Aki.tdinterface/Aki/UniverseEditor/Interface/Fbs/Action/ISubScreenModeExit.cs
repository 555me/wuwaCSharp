using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenModeExit : IFlatbufferObject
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

	public int ExitConfigsLength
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

	public static ISubScreenModeExit GetRootAsISubScreenModeExit(ByteBuffer _bb)
	{
		return GetRootAsISubScreenModeExit(_bb, default);
	}

	public static ISubScreenModeExit GetRootAsISubScreenModeExit(ByteBuffer _bb, ISubScreenModeExit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenModeExit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISetSubScreenData? ExitConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISetSubScreenData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISubScreenModeExit> CreateISubScreenModeExit(FlatBufferBuilder builder, ESubScreenOperationType Type = ESubScreenOperationType.Init, VectorOffset ExitConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddExitConfigs(builder, ExitConfigsOffset);
		AddType(builder, Type);
		return EndISubScreenModeExit(builder);
	}

	public static void StartISubScreenModeExit(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESubScreenOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddExitConfigs(FlatBufferBuilder builder, VectorOffset exitConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, exitConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateExitConfigsVector(FlatBufferBuilder builder, Offset<ISetSubScreenData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISetSubScreenData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISetSubScreenData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISetSubScreenData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISetSubScreenData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISetSubScreenData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISubScreenModeExit> EndISubScreenModeExit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISubScreenModeExit>(builder.EndTable());
	}

	public ISubScreenModeExitT UnPack()
	{
		ISubScreenModeExitT subScreenModeExitT = new ISubScreenModeExitT();
		UnPackTo(subScreenModeExitT);
		return subScreenModeExitT;
	}

	public void UnPackTo(ISubScreenModeExitT _o)
	{
		_o.Type = Type;
		_o.ExitConfigs = new List<ISetSubScreenDataT>();
		for (int i = 0; i < ExitConfigsLength; i++)
		{
			_o.ExitConfigs.Add(ExitConfigs(i).HasValue ? ExitConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISubScreenModeExit> Pack(FlatBufferBuilder builder, ISubScreenModeExitT _o)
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
		VectorOffset exitConfigsOffset = default;
		if (_o.ExitConfigs != null)
		{
			Offset<ISetSubScreenData>[] array = new Offset<ISetSubScreenData>[_o.ExitConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISetSubScreenData.Pack(builder, _o.ExitConfigs[i]);
			}
			exitConfigsOffset = CreateExitConfigsVector(builder, array);
		}
		return CreateISubScreenModeExit(builder, _o.Type, exitConfigsOffset);
	}
}
