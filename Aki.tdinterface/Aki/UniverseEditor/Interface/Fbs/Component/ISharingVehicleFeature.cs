using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISharingVehicleFeature : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleFeatureFlag Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleFeatureFlag.None;
			}
			return (EVehicleFeatureFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAffectionDegreeSourceType AffectionDegreeSourceType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAffectionDegreeSourceType.CyberpunkCollaboration;
			}
			return (EAffectionDegreeSourceType)__p.bb.Get(num + __p.bb_pos);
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

	public static ISharingVehicleFeature GetRootAsISharingVehicleFeature(ByteBuffer _bb)
	{
		return GetRootAsISharingVehicleFeature(_bb, default);
	}

	public static ISharingVehicleFeature GetRootAsISharingVehicleFeature(ByteBuffer _bb, ISharingVehicleFeature obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISharingVehicleFeature __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISharingVehicleFeature> CreateISharingVehicleFeature(FlatBufferBuilder builder, EVehicleFeatureFlag Type = EVehicleFeatureFlag.None, EAffectionDegreeSourceType AffectionDegreeSourceType = EAffectionDegreeSourceType.CyberpunkCollaboration, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddAffectionDegreeSourceType(builder, AffectionDegreeSourceType);
		AddType(builder, Type);
		return EndISharingVehicleFeature(builder);
	}

	public static void StartISharingVehicleFeature(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleFeatureFlag type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAffectionDegreeSourceType(FlatBufferBuilder builder, EAffectionDegreeSourceType affectionDegreeSourceType)
	{
		builder.AddByte(1, (byte)affectionDegreeSourceType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISharingVehicleFeature> EndISharingVehicleFeature(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISharingVehicleFeature>(builder.EndTable());
	}

	public ISharingVehicleFeatureT UnPack()
	{
		ISharingVehicleFeatureT sharingVehicleFeatureT = new ISharingVehicleFeatureT();
		UnPackTo(sharingVehicleFeatureT);
		return sharingVehicleFeatureT;
	}

	public void UnPackTo(ISharingVehicleFeatureT _o)
	{
		_o.Type = Type;
		_o.AffectionDegreeSourceType = AffectionDegreeSourceType;
		_o.NullMask = NullMask;
	}

	public static Offset<ISharingVehicleFeature> Pack(FlatBufferBuilder builder, ISharingVehicleFeatureT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISharingVehicleFeature(builder, _o.Type, _o.AffectionDegreeSourceType, _o.NullMask);
	}
}
