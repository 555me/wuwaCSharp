using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityTemplateContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVarContext Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVarContext.None;
			}
			return (EVarContext)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Id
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityTemplateContext GetRootAsIEntityTemplateContext(ByteBuffer _bb)
	{
		return GetRootAsIEntityTemplateContext(_bb, default);
	}

	public static IEntityTemplateContext GetRootAsIEntityTemplateContext(ByteBuffer _bb, IEntityTemplateContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTemplateContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEntityTemplateContext> CreateIEntityTemplateContext(FlatBufferBuilder builder, EVarContext Type = EVarContext.None, StringOffset IdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddId(builder, IdOffset);
		AddType(builder, Type);
		return EndIEntityTemplateContext(builder);
	}

	public static void StartIEntityTemplateContext(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVarContext type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, StringOffset idOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, idOffset.Value, 0);
	}

	public static Offset<IEntityTemplateContext> EndIEntityTemplateContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTemplateContext>(builder.EndTable());
	}

	public IEntityTemplateContextT UnPack()
	{
		IEntityTemplateContextT entityTemplateContextT = new IEntityTemplateContextT();
		UnPackTo(entityTemplateContextT);
		return entityTemplateContextT;
	}

	public void UnPackTo(IEntityTemplateContextT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
	}

	public static Offset<IEntityTemplateContext> Pack(FlatBufferBuilder builder, IEntityTemplateContextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset idOffset = ((_o.Id == null) ? default(StringOffset) : builder.CreateString(_o.Id));
		return CreateIEntityTemplateContext(builder, _o.Type, idOffset);
	}
}
