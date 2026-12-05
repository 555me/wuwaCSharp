using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAlertValueSpeedChangeType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EValueChangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EValueChangeType.AddOrSub;
			}
			return (EValueChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAlertValueSpeedChangeType GetRootAsIAlertValueSpeedChangeType(ByteBuffer _bb)
	{
		return GetRootAsIAlertValueSpeedChangeType(_bb, default);
	}

	public static IAlertValueSpeedChangeType GetRootAsIAlertValueSpeedChangeType(ByteBuffer _bb, IAlertValueSpeedChangeType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAlertValueSpeedChangeType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAlertValueSpeedChangeType> CreateIAlertValueSpeedChangeType(FlatBufferBuilder builder, EValueChangeType Type = EValueChangeType.AddOrSub)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIAlertValueSpeedChangeType(builder);
	}

	public static void StartIAlertValueSpeedChangeType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EValueChangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IAlertValueSpeedChangeType> EndIAlertValueSpeedChangeType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAlertValueSpeedChangeType>(builder.EndTable());
	}

	public IAlertValueSpeedChangeTypeT UnPack()
	{
		IAlertValueSpeedChangeTypeT alertValueSpeedChangeTypeT = new IAlertValueSpeedChangeTypeT();
		UnPackTo(alertValueSpeedChangeTypeT);
		return alertValueSpeedChangeTypeT;
	}

	public void UnPackTo(IAlertValueSpeedChangeTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IAlertValueSpeedChangeType> Pack(FlatBufferBuilder builder, IAlertValueSpeedChangeTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAlertValueSpeedChangeType(builder, _o.Type);
	}
}
