using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRestorePlayerCameraAdjustment : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IResetFocusConfig? ResetFocus
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IResetFocusConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SubScreenKey
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRestorePlayerCameraAdjustment GetRootAsIRestorePlayerCameraAdjustment(ByteBuffer _bb)
	{
		return GetRootAsIRestorePlayerCameraAdjustment(_bb, default);
	}

	public static IRestorePlayerCameraAdjustment GetRootAsIRestorePlayerCameraAdjustment(ByteBuffer _bb, IRestorePlayerCameraAdjustment obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRestorePlayerCameraAdjustment __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSubScreenKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSubScreenKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IRestorePlayerCameraAdjustment> CreateIRestorePlayerCameraAdjustment(FlatBufferBuilder builder, Offset<IResetFocusConfig> ResetFocusOffset = default(Offset<IResetFocusConfig>), StringOffset SubScreenKeyOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSubScreenKey(builder, SubScreenKeyOffset);
		AddResetFocus(builder, ResetFocusOffset);
		return EndIRestorePlayerCameraAdjustment(builder);
	}

	public static void StartIRestorePlayerCameraAdjustment(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddResetFocus(FlatBufferBuilder builder, Offset<IResetFocusConfig> resetFocusOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, resetFocusOffset.Value, 0);
	}

	public static void AddSubScreenKey(FlatBufferBuilder builder, StringOffset subScreenKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, subScreenKeyOffset.Value, 0);
	}

	public static Offset<IRestorePlayerCameraAdjustment> EndIRestorePlayerCameraAdjustment(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRestorePlayerCameraAdjustment>(builder.EndTable());
	}

	public IRestorePlayerCameraAdjustmentT UnPack()
	{
		IRestorePlayerCameraAdjustmentT restorePlayerCameraAdjustmentT = new IRestorePlayerCameraAdjustmentT();
		UnPackTo(restorePlayerCameraAdjustmentT);
		return restorePlayerCameraAdjustmentT;
	}

	public void UnPackTo(IRestorePlayerCameraAdjustmentT _o)
	{
		_o.ResetFocus = (ResetFocus.HasValue ? ResetFocus.Value.UnPack() : null);
		_o.SubScreenKey = SubScreenKey;
	}

	public static Offset<IRestorePlayerCameraAdjustment> Pack(FlatBufferBuilder builder, IRestorePlayerCameraAdjustmentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IResetFocusConfig> resetFocusOffset = ((_o.ResetFocus == null) ? default(Offset<IResetFocusConfig>) : IResetFocusConfig.Pack(builder, _o.ResetFocus));
		StringOffset subScreenKeyOffset = ((_o.SubScreenKey == null) ? default(StringOffset) : builder.CreateString(_o.SubScreenKey));
		return CreateIRestorePlayerCameraAdjustment(builder, resetFocusOffset, subScreenKeyOffset);
	}
}
