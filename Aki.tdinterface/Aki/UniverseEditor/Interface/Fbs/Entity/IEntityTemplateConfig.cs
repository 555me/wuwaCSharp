using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityTemplateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TemplatesLength
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IEntityTemplateConfig GetRootAsIEntityTemplateConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityTemplateConfig(_bb, default);
	}

	public static IEntityTemplateConfig GetRootAsIEntityTemplateConfig(ByteBuffer _bb, IEntityTemplateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTemplateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityTemplate? Templates(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityTemplate).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityTemplateConfig> CreateIEntityTemplateConfig(FlatBufferBuilder builder, VectorOffset TemplatesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTemplates(builder, TemplatesOffset);
		return EndIEntityTemplateConfig(builder);
	}

	public static void StartIEntityTemplateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTemplates(FlatBufferBuilder builder, VectorOffset templatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, templatesOffset.Value, 0);
	}

	public static VectorOffset CreateTemplatesVector(FlatBufferBuilder builder, Offset<IEntityTemplate>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplatesVectorBlock(FlatBufferBuilder builder, Offset<IEntityTemplate>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplatesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityTemplate>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityTemplate>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTemplatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityTemplate>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTemplatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEntityTemplateConfig> EndIEntityTemplateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTemplateConfig>(builder.EndTable());
	}

	public IEntityTemplateConfigT UnPack()
	{
		IEntityTemplateConfigT entityTemplateConfigT = new IEntityTemplateConfigT();
		UnPackTo(entityTemplateConfigT);
		return entityTemplateConfigT;
	}

	public void UnPackTo(IEntityTemplateConfigT _o)
	{
		_o.Templates = new List<IEntityTemplateT>();
		for (int i = 0; i < TemplatesLength; i++)
		{
			_o.Templates.Add(Templates(i).HasValue ? Templates(i).Value.UnPack() : null);
		}
	}

	public static Offset<IEntityTemplateConfig> Pack(FlatBufferBuilder builder, IEntityTemplateConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset templatesOffset = default;
		if (_o.Templates != null)
		{
			Offset<IEntityTemplate>[] array = new Offset<IEntityTemplate>[_o.Templates.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityTemplate.Pack(builder, _o.Templates[i]);
			}
			templatesOffset = CreateTemplatesVector(builder, array);
		}
		return CreateIEntityTemplateConfig(builder, templatesOffset);
	}
}
