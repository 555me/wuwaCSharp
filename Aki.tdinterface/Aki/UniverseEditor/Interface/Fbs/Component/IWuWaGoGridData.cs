using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoGridData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGridShape GridShape
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGridShape.Vertical;
			}
			return (EGridShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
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

	public IVectorInfo? Rotation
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

	public IWuWaGoGridLinkData? GridLinkData
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IWuWaGoGridLinkData).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public IVectorInfo? AttachedGridCenter
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IWuWaGoGridData GetRootAsIWuWaGoGridData(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoGridData(_bb, default);
	}

	public static IWuWaGoGridData GetRootAsIWuWaGoGridData(ByteBuffer _bb, IWuWaGoGridData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoGridData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoGridData> CreateIWuWaGoGridData(FlatBufferBuilder builder, EGridShape GridShape = EGridShape.Vertical, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), IWuWaGoGridLinkDataT GridLinkData = null, Offset<IVectorInfo> AttachedGridCenterOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddAttachedGridCenter(builder, AttachedGridCenterOffset);
		AddGridLinkData(builder, IWuWaGoGridLinkData.Pack(builder, GridLinkData));
		AddRotation(builder, RotationOffset);
		AddPosition(builder, PositionOffset);
		AddGridShape(builder, GridShape);
		return EndIWuWaGoGridData(builder);
	}

	public static void StartIWuWaGoGridData(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddGridShape(FlatBufferBuilder builder, EGridShape gridShape)
	{
		builder.AddByte(0, (byte)gridShape, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotationOffset.Value, 0);
	}

	public static void AddGridLinkData(FlatBufferBuilder builder, Offset<IWuWaGoGridLinkData> gridLinkDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(3, gridLinkDataOffset.Value, 0);
	}

	public static void AddAttachedGridCenter(FlatBufferBuilder builder, Offset<IVectorInfo> attachedGridCenterOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, attachedGridCenterOffset.Value, 0);
	}

	public static Offset<IWuWaGoGridData> EndIWuWaGoGridData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoGridData>(builder.EndTable());
	}

	public IWuWaGoGridDataT UnPack()
	{
		IWuWaGoGridDataT wuWaGoGridDataT = new IWuWaGoGridDataT();
		UnPackTo(wuWaGoGridDataT);
		return wuWaGoGridDataT;
	}

	public void UnPackTo(IWuWaGoGridDataT _o)
	{
		_o.GridShape = GridShape;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.GridLinkData = (GridLinkData.HasValue ? GridLinkData.Value.UnPack() : null);
		_o.AttachedGridCenter = (AttachedGridCenter.HasValue ? AttachedGridCenter.Value.UnPack() : null);
	}

	public static Offset<IWuWaGoGridData> Pack(FlatBufferBuilder builder, IWuWaGoGridDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		Offset<IVectorInfo> attachedGridCenterOffset = ((_o.AttachedGridCenter == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.AttachedGridCenter));
		return CreateIWuWaGoGridData(builder, _o.GridShape, positionOffset, rotationOffset, _o.GridLinkData, attachedGridCenterOffset);
	}
}
