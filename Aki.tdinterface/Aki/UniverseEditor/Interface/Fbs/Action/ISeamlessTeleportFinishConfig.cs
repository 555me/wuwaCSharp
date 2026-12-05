using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeamlessTeleportFinishConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsNotStopScreenEffect
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EffectExtraState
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

	public static ISeamlessTeleportFinishConfig GetRootAsISeamlessTeleportFinishConfig(ByteBuffer _bb)
	{
		return GetRootAsISeamlessTeleportFinishConfig(_bb, default);
	}

	public static ISeamlessTeleportFinishConfig GetRootAsISeamlessTeleportFinishConfig(ByteBuffer _bb, ISeamlessTeleportFinishConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeamlessTeleportFinishConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISeamlessTeleportFinishConfig> CreateISeamlessTeleportFinishConfig(FlatBufferBuilder builder, bool IsNotStopScreenEffect = false, int EffectExtraState = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEffectExtraState(builder, EffectExtraState);
		AddNullMask(builder, NullMask);
		AddIsNotStopScreenEffect(builder, IsNotStopScreenEffect);
		return EndISeamlessTeleportFinishConfig(builder);
	}

	public static void StartISeamlessTeleportFinishConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsNotStopScreenEffect(FlatBufferBuilder builder, bool isNotStopScreenEffect)
	{
		builder.AddBool(0, isNotStopScreenEffect, false);
	}

	public static void AddEffectExtraState(FlatBufferBuilder builder, int effectExtraState)
	{
		builder.AddInt(1, effectExtraState, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISeamlessTeleportFinishConfig> EndISeamlessTeleportFinishConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeamlessTeleportFinishConfig>(builder.EndTable());
	}

	public ISeamlessTeleportFinishConfigT UnPack()
	{
		ISeamlessTeleportFinishConfigT seamlessTeleportFinishConfigT = new ISeamlessTeleportFinishConfigT();
		UnPackTo(seamlessTeleportFinishConfigT);
		return seamlessTeleportFinishConfigT;
	}

	public void UnPackTo(ISeamlessTeleportFinishConfigT _o)
	{
		_o.IsNotStopScreenEffect = IsNotStopScreenEffect;
		_o.EffectExtraState = EffectExtraState;
		_o.NullMask = NullMask;
	}

	public static Offset<ISeamlessTeleportFinishConfig> Pack(FlatBufferBuilder builder, ISeamlessTeleportFinishConfigT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISeamlessTeleportFinishConfig(builder, _o.IsNotStopScreenEffect, _o.EffectExtraState, _o.NullMask);
	}
}
