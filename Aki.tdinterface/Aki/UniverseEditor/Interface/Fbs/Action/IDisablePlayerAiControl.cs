using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDisablePlayerAiControl : IFlatbufferObject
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

	public static IDisablePlayerAiControl GetRootAsIDisablePlayerAiControl(ByteBuffer _bb)
	{
		return GetRootAsIDisablePlayerAiControl(_bb, default);
	}

	public static IDisablePlayerAiControl GetRootAsIDisablePlayerAiControl(ByteBuffer _bb, IDisablePlayerAiControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDisablePlayerAiControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDisablePlayerAiControl> CreateIDisablePlayerAiControl(FlatBufferBuilder builder, EPlayerAiControlType Type = EPlayerAiControlType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIDisablePlayerAiControl(builder);
	}

	public static void StartIDisablePlayerAiControl(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayerAiControlType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IDisablePlayerAiControl> EndIDisablePlayerAiControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDisablePlayerAiControl>(builder.EndTable());
	}

	public IDisablePlayerAiControlT UnPack()
	{
		IDisablePlayerAiControlT disablePlayerAiControlT = new IDisablePlayerAiControlT();
		UnPackTo(disablePlayerAiControlT);
		return disablePlayerAiControlT;
	}

	public void UnPackTo(IDisablePlayerAiControlT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IDisablePlayerAiControl> Pack(FlatBufferBuilder builder, IDisablePlayerAiControlT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDisablePlayerAiControl(builder, _o.Type);
	}
}
