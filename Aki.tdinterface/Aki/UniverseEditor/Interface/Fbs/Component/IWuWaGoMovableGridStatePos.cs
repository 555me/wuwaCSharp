using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoMovableGridStatePos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityState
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

	public IVectorInfo? GridPos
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWuWaGoMovableGridStatePos GetRootAsIWuWaGoMovableGridStatePos(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoMovableGridStatePos(_bb, default);
	}

	public static IWuWaGoMovableGridStatePos GetRootAsIWuWaGoMovableGridStatePos(ByteBuffer _bb, IWuWaGoMovableGridStatePos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoMovableGridStatePos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IWuWaGoMovableGridStatePos> CreateIWuWaGoMovableGridStatePos(FlatBufferBuilder builder, StringOffset EntityStateOffset = default(StringOffset), Offset<IVectorInfo> GridPosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddGridPos(builder, GridPosOffset);
		AddEntityState(builder, EntityStateOffset);
		return EndIWuWaGoMovableGridStatePos(builder);
	}

	public static void StartIWuWaGoMovableGridStatePos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityState(FlatBufferBuilder builder, StringOffset entityStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateOffset.Value, 0);
	}

	public static void AddGridPos(FlatBufferBuilder builder, Offset<IVectorInfo> gridPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gridPosOffset.Value, 0);
	}

	public static Offset<IWuWaGoMovableGridStatePos> EndIWuWaGoMovableGridStatePos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoMovableGridStatePos>(builder.EndTable());
	}

	public IWuWaGoMovableGridStatePosT UnPack()
	{
		IWuWaGoMovableGridStatePosT wuWaGoMovableGridStatePosT = new IWuWaGoMovableGridStatePosT();
		UnPackTo(wuWaGoMovableGridStatePosT);
		return wuWaGoMovableGridStatePosT;
	}

	public void UnPackTo(IWuWaGoMovableGridStatePosT _o)
	{
		_o.EntityState = EntityState;
		_o.GridPos = (GridPos.HasValue ? GridPos.Value.UnPack() : null);
	}

	public static Offset<IWuWaGoMovableGridStatePos> Pack(FlatBufferBuilder builder, IWuWaGoMovableGridStatePosT _o)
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
		StringOffset entityStateOffset = ((_o.EntityState == null) ? default(StringOffset) : builder.CreateString(_o.EntityState));
		Offset<IVectorInfo> gridPosOffset = ((_o.GridPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.GridPos));
		return CreateIWuWaGoMovableGridStatePos(builder, entityStateOffset, gridPosOffset);
	}
}
