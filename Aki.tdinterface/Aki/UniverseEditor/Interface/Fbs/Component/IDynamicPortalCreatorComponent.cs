using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicPortalCreatorComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IDynamicPortalByBullet? Model
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDynamicPortalByBullet).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IDynamicPortalCreatorComponent GetRootAsIDynamicPortalCreatorComponent(ByteBuffer _bb)
	{
		return GetRootAsIDynamicPortalCreatorComponent(_bb, default);
	}

	public static IDynamicPortalCreatorComponent GetRootAsIDynamicPortalCreatorComponent(ByteBuffer _bb, IDynamicPortalCreatorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicPortalCreatorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDynamicPortalCreatorComponent> CreateIDynamicPortalCreatorComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IDynamicPortalByBullet> ModelOffset = default(Offset<IDynamicPortalByBullet>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddModel(builder, ModelOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIDynamicPortalCreatorComponent(builder);
	}

	public static void StartIDynamicPortalCreatorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddModel(FlatBufferBuilder builder, Offset<IDynamicPortalByBullet> modelOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, modelOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDynamicPortalCreatorComponent> EndIDynamicPortalCreatorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicPortalCreatorComponent>(builder.EndTable());
	}

	public IDynamicPortalCreatorComponentT UnPack()
	{
		IDynamicPortalCreatorComponentT dynamicPortalCreatorComponentT = new IDynamicPortalCreatorComponentT();
		UnPackTo(dynamicPortalCreatorComponentT);
		return dynamicPortalCreatorComponentT;
	}

	public void UnPackTo(IDynamicPortalCreatorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Model = (Model.HasValue ? Model.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IDynamicPortalCreatorComponent> Pack(FlatBufferBuilder builder, IDynamicPortalCreatorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDynamicPortalByBullet> modelOffset = ((_o.Model == null) ? default(Offset<IDynamicPortalByBullet>) : IDynamicPortalByBullet.Pack(builder, _o.Model));
		return CreateIDynamicPortalCreatorComponent(builder, _o.Disabled, modelOffset, _o.NullMask);
	}
}
