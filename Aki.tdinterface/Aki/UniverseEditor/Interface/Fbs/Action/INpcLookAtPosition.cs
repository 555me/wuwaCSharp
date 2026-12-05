using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLookAtPosition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECommonTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECommonTargetType.Player;
			}
			return (ECommonTargetType)__p.bb.Get(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcLookAtPosition GetRootAsINpcLookAtPosition(ByteBuffer _bb)
	{
		return GetRootAsINpcLookAtPosition(_bb, default);
	}

	public static INpcLookAtPosition GetRootAsINpcLookAtPosition(ByteBuffer _bb, INpcLookAtPosition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLookAtPosition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INpcLookAtPosition> CreateINpcLookAtPosition(FlatBufferBuilder builder, ECommonTargetType Type = ECommonTargetType.Player, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPosition(builder, PositionOffset);
		AddType(builder, Type);
		return EndINpcLookAtPosition(builder);
	}

	public static void StartINpcLookAtPosition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static Offset<INpcLookAtPosition> EndINpcLookAtPosition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcLookAtPosition>(builder.EndTable());
	}

	public INpcLookAtPositionT UnPack()
	{
		INpcLookAtPositionT npcLookAtPositionT = new INpcLookAtPositionT();
		UnPackTo(npcLookAtPositionT);
		return npcLookAtPositionT;
	}

	public void UnPackTo(INpcLookAtPositionT _o)
	{
		_o.Type = Type;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
	}

	public static Offset<INpcLookAtPosition> Pack(FlatBufferBuilder builder, INpcLookAtPositionT _o)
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
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		return CreateINpcLookAtPosition(builder, _o.Type, positionOffset);
	}
}
