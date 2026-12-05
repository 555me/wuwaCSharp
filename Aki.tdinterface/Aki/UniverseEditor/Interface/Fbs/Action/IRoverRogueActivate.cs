using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRoverRogueActivate : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoverRogueActivateType InteractType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoverRogueActivateType.Shop;
			}
			return (ERoverRogueActivateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoverRogueActivate GetRootAsIRoverRogueActivate(ByteBuffer _bb)
	{
		return GetRootAsIRoverRogueActivate(_bb, default);
	}

	public static IRoverRogueActivate GetRootAsIRoverRogueActivate(ByteBuffer _bb, IRoverRogueActivate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoverRogueActivate __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoverRogueActivate> CreateIRoverRogueActivate(FlatBufferBuilder builder, ERoverRogueActivateType InteractType = ERoverRogueActivateType.Shop)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddInteractType(builder, InteractType);
		return EndIRoverRogueActivate(builder);
	}

	public static void StartIRoverRogueActivate(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddInteractType(FlatBufferBuilder builder, ERoverRogueActivateType interactType)
	{
		builder.AddByte(0, (byte)interactType, (byte)0);
	}

	public static Offset<IRoverRogueActivate> EndIRoverRogueActivate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoverRogueActivate>(builder.EndTable());
	}

	public IRoverRogueActivateT UnPack()
	{
		IRoverRogueActivateT roverRogueActivateT = new IRoverRogueActivateT();
		UnPackTo(roverRogueActivateT);
		return roverRogueActivateT;
	}

	public void UnPackTo(IRoverRogueActivateT _o)
	{
		_o.InteractType = InteractType;
	}

	public static Offset<IRoverRogueActivate> Pack(FlatBufferBuilder builder, IRoverRogueActivateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoverRogueActivate(builder, _o.InteractType);
	}
}
