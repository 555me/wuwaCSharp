using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneRecordActionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhoneMessageId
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

	public int DialogProgress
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

	public static IPhoneRecordActionConfig GetRootAsIPhoneRecordActionConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhoneRecordActionConfig(_bb, default);
	}

	public static IPhoneRecordActionConfig GetRootAsIPhoneRecordActionConfig(ByteBuffer _bb, IPhoneRecordActionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneRecordActionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneRecordActionConfig> CreateIPhoneRecordActionConfig(FlatBufferBuilder builder, int PhoneMessageId = 0, int DialogProgress = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDialogProgress(builder, DialogProgress);
		AddPhoneMessageId(builder, PhoneMessageId);
		AddNullMask(builder, NullMask);
		return EndIPhoneRecordActionConfig(builder);
	}

	public static void StartIPhoneRecordActionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddPhoneMessageId(FlatBufferBuilder builder, int phoneMessageId)
	{
		builder.AddInt(0, phoneMessageId, 0);
	}

	public static void AddDialogProgress(FlatBufferBuilder builder, int dialogProgress)
	{
		builder.AddInt(1, dialogProgress, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPhoneRecordActionConfig> EndIPhoneRecordActionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneRecordActionConfig>(builder.EndTable());
	}

	public IPhoneRecordActionConfigT UnPack()
	{
		IPhoneRecordActionConfigT phoneRecordActionConfigT = new IPhoneRecordActionConfigT();
		UnPackTo(phoneRecordActionConfigT);
		return phoneRecordActionConfigT;
	}

	public void UnPackTo(IPhoneRecordActionConfigT _o)
	{
		_o.PhoneMessageId = PhoneMessageId;
		_o.DialogProgress = DialogProgress;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhoneRecordActionConfig> Pack(FlatBufferBuilder builder, IPhoneRecordActionConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneRecordActionConfig(builder, _o.PhoneMessageId, _o.DialogProgress, _o.NullMask);
	}
}
