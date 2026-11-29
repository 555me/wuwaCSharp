using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IManualOccupationRefSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERefSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERefSourceType.AwakeEntity;
			}
			return (ERefSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IManualOccupationRefSource GetRootAsIManualOccupationRefSource(ByteBuffer _bb)
	{
		return GetRootAsIManualOccupationRefSource(_bb, default);
	}

	public static IManualOccupationRefSource GetRootAsIManualOccupationRefSource(ByteBuffer _bb, IManualOccupationRefSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IManualOccupationRefSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IManualOccupationRefSource> CreateIManualOccupationRefSource(FlatBufferBuilder builder, ERefSourceType Type = ERefSourceType.AwakeEntity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIManualOccupationRefSource(builder);
	}

	public static void StartIManualOccupationRefSource(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERefSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IManualOccupationRefSource> EndIManualOccupationRefSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IManualOccupationRefSource>(builder.EndTable());
	}

	public IManualOccupationRefSourceT UnPack()
	{
		IManualOccupationRefSourceT manualOccupationRefSourceT = new IManualOccupationRefSourceT();
		UnPackTo(manualOccupationRefSourceT);
		return manualOccupationRefSourceT;
	}

	public void UnPackTo(IManualOccupationRefSourceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IManualOccupationRefSource> Pack(FlatBufferBuilder builder, IManualOccupationRefSourceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIManualOccupationRefSource(builder, _o.Type);
	}
}
