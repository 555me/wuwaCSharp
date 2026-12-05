using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortalConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPortalModel.A;
			}
			return (EPortalModel)__p.bb.Get(num + __p.bb_pos);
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

	public static IDynamicPortalConfig GetRootAsIDynamicPortalConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortalConfig(_bb, default);
	}

	public static IDynamicPortalConfig GetRootAsIDynamicPortalConfig(ByteBuffer _bb, IDynamicPortalConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortalConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IDynamicPortalConfig> CreateIDynamicPortalConfig(FlatBufferBuilder builder, EPortalModel PortalModel = EPortalModel.A, StringOffset TemplateIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTemplateId(builder, TemplateIdOffset);
		AddPortalModel(builder, PortalModel);
		return EndIDynamicPortalConfig(builder);
	}

	public static void StartIDynamicPortalConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPortalModel(FlatBufferBuilder builder, EPortalModel portalModel)
	{
		builder.AddByte(0, (byte)portalModel, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, StringOffset templateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, templateIdOffset.Value, 0);
	}

	public static Offset<IDynamicPortalConfig> EndIDynamicPortalConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicPortalConfig>(builder.EndTable());
	}

	public IDynamicPortalConfigT UnPack()
	{
		IDynamicPortalConfigT dynamicPortalConfigT = new IDynamicPortalConfigT();
		UnPackTo(dynamicPortalConfigT);
		return dynamicPortalConfigT;
	}

	public void UnPackTo(IDynamicPortalConfigT _o)
	{
		_o.PortalModel = PortalModel;
		_o.TemplateId = TemplateId;
	}

	public static Offset<IDynamicPortalConfig> Pack(FlatBufferBuilder builder, IDynamicPortalConfigT _o)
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
		return CreateIDynamicPortalConfig(builder, _o.PortalModel, templateIdOffset);
	}
}
