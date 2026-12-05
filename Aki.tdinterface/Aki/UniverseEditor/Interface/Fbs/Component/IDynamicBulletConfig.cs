using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicBulletConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BulletId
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

	public EPortalModel PortalModel
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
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

	public static IDynamicBulletConfig GetRootAsIDynamicBulletConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicBulletConfig(_bb, default);
	}

	public static IDynamicBulletConfig GetRootAsIDynamicBulletConfig(ByteBuffer _bb, IDynamicBulletConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicBulletConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTemplateIdBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTemplateIdArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IDynamicBulletConfig> CreateIDynamicBulletConfig(FlatBufferBuilder builder, int BulletId = 0, EPortalModel PortalModel = EPortalModel.A, StringOffset TemplateIdOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTemplateId(builder, TemplateIdOffset);
		AddBulletId(builder, BulletId);
		AddPortalModel(builder, PortalModel);
		return EndIDynamicBulletConfig(builder);
	}

	public static void StartIDynamicBulletConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBulletId(FlatBufferBuilder builder, int bulletId)
	{
		builder.AddInt(0, bulletId, 0);
	}

	public static void AddPortalModel(FlatBufferBuilder builder, EPortalModel portalModel)
	{
		builder.AddByte(1, (byte)portalModel, (byte)0);
	}

	public static void AddTemplateId(FlatBufferBuilder builder, StringOffset templateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, templateIdOffset.Value, 0);
	}

	public static Offset<IDynamicBulletConfig> EndIDynamicBulletConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicBulletConfig>(builder.EndTable());
	}

	public IDynamicBulletConfigT UnPack()
	{
		IDynamicBulletConfigT dynamicBulletConfigT = new IDynamicBulletConfigT();
		UnPackTo(dynamicBulletConfigT);
		return dynamicBulletConfigT;
	}

	public void UnPackTo(IDynamicBulletConfigT _o)
	{
		_o.BulletId = BulletId;
		_o.PortalModel = PortalModel;
		_o.TemplateId = TemplateId;
	}

	public static Offset<IDynamicBulletConfig> Pack(FlatBufferBuilder builder, IDynamicBulletConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset templateIdOffset = ((_o.TemplateId == null) ? default(StringOffset) : builder.CreateString(_o.TemplateId));
		return CreateIDynamicBulletConfig(builder, _o.BulletId, _o.PortalModel, templateIdOffset);
	}
}
