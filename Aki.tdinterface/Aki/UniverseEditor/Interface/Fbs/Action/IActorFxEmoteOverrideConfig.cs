using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorFxEmoteOverrideConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SocketName
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? RelativePosition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RelativeRotation
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Scale
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IActorFxEmoteOverrideConfig GetRootAsIActorFxEmoteOverrideConfig(ByteBuffer _bb)
	{
		return GetRootAsIActorFxEmoteOverrideConfig(_bb, default);
	}

	public static IActorFxEmoteOverrideConfig GetRootAsIActorFxEmoteOverrideConfig(ByteBuffer _bb, IActorFxEmoteOverrideConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorFxEmoteOverrideConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSocketNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSocketNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IActorFxEmoteOverrideConfig> CreateIActorFxEmoteOverrideConfig(FlatBufferBuilder builder, StringOffset SocketNameOffset = default(StringOffset), Offset<IVectorInfo> RelativePositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RelativeRotationOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ScaleOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddScale(builder, ScaleOffset);
		AddRelativeRotation(builder, RelativeRotationOffset);
		AddRelativePosition(builder, RelativePositionOffset);
		AddSocketName(builder, SocketNameOffset);
		return EndIActorFxEmoteOverrideConfig(builder);
	}

	public static void StartIActorFxEmoteOverrideConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddSocketName(FlatBufferBuilder builder, StringOffset socketNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, socketNameOffset.Value, 0);
	}

	public static void AddRelativePosition(FlatBufferBuilder builder, Offset<IVectorInfo> relativePositionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, relativePositionOffset.Value, 0);
	}

	public static void AddRelativeRotation(FlatBufferBuilder builder, Offset<IVectorInfo> relativeRotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, relativeRotationOffset.Value, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, Offset<IVectorInfo> scaleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, scaleOffset.Value, 0);
	}

	public static Offset<IActorFxEmoteOverrideConfig> EndIActorFxEmoteOverrideConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorFxEmoteOverrideConfig>(builder.EndTable());
	}

	public IActorFxEmoteOverrideConfigT UnPack()
	{
		IActorFxEmoteOverrideConfigT actorFxEmoteOverrideConfigT = new IActorFxEmoteOverrideConfigT();
		UnPackTo(actorFxEmoteOverrideConfigT);
		return actorFxEmoteOverrideConfigT;
	}

	public void UnPackTo(IActorFxEmoteOverrideConfigT _o)
	{
		_o.SocketName = SocketName;
		_o.RelativePosition = (RelativePosition.HasValue ? RelativePosition.Value.UnPack() : null);
		_o.RelativeRotation = (RelativeRotation.HasValue ? RelativeRotation.Value.UnPack() : null);
		_o.Scale = (Scale.HasValue ? Scale.Value.UnPack() : null);
	}

	public static Offset<IActorFxEmoteOverrideConfig> Pack(FlatBufferBuilder builder, IActorFxEmoteOverrideConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset socketNameOffset = ((_o.SocketName == null) ? default(StringOffset) : builder.CreateString(_o.SocketName));
		Offset<IVectorInfo> relativePositionOffset = ((_o.RelativePosition == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativePosition));
		Offset<IVectorInfo> relativeRotationOffset = ((_o.RelativeRotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativeRotation));
		Offset<IVectorInfo> scaleOffset = ((_o.Scale == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Scale));
		return CreateIActorFxEmoteOverrideConfig(builder, socketNameOffset, relativePositionOffset, relativeRotationOffset, scaleOffset);
	}
}
