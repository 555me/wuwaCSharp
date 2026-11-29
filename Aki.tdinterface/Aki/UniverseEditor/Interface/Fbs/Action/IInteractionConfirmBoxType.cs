using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractionConfirmBoxType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractionConfirmBoxType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractionConfirmBoxType.Common;
			}
			return (EInteractionConfirmBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractionConfirmBoxType GetRootAsIInteractionConfirmBoxType(ByteBuffer _bb)
	{
		return GetRootAsIInteractionConfirmBoxType(_bb, default);
	}

	public static IInteractionConfirmBoxType GetRootAsIInteractionConfirmBoxType(ByteBuffer _bb, IInteractionConfirmBoxType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractionConfirmBoxType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractionConfirmBoxType> CreateIInteractionConfirmBoxType(FlatBufferBuilder builder, EInteractionConfirmBoxType Type = EInteractionConfirmBoxType.Common)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInteractionConfirmBoxType(builder);
	}

	public static void StartIInteractionConfirmBoxType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractionConfirmBoxType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInteractionConfirmBoxType> EndIInteractionConfirmBoxType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractionConfirmBoxType>(builder.EndTable());
	}

	public IInteractionConfirmBoxTypeT UnPack()
	{
		IInteractionConfirmBoxTypeT interactionConfirmBoxTypeT = new IInteractionConfirmBoxTypeT();
		UnPackTo(interactionConfirmBoxTypeT);
		return interactionConfirmBoxTypeT;
	}

	public void UnPackTo(IInteractionConfirmBoxTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInteractionConfirmBoxType> Pack(FlatBufferBuilder builder, IInteractionConfirmBoxTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInteractionConfirmBoxType(builder, _o.Type);
	}
}
