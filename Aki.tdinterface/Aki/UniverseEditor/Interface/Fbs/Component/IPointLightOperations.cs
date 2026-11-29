using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointLightOperations : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IEntityMatch? Match
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SwitchToTargetState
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

	public static IPointLightOperations GetRootAsIPointLightOperations(ByteBuffer _bb)
	{
		return GetRootAsIPointLightOperations(_bb, default);
	}

	public static IPointLightOperations GetRootAsIPointLightOperations(ByteBuffer _bb, IPointLightOperations obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointLightOperations __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSwitchToTargetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSwitchToTargetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPointLightOperations> CreateIPointLightOperations(FlatBufferBuilder builder, Offset<IEntityMatch> MatchOffset = default(Offset<IEntityMatch>), StringOffset SwitchToTargetStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSwitchToTargetState(builder, SwitchToTargetStateOffset);
		AddMatch(builder, MatchOffset);
		return EndIPointLightOperations(builder);
	}

	public static void StartIPointLightOperations(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMatch(FlatBufferBuilder builder, Offset<IEntityMatch> matchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, matchOffset.Value, 0);
	}

	public static void AddSwitchToTargetState(FlatBufferBuilder builder, StringOffset switchToTargetStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, switchToTargetStateOffset.Value, 0);
	}

	public static Offset<IPointLightOperations> EndIPointLightOperations(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointLightOperations>(builder.EndTable());
	}

	public IPointLightOperationsT UnPack()
	{
		IPointLightOperationsT pointLightOperationsT = new IPointLightOperationsT();
		UnPackTo(pointLightOperationsT);
		return pointLightOperationsT;
	}

	public void UnPackTo(IPointLightOperationsT _o)
	{
		_o.Match = (Match.HasValue ? Match.Value.UnPack() : null);
		_o.SwitchToTargetState = SwitchToTargetState;
	}

	public static Offset<IPointLightOperations> Pack(FlatBufferBuilder builder, IPointLightOperationsT _o)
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
		Offset<IEntityMatch> matchOffset = ((_o.Match == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.Match));
		StringOffset switchToTargetStateOffset = ((_o.SwitchToTargetState == null) ? default(StringOffset) : builder.CreateString(_o.SwitchToTargetState));
		return CreateIPointLightOperations(builder, matchOffset, switchToTargetStateOffset);
	}
}
