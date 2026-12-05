using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerAiControlBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayerAiControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayerAiControlType.Enable;
			}
			return (EPlayerAiControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerAiControlBase GetRootAsIPlayerAiControlBase(ByteBuffer _bb)
	{
		return GetRootAsIPlayerAiControlBase(_bb, default);
	}

	public static IPlayerAiControlBase GetRootAsIPlayerAiControlBase(ByteBuffer _bb, IPlayerAiControlBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerAiControlBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerAiControlBase> CreateIPlayerAiControlBase(FlatBufferBuilder builder, EPlayerAiControlType Type = EPlayerAiControlType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPlayerAiControlBase(builder);
	}

	public static void StartIPlayerAiControlBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAiControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPlayerAiControlBase> EndIPlayerAiControlBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerAiControlBase>(builder.EndTable());
	}

	public IPlayerAiControlBaseT UnPack()
	{
		IPlayerAiControlBaseT playerAiControlBaseT = new IPlayerAiControlBaseT();
		UnPackTo(playerAiControlBaseT);
		return playerAiControlBaseT;
	}

	public void UnPackTo(IPlayerAiControlBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPlayerAiControlBase> Pack(FlatBufferBuilder builder, IPlayerAiControlBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayerAiControlBase(builder, _o.Type);
	}
}
