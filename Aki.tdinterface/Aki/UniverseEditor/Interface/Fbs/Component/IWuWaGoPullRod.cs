using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoPullRod : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return (EWuWaGoEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InteractConfigLength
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

	public static IWuWaGoPullRod GetRootAsIWuWaGoPullRod(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoPullRod(_bb, default);
	}

	public static IWuWaGoPullRod GetRootAsIWuWaGoPullRod(ByteBuffer _bb, IWuWaGoPullRod obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoPullRod __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWuWaGoInteractStateAction? InteractConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoInteractStateAction).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IWuWaGoPullRod> CreateIWuWaGoPullRod(FlatBufferBuilder builder, EWuWaGoEntityType Type = EWuWaGoEntityType.LevelCenter, VectorOffset InteractConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInteractConfig(builder, InteractConfigOffset);
		AddType(builder, Type);
		return EndIWuWaGoPullRod(builder);
	}

	public static void StartIWuWaGoPullRod(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EWuWaGoEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInteractConfig(FlatBufferBuilder builder, VectorOffset interactConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, interactConfigOffset.Value, 0);
	}

	public static VectorOffset CreateInteractConfigVector(FlatBufferBuilder builder, Offset<IWuWaGoInteractStateAction>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractConfigVectorBlock(FlatBufferBuilder builder, Offset<IWuWaGoInteractStateAction>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IWuWaGoInteractStateAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IWuWaGoInteractStateAction>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IWuWaGoInteractStateAction>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInteractConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IWuWaGoInteractStateAction>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInteractConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IWuWaGoPullRod> EndIWuWaGoPullRod(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoPullRod>(builder.EndTable());
	}

	public IWuWaGoPullRodT UnPack()
	{
		IWuWaGoPullRodT wuWaGoPullRodT = new IWuWaGoPullRodT();
		UnPackTo(wuWaGoPullRodT);
		return wuWaGoPullRodT;
	}

	public void UnPackTo(IWuWaGoPullRodT _o)
	{
		_o.Type = Type;
		_o.InteractConfig = new List<IWuWaGoInteractStateActionT>();
		for (int i = 0; i < InteractConfigLength; i++)
		{
			_o.InteractConfig.Add(InteractConfig(i).HasValue ? InteractConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<IWuWaGoPullRod> Pack(FlatBufferBuilder builder, IWuWaGoPullRodT _o)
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
		VectorOffset interactConfigOffset = default;
		if (_o.InteractConfig != null)
		{
			Offset<IWuWaGoInteractStateAction>[] array = new Offset<IWuWaGoInteractStateAction>[_o.InteractConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IWuWaGoInteractStateAction.Pack(builder, _o.InteractConfig[i]);
			}
			interactConfigOffset = CreateInteractConfigVector(builder, array);
		}
		return CreateIWuWaGoPullRod(builder, _o.Type, interactConfigOffset);
	}
}
