using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IToggleRideFlyingCarUiGameplayConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EToggleRideFlyingCarUiGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EToggleRideFlyingCarUiGameplayType.Enable;
			}
			return (EToggleRideFlyingCarUiGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IToggleRideFlyingCarUiGameplayConfig GetRootAsIToggleRideFlyingCarUiGameplayConfig(ByteBuffer _bb)
	{
		return GetRootAsIToggleRideFlyingCarUiGameplayConfig(_bb, default);
	}

	public static IToggleRideFlyingCarUiGameplayConfig GetRootAsIToggleRideFlyingCarUiGameplayConfig(ByteBuffer _bb, IToggleRideFlyingCarUiGameplayConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IToggleRideFlyingCarUiGameplayConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IToggleRideFlyingCarUiGameplayConfig> CreateIToggleRideFlyingCarUiGameplayConfig(FlatBufferBuilder builder, EToggleRideFlyingCarUiGameplayType Type = EToggleRideFlyingCarUiGameplayType.Enable)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIToggleRideFlyingCarUiGameplayConfig(builder);
	}

	public static void StartIToggleRideFlyingCarUiGameplayConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EToggleRideFlyingCarUiGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IToggleRideFlyingCarUiGameplayConfig> EndIToggleRideFlyingCarUiGameplayConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IToggleRideFlyingCarUiGameplayConfig>(builder.EndTable());
	}

	public IToggleRideFlyingCarUiGameplayConfigT UnPack()
	{
		IToggleRideFlyingCarUiGameplayConfigT toggleRideFlyingCarUiGameplayConfigT = new IToggleRideFlyingCarUiGameplayConfigT();
		UnPackTo(toggleRideFlyingCarUiGameplayConfigT);
		return toggleRideFlyingCarUiGameplayConfigT;
	}

	public void UnPackTo(IToggleRideFlyingCarUiGameplayConfigT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IToggleRideFlyingCarUiGameplayConfig> Pack(FlatBufferBuilder builder, IToggleRideFlyingCarUiGameplayConfigT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIToggleRideFlyingCarUiGameplayConfig(builder, _o.Type);
	}
}
