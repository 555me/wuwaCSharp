using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IResetPlayerFocusToDefaultDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EResetPlayerFocusType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EResetPlayerFocusType.ResetToDefaultDirection;
			}
			return (EResetPlayerFocusType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IResetPlayerFocusToDefaultDirection GetRootAsIResetPlayerFocusToDefaultDirection(ByteBuffer _bb)
	{
		return GetRootAsIResetPlayerFocusToDefaultDirection(_bb, default);
	}

	public static IResetPlayerFocusToDefaultDirection GetRootAsIResetPlayerFocusToDefaultDirection(ByteBuffer _bb, IResetPlayerFocusToDefaultDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResetPlayerFocusToDefaultDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IResetPlayerFocusToDefaultDirection> CreateIResetPlayerFocusToDefaultDirection(FlatBufferBuilder builder, EResetPlayerFocusType Type = EResetPlayerFocusType.ResetToDefaultDirection)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIResetPlayerFocusToDefaultDirection(builder);
	}

	public static void StartIResetPlayerFocusToDefaultDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EResetPlayerFocusType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IResetPlayerFocusToDefaultDirection> EndIResetPlayerFocusToDefaultDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResetPlayerFocusToDefaultDirection>(builder.EndTable());
	}

	public IResetPlayerFocusToDefaultDirectionT UnPack()
	{
		IResetPlayerFocusToDefaultDirectionT resetPlayerFocusToDefaultDirectionT = new IResetPlayerFocusToDefaultDirectionT();
		UnPackTo(resetPlayerFocusToDefaultDirectionT);
		return resetPlayerFocusToDefaultDirectionT;
	}

	public void UnPackTo(IResetPlayerFocusToDefaultDirectionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IResetPlayerFocusToDefaultDirection> Pack(FlatBufferBuilder builder, IResetPlayerFocusToDefaultDirectionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIResetPlayerFocusToDefaultDirection(builder, _o.Type);
	}
}
