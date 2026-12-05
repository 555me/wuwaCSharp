using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEnableAllPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerOperationType.EnableAll;
			}
			return (EPlayerOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsUiFadeEffect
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

	public static IEnableAllPlayerOperation GetRootAsIEnableAllPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsIEnableAllPlayerOperation(_bb, default);
	}

	public static IEnableAllPlayerOperation GetRootAsIEnableAllPlayerOperation(ByteBuffer _bb, IEnableAllPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnableAllPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEnableAllPlayerOperation> CreateIEnableAllPlayerOperation(FlatBufferBuilder builder, EPlayerOperationType Type = EPlayerOperationType.EnableAll, bool IsUiFadeEffect = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddIsUiFadeEffect(builder, IsUiFadeEffect);
		AddType(builder, Type);
		return EndIEnableAllPlayerOperation(builder);
	}

	public static void StartIEnableAllPlayerOperation(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsUiFadeEffect(FlatBufferBuilder builder, bool isUiFadeEffect)
	{
		builder.AddBool(1, isUiFadeEffect, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IEnableAllPlayerOperation> EndIEnableAllPlayerOperation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnableAllPlayerOperation>(builder.EndTable());
	}

	public IEnableAllPlayerOperationT UnPack()
	{
		IEnableAllPlayerOperationT enableAllPlayerOperationT = new IEnableAllPlayerOperationT();
		UnPackTo(enableAllPlayerOperationT);
		return enableAllPlayerOperationT;
	}

	public void UnPackTo(IEnableAllPlayerOperationT _o)
	{
		_o.Type = Type;
		_o.IsUiFadeEffect = IsUiFadeEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnableAllPlayerOperation> Pack(FlatBufferBuilder builder, IEnableAllPlayerOperationT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEnableAllPlayerOperation(builder, _o.Type, _o.IsUiFadeEffect, _o.NullMask);
	}
}
