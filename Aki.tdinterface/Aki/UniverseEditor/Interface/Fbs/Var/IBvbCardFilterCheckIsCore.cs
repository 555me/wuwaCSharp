using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCheckIsCore : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsCore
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbCardFilterCheckIsCore GetRootAsIBvbCardFilterCheckIsCore(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCheckIsCore(_bb, default);
	}

	public static IBvbCardFilterCheckIsCore GetRootAsIBvbCardFilterCheckIsCore(ByteBuffer _bb, IBvbCardFilterCheckIsCore obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCheckIsCore __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterCheckIsCore> CreateIBvbCardFilterCheckIsCore(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, bool IsCore = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddIsCore(builder, IsCore);
		AddType(builder, Type);
		return EndIBvbCardFilterCheckIsCore(builder);
	}

	public static void StartIBvbCardFilterCheckIsCore(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsCore(FlatBufferBuilder builder, bool isCore)
	{
		builder.AddBool(1, isCore, false);
	}

	public static Offset<IBvbCardFilterCheckIsCore> EndIBvbCardFilterCheckIsCore(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCheckIsCore>(builder.EndTable());
	}

	public IBvbCardFilterCheckIsCoreT UnPack()
	{
		IBvbCardFilterCheckIsCoreT bvbCardFilterCheckIsCoreT = new IBvbCardFilterCheckIsCoreT();
		UnPackTo(bvbCardFilterCheckIsCoreT);
		return bvbCardFilterCheckIsCoreT;
	}

	public void UnPackTo(IBvbCardFilterCheckIsCoreT _o)
	{
		_o.Type = Type;
		_o.IsCore = IsCore;
	}

	public static Offset<IBvbCardFilterCheckIsCore> Pack(FlatBufferBuilder builder, IBvbCardFilterCheckIsCoreT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterCheckIsCore(builder, _o.Type, _o.IsCore);
	}
}
