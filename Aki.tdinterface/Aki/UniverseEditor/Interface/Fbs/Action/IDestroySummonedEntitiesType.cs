using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroySummonedEntitiesType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESummonEntityType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESummonEntityType.Vehicle;
			}
			return (ESummonEntityType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string TemplateId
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

	public static IDestroySummonedEntitiesType GetRootAsIDestroySummonedEntitiesType(ByteBuffer _bb)
	{
		return GetRootAsIDestroySummonedEntitiesType(_bb, default);
	}

	public static IDestroySummonedEntitiesType GetRootAsIDestroySummonedEntitiesType(ByteBuffer _bb, IDestroySummonedEntitiesType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroySummonedEntitiesType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateIdBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTemplateIdArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IDestroySummonedEntitiesType> CreateIDestroySummonedEntitiesType(FlatBufferBuilder builder, ESummonEntityType Type = ESummonEntityType.Vehicle, StringOffset TemplateIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTemplateId(builder, TemplateIdOffset);
		AddType(builder, Type);
		return EndIDestroySummonedEntitiesType(builder);
	}

	public static void StartIDestroySummonedEntitiesType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESummonEntityType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, StringOffset templateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, templateIdOffset.Value, 0);
	}

	public static Offset<IDestroySummonedEntitiesType> EndIDestroySummonedEntitiesType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroySummonedEntitiesType>(builder.EndTable());
	}

	public IDestroySummonedEntitiesTypeT UnPack()
	{
		IDestroySummonedEntitiesTypeT destroySummonedEntitiesTypeT = new IDestroySummonedEntitiesTypeT();
		UnPackTo(destroySummonedEntitiesTypeT);
		return destroySummonedEntitiesTypeT;
	}

	public void UnPackTo(IDestroySummonedEntitiesTypeT _o)
	{
		_o.Type = Type;
		_o.TemplateId = TemplateId;
	}

	public static Offset<IDestroySummonedEntitiesType> Pack(FlatBufferBuilder builder, IDestroySummonedEntitiesTypeT _o)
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
		StringOffset templateIdOffset = ((_o.TemplateId == null) ? default(StringOffset) : builder.CreateString(_o.TemplateId));
		return CreateIDestroySummonedEntitiesType(builder, _o.Type, templateIdOffset);
	}
}
