using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupFinishDestroy : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupFinishConfig Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupFinishConfig.Silence;
			}
			return (EGroupFinishConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEntityState? SwitchSpecifiedStatus
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGroupFinishDestroy GetRootAsIGroupFinishDestroy(ByteBuffer _bb)
	{
		return GetRootAsIGroupFinishDestroy(_bb, default);
	}

	public static IGroupFinishDestroy GetRootAsIGroupFinishDestroy(ByteBuffer _bb, IGroupFinishDestroy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupFinishDestroy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupFinishDestroy> CreateIGroupFinishDestroy(FlatBufferBuilder builder, EGroupFinishConfig Type = EGroupFinishConfig.Silence, Offset<IEntityState> SwitchSpecifiedStatusOffset = default(Offset<IEntityState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSwitchSpecifiedStatus(builder, SwitchSpecifiedStatusOffset);
		AddType(builder, Type);
		return EndIGroupFinishDestroy(builder);
	}

	public static void StartIGroupFinishDestroy(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupFinishConfig type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSwitchSpecifiedStatus(FlatBufferBuilder builder, Offset<IEntityState> switchSpecifiedStatusOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, switchSpecifiedStatusOffset.Value, 0);
	}

	public static Offset<IGroupFinishDestroy> EndIGroupFinishDestroy(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupFinishDestroy>(builder.EndTable());
	}

	public IGroupFinishDestroyT UnPack()
	{
		IGroupFinishDestroyT groupFinishDestroyT = new IGroupFinishDestroyT();
		UnPackTo(groupFinishDestroyT);
		return groupFinishDestroyT;
	}

	public void UnPackTo(IGroupFinishDestroyT _o)
	{
		_o.Type = Type;
		_o.SwitchSpecifiedStatus = (SwitchSpecifiedStatus.HasValue ? SwitchSpecifiedStatus.Value.UnPack() : null);
	}

	public static Offset<IGroupFinishDestroy> Pack(FlatBufferBuilder builder, IGroupFinishDestroyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEntityState> switchSpecifiedStatusOffset = ((_o.SwitchSpecifiedStatus == null) ? default(Offset<IEntityState>) : IEntityState.Pack(builder, _o.SwitchSpecifiedStatus));
		return CreateIGroupFinishDestroy(builder, _o.Type, switchSpecifiedStatusOffset);
	}
}
