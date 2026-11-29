using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IAreaFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public string Desc
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAirCurrentData? Data
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAirCurrentData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAreaFunction GetRootAsIAreaFunction(ByteBuffer _bb)
	{
		return GetRootAsIAreaFunction(_bb, default);
	}

	public static IAreaFunction GetRootAsIAreaFunction(ByteBuffer _bb, IAreaFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAreaFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDescBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDescArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IAreaFunction> CreateIAreaFunction(FlatBufferBuilder builder, int Id = 0, StringOffset DescOffset = default(StringOffset), Offset<IAirCurrentData> DataOffset = default(Offset<IAirCurrentData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddData(builder, DataOffset);
		AddDesc(builder, DescOffset);
		AddId(builder, Id);
		return EndIAreaFunction(builder);
	}

	public static void StartIAreaFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddDesc(FlatBufferBuilder builder, StringOffset descOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, descOffset.Value, 0);
	}

	public static void AddData(FlatBufferBuilder builder, Offset<IAirCurrentData> dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, dataOffset.Value, 0);
	}

	public static Offset<IAreaFunction> EndIAreaFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAreaFunction>(builder.EndTable());
	}

	public IAreaFunctionT UnPack()
	{
		IAreaFunctionT areaFunctionT = new IAreaFunctionT();
		UnPackTo(areaFunctionT);
		return areaFunctionT;
	}

	public void UnPackTo(IAreaFunctionT _o)
	{
		_o.Id = Id;
		_o.Desc = Desc;
		_o.Data = (Data.HasValue ? Data.Value.UnPack() : null);
	}

	public static Offset<IAreaFunction> Pack(FlatBufferBuilder builder, IAreaFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset descOffset = ((_o.Desc == null) ? default(StringOffset) : builder.CreateString(_o.Desc));
		Offset<IAirCurrentData> dataOffset = ((_o.Data == null) ? default(Offset<IAirCurrentData>) : IAirCurrentData.Pack(builder, _o.Data));
		return CreateIAreaFunction(builder, _o.Id, descOffset, dataOffset);
	}
}
