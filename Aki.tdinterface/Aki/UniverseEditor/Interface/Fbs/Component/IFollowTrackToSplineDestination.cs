using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackToSplineDestination : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowTrackEndType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowTrackEndType.ToStart;
			}
			return (EFollowTrackEndType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ChangeSelfState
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

	public static IFollowTrackToSplineDestination GetRootAsIFollowTrackToSplineDestination(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackToSplineDestination(_bb, default);
	}

	public static IFollowTrackToSplineDestination GetRootAsIFollowTrackToSplineDestination(ByteBuffer _bb, IFollowTrackToSplineDestination obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackToSplineDestination __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetChangeSelfStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetChangeSelfStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IFollowTrackToSplineDestination> CreateIFollowTrackToSplineDestination(FlatBufferBuilder builder, EFollowTrackEndType Type = EFollowTrackEndType.ToStart, StringOffset ChangeSelfStateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddChangeSelfState(builder, ChangeSelfStateOffset);
		AddType(builder, Type);
		return EndIFollowTrackToSplineDestination(builder);
	}

	public static void StartIFollowTrackToSplineDestination(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowTrackEndType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddChangeSelfState(FlatBufferBuilder builder, StringOffset changeSelfStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, changeSelfStateOffset.Value, 0);
	}

	public static Offset<IFollowTrackToSplineDestination> EndIFollowTrackToSplineDestination(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowTrackToSplineDestination>(builder.EndTable());
	}

	public IFollowTrackToSplineDestinationT UnPack()
	{
		IFollowTrackToSplineDestinationT followTrackToSplineDestinationT = new IFollowTrackToSplineDestinationT();
		UnPackTo(followTrackToSplineDestinationT);
		return followTrackToSplineDestinationT;
	}

	public void UnPackTo(IFollowTrackToSplineDestinationT _o)
	{
		_o.Type = Type;
		_o.ChangeSelfState = ChangeSelfState;
	}

	public static Offset<IFollowTrackToSplineDestination> Pack(FlatBufferBuilder builder, IFollowTrackToSplineDestinationT _o)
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
		StringOffset changeSelfStateOffset = ((_o.ChangeSelfState == null) ? default(StringOffset) : builder.CreateString(_o.ChangeSelfState));
		return CreateIFollowTrackToSplineDestination(builder, _o.Type, changeSelfStateOffset);
	}
}
