using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ISaveConfigEnterMethod : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESaveConfigEnterMethod EnterMethod
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESaveConfigEnterMethod.FirstTime;
			}
			return (ESaveConfigEnterMethod)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISaveConfigEnterMethod GetRootAsISaveConfigEnterMethod(ByteBuffer _bb)
	{
		return GetRootAsISaveConfigEnterMethod(_bb, default);
	}

	public static ISaveConfigEnterMethod GetRootAsISaveConfigEnterMethod(ByteBuffer _bb, ISaveConfigEnterMethod obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISaveConfigEnterMethod __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISaveConfigEnterMethod> CreateISaveConfigEnterMethod(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, ESaveConfigEnterMethod EnterMethod = ESaveConfigEnterMethod.FirstTime)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEnterMethod(builder, EnterMethod);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndISaveConfigEnterMethod(builder);
	}

	public static void StartISaveConfigEnterMethod(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddEnterMethod(FlatBufferBuilder builder, ESaveConfigEnterMethod enterMethod)
	{
		builder.AddByte(2, (byte)enterMethod, (byte)0);
	}

	public static Offset<ISaveConfigEnterMethod> EndISaveConfigEnterMethod(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISaveConfigEnterMethod>(builder.EndTable());
	}

	public ISaveConfigEnterMethodT UnPack()
	{
		ISaveConfigEnterMethodT saveConfigEnterMethodT = new ISaveConfigEnterMethodT();
		UnPackTo(saveConfigEnterMethodT);
		return saveConfigEnterMethodT;
	}

	public void UnPackTo(ISaveConfigEnterMethodT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.EnterMethod = EnterMethod;
	}

	public static Offset<ISaveConfigEnterMethod> Pack(FlatBufferBuilder builder, ISaveConfigEnterMethodT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISaveConfigEnterMethod(builder, _o.Type, _o.Compare, _o.EnterMethod);
	}
}
