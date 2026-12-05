using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgressTarget : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyActorMaterialParamBySplineProgressTarget GetRootAsIModifyActorMaterialParamBySplineProgressTarget(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgressTarget(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgressTarget GetRootAsIModifyActorMaterialParamBySplineProgressTarget(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgressTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgressTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressTarget> CreateIModifyActorMaterialParamBySplineProgressTarget(FlatBufferBuilder builder, ECommonTargetType Type = ECommonTargetType.Player)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIModifyActorMaterialParamBySplineProgressTarget(builder);
	}

	public static void StartIModifyActorMaterialParamBySplineProgressTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECommonTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressTarget> EndIModifyActorMaterialParamBySplineProgressTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyActorMaterialParamBySplineProgressTarget>(builder.EndTable());
	}

	public IModifyActorMaterialParamBySplineProgressTargetT UnPack()
	{
		IModifyActorMaterialParamBySplineProgressTargetT modifyActorMaterialParamBySplineProgressTargetT = new IModifyActorMaterialParamBySplineProgressTargetT();
		UnPackTo(modifyActorMaterialParamBySplineProgressTargetT);
		return modifyActorMaterialParamBySplineProgressTargetT;
	}

	public void UnPackTo(IModifyActorMaterialParamBySplineProgressTargetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressTarget> Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressTargetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIModifyActorMaterialParamBySplineProgressTarget(builder, _o.Type);
	}
}
