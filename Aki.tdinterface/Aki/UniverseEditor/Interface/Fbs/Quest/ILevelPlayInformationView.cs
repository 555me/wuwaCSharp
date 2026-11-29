using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ILevelPlayInformationView : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInformationViewType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInformationViewType.LevelPlay;
			}
			return (EInformationViewType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InformationConfigLength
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

	public static ILevelPlayInformationView GetRootAsILevelPlayInformationView(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayInformationView(_bb, default);
	}

	public static ILevelPlayInformationView GetRootAsILevelPlayInformationView(ByteBuffer _bb, ILevelPlayInformationView obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayInformationView __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILevelPlayInformation? InformationConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILevelPlayInformation).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPlayInformationView> CreateILevelPlayInformationView(FlatBufferBuilder builder, EInformationViewType Type = EInformationViewType.LevelPlay, VectorOffset InformationConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInformationConfig(builder, InformationConfigOffset);
		AddType(builder, Type);
		return EndILevelPlayInformationView(builder);
	}

	public static void StartILevelPlayInformationView(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EInformationViewType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInformationConfig(FlatBufferBuilder builder, VectorOffset informationConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, informationConfigOffset.Value, 0);
	}

	public static VectorOffset CreateInformationConfigVector(FlatBufferBuilder builder, Offset<ILevelPlayInformation>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateInformationConfigVectorBlock(FlatBufferBuilder builder, Offset<ILevelPlayInformation>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILevelPlayInformation>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInformationConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILevelPlayInformation>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILevelPlayInformation>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateInformationConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILevelPlayInformation>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartInformationConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILevelPlayInformationView> EndILevelPlayInformationView(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayInformationView>(builder.EndTable());
	}

	public ILevelPlayInformationViewT UnPack()
	{
		ILevelPlayInformationViewT levelPlayInformationViewT = new ILevelPlayInformationViewT();
		UnPackTo(levelPlayInformationViewT);
		return levelPlayInformationViewT;
	}

	public void UnPackTo(ILevelPlayInformationViewT _o)
	{
		_o.Type = Type;
		_o.InformationConfig = new List<ILevelPlayInformationT>();
		for (int i = 0; i < InformationConfigLength; i++)
		{
			_o.InformationConfig.Add(InformationConfig(i).HasValue ? InformationConfig(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILevelPlayInformationView> Pack(FlatBufferBuilder builder, ILevelPlayInformationViewT _o)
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
		VectorOffset informationConfigOffset = default;
		if (_o.InformationConfig != null)
		{
			Offset<ILevelPlayInformation>[] array = new Offset<ILevelPlayInformation>[_o.InformationConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILevelPlayInformation.Pack(builder, _o.InformationConfig[i]);
			}
			informationConfigOffset = CreateInformationConfigVector(builder, array);
		}
		return CreateILevelPlayInformationView(builder, _o.Type, informationConfigOffset);
	}
}
