using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFixedAngleItem : IFlatbufferObject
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

	public int RotateAngle
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IFixedAngleItem GetRootAsIFixedAngleItem(ByteBuffer _bb)
	{
		return GetRootAsIFixedAngleItem(_bb, default);
	}

	public static IFixedAngleItem GetRootAsIFixedAngleItem(ByteBuffer _bb, IFixedAngleItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedAngleItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedAngleItem> CreateIFixedAngleItem(FlatBufferBuilder builder, int InitAngle = 0, int TargetAngle = 0, int RotateAngle = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRotateAngle(builder, RotateAngle);
		AddTargetAngle(builder, TargetAngle);
		AddInitAngle(builder, InitAngle);
		return EndIFixedAngleItem(builder);
	}

	public static void StartIFixedAngleItem(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddInitAngle(FlatBufferBuilder builder, int initAngle)
	{
		builder.AddInt(0, initAngle, 0);
	}

	public static void AddTargetAngle(FlatBufferBuilder builder, int targetAngle)
	{
		builder.AddInt(1, targetAngle, 0);
	}

	public static void AddRotateAngle(FlatBufferBuilder builder, int rotateAngle)
	{
		builder.AddInt(2, rotateAngle, 0);
	}

	public static Offset<IFixedAngleItem> EndIFixedAngleItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedAngleItem>(builder.EndTable());
	}

	public IFixedAngleItemT UnPack()
	{
		IFixedAngleItemT fixedAngleItemT = new IFixedAngleItemT();
		UnPackTo(fixedAngleItemT);
		return fixedAngleItemT;
	}

	public void UnPackTo(IFixedAngleItemT _o)
	{
		_o.InitAngle = InitAngle;
		_o.TargetAngle = TargetAngle;
		_o.RotateAngle = RotateAngle;
	}

	public static Offset<IFixedAngleItem> Pack(FlatBufferBuilder builder, IFixedAngleItemT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFixedAngleItem(builder, _o.InitAngle, _o.TargetAngle, _o.RotateAngle);
	}
}
