using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetWeather : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int WeatherId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int AreaIdsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetWeather GetRootAsISetWeather(ByteBuffer _bb)
	{
		return GetRootAsISetWeather(_bb, default);
	}

	public static ISetWeather GetRootAsISetWeather(ByteBuffer _bb, ISetWeather obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetWeather __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int AreaIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAreaIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetAreaIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ISetWeather> CreateISetWeather(FlatBufferBuilder builder, int WeatherId = 0, VectorOffset AreaIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAreaIds(builder, AreaIdsOffset);
		AddWeatherId(builder, WeatherId);
		AddNullMask(builder, NullMask);
		return EndISetWeather(builder);
	}

	public static void StartISetWeather(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddWeatherId(FlatBufferBuilder builder, int weatherId)
	{
		builder.AddInt(0, weatherId, 0);
	}

	public static void AddAreaIds(FlatBufferBuilder builder, VectorOffset areaIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, areaIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAreaIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAreaIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAreaIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISetWeather> EndISetWeather(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetWeather>(builder.EndTable());
	}

	public ISetWeatherT UnPack()
	{
		ISetWeatherT setWeatherT = new ISetWeatherT();
		UnPackTo(setWeatherT);
		return setWeatherT;
	}

	public void UnPackTo(ISetWeatherT _o)
	{
		_o.WeatherId = WeatherId;
		_o.AreaIds = new List<int>();
		for (int i = 0; i < AreaIdsLength; i++)
		{
			_o.AreaIds.Add(AreaIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISetWeather> Pack(FlatBufferBuilder builder, ISetWeatherT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset areaIdsOffset = default;
		if (_o.AreaIds != null)
		{
			int[] data = _o.AreaIds.ToArray();
			areaIdsOffset = CreateAreaIdsVector(builder, data);
		}
		return CreateISetWeather(builder, _o.WeatherId, areaIdsOffset, _o.NullMask);
	}
}
