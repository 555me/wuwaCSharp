using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSendScConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveScOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveScOperationType.Send;
			}
			return (ELiveScOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ScListLength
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

	public static ILiveSendScConfig GetRootAsILiveSendScConfig(ByteBuffer _bb)
	{
		return GetRootAsILiveSendScConfig(_bb, default);
	}

	public static ILiveSendScConfig GetRootAsILiveSendScConfig(ByteBuffer _bb, ILiveSendScConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSendScConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ILiveScConfig? ScList(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILiveScConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILiveSendScConfig> CreateILiveSendScConfig(FlatBufferBuilder builder, ELiveScOperationType Type = ELiveScOperationType.Send, VectorOffset ScListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddScList(builder, ScListOffset);
		AddType(builder, Type);
		return EndILiveSendScConfig(builder);
	}

	public static void StartILiveSendScConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveScOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScList(FlatBufferBuilder builder, VectorOffset scListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, scListOffset.Value, 0);
	}

	public static VectorOffset CreateScListVector(FlatBufferBuilder builder, Offset<ILiveScConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateScListVectorBlock(FlatBufferBuilder builder, Offset<ILiveScConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILiveScConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILiveScConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILiveScConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateScListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILiveScConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartScListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILiveSendScConfig> EndILiveSendScConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveSendScConfig>(builder.EndTable());
	}

	public ILiveSendScConfigT UnPack()
	{
		ILiveSendScConfigT liveSendScConfigT = new ILiveSendScConfigT();
		UnPackTo(liveSendScConfigT);
		return liveSendScConfigT;
	}

	public void UnPackTo(ILiveSendScConfigT _o)
	{
		_o.Type = Type;
		_o.ScList = new List<ILiveScConfigT>();
		for (int i = 0; i < ScListLength; i++)
		{
			_o.ScList.Add(ScList(i).HasValue ? ScList(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILiveSendScConfig> Pack(FlatBufferBuilder builder, ILiveSendScConfigT _o)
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
		VectorOffset scListOffset = default;
		if (_o.ScList != null)
		{
			Offset<ILiveScConfig>[] array = new Offset<ILiveScConfig>[_o.ScList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILiveScConfig.Pack(builder, _o.ScList[i]);
			}
			scListOffset = CreateScListVector(builder, array);
		}
		return CreateILiveSendScConfig(builder, _o.Type, scListOffset);
	}
}
