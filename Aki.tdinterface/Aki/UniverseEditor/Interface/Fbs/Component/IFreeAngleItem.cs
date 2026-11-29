using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFreeAngleItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int InitAngle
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

	public int TargetAngle
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFreeAngleItem GetRootAsIFreeAngleItem(ByteBuffer _bb)
	{
		return GetRootAsIFreeAngleItem(_bb, default);
	}

	public static IFreeAngleItem GetRootAsIFreeAngleItem(ByteBuffer _bb, IFreeAngleItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFreeAngleItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFreeAngleItem> CreateIFreeAngleItem(FlatBufferBuilder builder, int InitAngle = 0, int TargetAngle = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetAngle(builder, TargetAngle);
		AddInitAngle(builder, InitAngle);
		return EndIFreeAngleItem(builder);
	}

	public static void StartIFreeAngleItem(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInitAngle(FlatBufferBuilder builder, int initAngle)
	{
		builder.AddInt(0, initAngle, 0);
	}

	public static void AddTargetAngle(FlatBufferBuilder builder, int targetAngle)
	{
		builder.AddInt(1, targetAngle, 0);
	}

	public static Offset<IFreeAngleItem> EndIFreeAngleItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFreeAngleItem>(builder.EndTable());
	}

	public IFreeAngleItemT UnPack()
	{
		IFreeAngleItemT freeAngleItemT = new IFreeAngleItemT();
		UnPackTo(freeAngleItemT);
		return freeAngleItemT;
	}

	public void UnPackTo(IFreeAngleItemT _o)
	{
		_o.InitAngle = InitAngle;
		_o.TargetAngle = TargetAngle;
	}

	public static Offset<IFreeAngleItem> Pack(FlatBufferBuilder builder, IFreeAngleItemT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFreeAngleItem(builder, _o.InitAngle, _o.TargetAngle);
	}
}
