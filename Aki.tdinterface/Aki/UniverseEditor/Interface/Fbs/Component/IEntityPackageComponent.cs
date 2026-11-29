using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityPackageComponent : IFlatbufferObject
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

	public bool BindTemplate
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEntityPackageData? PackageData
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityPackageData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IEntityPackageComponent GetRootAsIEntityPackageComponent(ByteBuffer _bb)
	{
		return GetRootAsIEntityPackageComponent(_bb, default);
	}

	public static IEntityPackageComponent GetRootAsIEntityPackageComponent(ByteBuffer _bb, IEntityPackageComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityPackageComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEntityPackageComponent> CreateIEntityPackageComponent(FlatBufferBuilder builder, bool Disabled = false, bool BindTemplate = false, Offset<IEntityPackageData> PackageDataOffset = default(Offset<IEntityPackageData>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPackageData(builder, PackageDataOffset);
		AddNullMask(builder, NullMask);
		AddBindTemplate(builder, BindTemplate);
		AddDisabled(builder, Disabled);
		return EndIEntityPackageComponent(builder);
	}

	public static void StartIEntityPackageComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddBindTemplate(FlatBufferBuilder builder, bool bindTemplate)
	{
		builder.AddBool(1, bindTemplate, false);
	}

	public static void AddPackageData(FlatBufferBuilder builder, Offset<IEntityPackageData> packageDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, packageDataOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IEntityPackageComponent> EndIEntityPackageComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityPackageComponent>(builder.EndTable());
	}

	public IEntityPackageComponentT UnPack()
	{
		IEntityPackageComponentT entityPackageComponentT = new IEntityPackageComponentT();
		UnPackTo(entityPackageComponentT);
		return entityPackageComponentT;
	}

	public void UnPackTo(IEntityPackageComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.BindTemplate = BindTemplate;
		_o.PackageData = (PackageData.HasValue ? PackageData.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityPackageComponent> Pack(FlatBufferBuilder builder, IEntityPackageComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityPackageData> packageDataOffset = ((_o.PackageData == null) ? default(Offset<IEntityPackageData>) : IEntityPackageData.Pack(builder, _o.PackageData));
		return CreateIEntityPackageComponent(builder, _o.Disabled, _o.BindTemplate, packageDataOffset, _o.NullMask);
	}
}
