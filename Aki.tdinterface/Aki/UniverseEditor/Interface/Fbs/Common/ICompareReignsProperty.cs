using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct ICompareReignsProperty : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PropertyId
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

	public EReignsPropertyCompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EReignsPropertyCompare.Eq;
			}
			return (EReignsPropertyCompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Target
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

	public static ICompareReignsProperty GetRootAsICompareReignsProperty(ByteBuffer _bb)
	{
		return GetRootAsICompareReignsProperty(_bb, default);
	}

	public static ICompareReignsProperty GetRootAsICompareReignsProperty(ByteBuffer _bb, ICompareReignsProperty obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareReignsProperty __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareReignsProperty> CreateICompareReignsProperty(FlatBufferBuilder builder, int PropertyId = 0, EReignsPropertyCompare Compare = EReignsPropertyCompare.Eq, int Target = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTarget(builder, Target);
		AddPropertyId(builder, PropertyId);
		AddCompare(builder, Compare);
		return EndICompareReignsProperty(builder);
	}

	public static void StartICompareReignsProperty(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPropertyId(FlatBufferBuilder builder, int propertyId)
	{
		builder.AddInt(0, propertyId, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, EReignsPropertyCompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int target)
	{
		builder.AddInt(2, target, 0);
	}

	public static Offset<ICompareReignsProperty> EndICompareReignsProperty(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareReignsProperty>(builder.EndTable());
	}

	public ICompareReignsPropertyT UnPack()
	{
		ICompareReignsPropertyT compareReignsPropertyT = new ICompareReignsPropertyT();
		UnPackTo(compareReignsPropertyT);
		return compareReignsPropertyT;
	}

	public void UnPackTo(ICompareReignsPropertyT _o)
	{
		_o.PropertyId = PropertyId;
		_o.Compare = Compare;
		_o.Target = Target;
	}

	public static Offset<ICompareReignsProperty> Pack(FlatBufferBuilder builder, ICompareReignsPropertyT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareReignsProperty(builder, _o.PropertyId, _o.Compare, _o.Target);
	}
}
