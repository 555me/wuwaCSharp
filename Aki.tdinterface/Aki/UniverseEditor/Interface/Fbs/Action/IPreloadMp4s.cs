using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadMp4s : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPreloadObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPreloadObjectType.PreloadTrialCharacterForSkill;
			}
			return (EPreloadObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Mp4sLength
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

	public static IPreloadMp4s GetRootAsIPreloadMp4s(ByteBuffer _bb)
	{
		return GetRootAsIPreloadMp4s(_bb, default);
	}

	public static IPreloadMp4s GetRootAsIPreloadMp4s(ByteBuffer _bb, IPreloadMp4s obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadMp4s __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Mp4s(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IPreloadMp4s> CreateIPreloadMp4s(FlatBufferBuilder builder, EPreloadObjectType Type = EPreloadObjectType.PreloadTrialCharacterForSkill, VectorOffset Mp4sOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMp4s(builder, Mp4sOffset);
		AddType(builder, Type);
		return EndIPreloadMp4s(builder);
	}

	public static void StartIPreloadMp4s(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPreloadObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMp4s(FlatBufferBuilder builder, VectorOffset mp4sOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mp4sOffset.Value, 0);
	}

	public static VectorOffset CreateMp4sVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4sVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4sVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMp4sVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMp4sVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPreloadMp4s> EndIPreloadMp4s(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreloadMp4s>(builder.EndTable());
	}

	public IPreloadMp4sT UnPack()
	{
		IPreloadMp4sT preloadMp4sT = new IPreloadMp4sT();
		UnPackTo(preloadMp4sT);
		return preloadMp4sT;
	}

	public void UnPackTo(IPreloadMp4sT _o)
	{
		_o.Type = Type;
		_o.Mp4s = new List<string>();
		for (int i = 0; i < Mp4sLength; i++)
		{
			_o.Mp4s.Add(Mp4s(i));
		}
	}

	public static Offset<IPreloadMp4s> Pack(FlatBufferBuilder builder, IPreloadMp4sT _o)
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
		VectorOffset mp4sOffset = default;
		if (_o.Mp4s != null)
		{
			StringOffset[] array = new StringOffset[_o.Mp4s.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Mp4s[i]);
			}
			mp4sOffset = CreateMp4sVector(builder, array);
		}
		return CreateIPreloadMp4s(builder, _o.Type, mp4sOffset);
	}
}
