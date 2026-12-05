using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckIsGlobalTimeScaleEnabled : IFlatbufferObject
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

	public bool Enabled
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

	public static ICheckIsGlobalTimeScaleEnabled GetRootAsICheckIsGlobalTimeScaleEnabled(ByteBuffer _bb)
	{
		return GetRootAsICheckIsGlobalTimeScaleEnabled(_bb, default);
	}

	public static ICheckIsGlobalTimeScaleEnabled GetRootAsICheckIsGlobalTimeScaleEnabled(ByteBuffer _bb, ICheckIsGlobalTimeScaleEnabled obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckIsGlobalTimeScaleEnabled __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckIsGlobalTimeScaleEnabled> CreateICheckIsGlobalTimeScaleEnabled(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool Enabled = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEnabled(builder, Enabled);
		AddType(builder, Type);
		return EndICheckIsGlobalTimeScaleEnabled(builder);
	}

	public static void StartICheckIsGlobalTimeScaleEnabled(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnabled(FlatBufferBuilder builder, bool enabled)
	{
		builder.AddBool(1, enabled, false);
	}

	public static Offset<ICheckIsGlobalTimeScaleEnabled> EndICheckIsGlobalTimeScaleEnabled(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckIsGlobalTimeScaleEnabled>(builder.EndTable());
	}

	public ICheckIsGlobalTimeScaleEnabledT UnPack()
	{
		ICheckIsGlobalTimeScaleEnabledT checkIsGlobalTimeScaleEnabledT = new ICheckIsGlobalTimeScaleEnabledT();
		UnPackTo(checkIsGlobalTimeScaleEnabledT);
		return checkIsGlobalTimeScaleEnabledT;
	}

	public void UnPackTo(ICheckIsGlobalTimeScaleEnabledT _o)
	{
		_o.Type = Type;
		_o.Enabled = Enabled;
	}

	public static Offset<ICheckIsGlobalTimeScaleEnabled> Pack(FlatBufferBuilder builder, ICheckIsGlobalTimeScaleEnabledT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckIsGlobalTimeScaleEnabled(builder, _o.Type, _o.Enabled);
	}
}
