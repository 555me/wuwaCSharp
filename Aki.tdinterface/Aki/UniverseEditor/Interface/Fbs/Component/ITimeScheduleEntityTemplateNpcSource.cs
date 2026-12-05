using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleEntityTemplateNpcSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETimeScheduleNpcSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETimeScheduleNpcSourceType.EntityTemplate;
			}
			return (ETimeScheduleNpcSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TemplateIdsLength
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

	public static ITimeScheduleEntityTemplateNpcSource GetRootAsITimeScheduleEntityTemplateNpcSource(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleEntityTemplateNpcSource(_bb, default);
	}

	public static ITimeScheduleEntityTemplateNpcSource GetRootAsITimeScheduleEntityTemplateNpcSource(ByteBuffer _bb, ITimeScheduleEntityTemplateNpcSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleEntityTemplateNpcSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string TemplateIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<ITimeScheduleEntityTemplateNpcSource> CreateITimeScheduleEntityTemplateNpcSource(FlatBufferBuilder builder, ETimeScheduleNpcSourceType Type = ETimeScheduleNpcSourceType.EntityTemplate, VectorOffset TemplateIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTemplateIds(builder, TemplateIdsOffset);
		AddType(builder, Type);
		return EndITimeScheduleEntityTemplateNpcSource(builder);
	}

	public static void StartITimeScheduleEntityTemplateNpcSource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETimeScheduleNpcSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTemplateIds(FlatBufferBuilder builder, VectorOffset templateIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, templateIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTemplateIdsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplateIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTemplateIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITimeScheduleEntityTemplateNpcSource> EndITimeScheduleEntityTemplateNpcSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleEntityTemplateNpcSource>(builder.EndTable());
	}

	public ITimeScheduleEntityTemplateNpcSourceT UnPack()
	{
		ITimeScheduleEntityTemplateNpcSourceT timeScheduleEntityTemplateNpcSourceT = new ITimeScheduleEntityTemplateNpcSourceT();
		UnPackTo(timeScheduleEntityTemplateNpcSourceT);
		return timeScheduleEntityTemplateNpcSourceT;
	}

	public void UnPackTo(ITimeScheduleEntityTemplateNpcSourceT _o)
	{
		_o.Type = Type;
		_o.TemplateIds = new List<string>();
		for (int i = 0; i < TemplateIdsLength; i++)
		{
			_o.TemplateIds.Add(TemplateIds(i));
		}
	}

	public static Offset<ITimeScheduleEntityTemplateNpcSource> Pack(FlatBufferBuilder builder, ITimeScheduleEntityTemplateNpcSourceT _o)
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
		VectorOffset templateIdsOffset = default;
		if (_o.TemplateIds != null)
		{
			StringOffset[] array = new StringOffset[_o.TemplateIds.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.TemplateIds[i]);
			}
			templateIdsOffset = CreateTemplateIdsVector(builder, array);
		}
		return CreateITimeScheduleEntityTemplateNpcSource(builder, _o.Type, templateIdsOffset);
	}
}
