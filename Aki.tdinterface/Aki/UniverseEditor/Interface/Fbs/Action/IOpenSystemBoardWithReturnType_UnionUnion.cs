using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenSystemBoardWithReturnType_UnionUnion
{
	public IOpenSystemBoardWithReturnType_Union Type { get; set; }

	public object Value { get; set; }

	public IOpenSystemBoardWithReturnType_UnionUnion()
	{
		Type = IOpenSystemBoardWithReturnType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOpenSystemBoardWithReturnTypeT AsIOpenSystemBoardWithReturnType()
	{
		return As<IOpenSystemBoardWithReturnTypeT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenSystemBoardWithReturnType(IOpenSystemBoardWithReturnTypeT _iopensystemboardwithreturntype)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenSystemBoardWithReturnType,
			Value = _iopensystemboardwithreturntype
		};
	}

	public IOpenConfirmBoxWithReturnT AsIOpenConfirmBoxWithReturn()
	{
		return As<IOpenConfirmBoxWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenConfirmBoxWithReturn(IOpenConfirmBoxWithReturnT _iopenconfirmboxwithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenConfirmBoxWithReturn,
			Value = _iopenconfirmboxwithreturn
		};
	}

	public IOpenConfirmBox2WithReturnT AsIOpenConfirmBox2WithReturn()
	{
		return As<IOpenConfirmBox2WithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenConfirmBox2WithReturn(IOpenConfirmBox2WithReturnT _iopenconfirmbox2withreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenConfirmBox2WithReturn,
			Value = _iopenconfirmbox2withreturn
		};
	}

	public IOpenSoaringChallengeResultWithReturnT AsIOpenSoaringChallengeResultWithReturn()
	{
		return As<IOpenSoaringChallengeResultWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenSoaringChallengeResultWithReturn(IOpenSoaringChallengeResultWithReturnT _iopensoaringchallengeresultwithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenSoaringChallengeResultWithReturn,
			Value = _iopensoaringchallengeresultwithreturn
		};
	}

	public IOpenMotorRaceChallengeResultWithReturnT AsIOpenMotorRaceChallengeResultWithReturn()
	{
		return As<IOpenMotorRaceChallengeResultWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenMotorRaceChallengeResultWithReturn(IOpenMotorRaceChallengeResultWithReturnT _iopenmotorracechallengeresultwithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenMotorRaceChallengeResultWithReturn,
			Value = _iopenmotorracechallengeresultwithreturn
		};
	}

	public IOpenMechaStuntTrackChallengeResultWithReturnT AsIOpenMechaStuntTrackChallengeResultWithReturn()
	{
		return As<IOpenMechaStuntTrackChallengeResultWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenMechaStuntTrackChallengeResultWithReturn(IOpenMechaStuntTrackChallengeResultWithReturnT _iopenmechastunttrackchallengeresultwithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenMechaStuntTrackChallengeResultWithReturn,
			Value = _iopenmechastunttrackchallengeresultwithreturn
		};
	}

	public IOpenFishingItemDeliveryWithReturnT AsIOpenFishingItemDeliveryWithReturn()
	{
		return As<IOpenFishingItemDeliveryWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenFishingItemDeliveryWithReturn(IOpenFishingItemDeliveryWithReturnT _iopenfishingitemdeliverywithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenFishingItemDeliveryWithReturn,
			Value = _iopenfishingitemdeliverywithreturn
		};
	}

	public IOpenInfrastructureItemDeliveryWithReturnT AsIOpenInfrastructureItemDeliveryWithReturn()
	{
		return As<IOpenInfrastructureItemDeliveryWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenInfrastructureItemDeliveryWithReturn(IOpenInfrastructureItemDeliveryWithReturnT _iopeninfrastructureitemdeliverywithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenInfrastructureItemDeliveryWithReturn,
			Value = _iopeninfrastructureitemdeliverywithreturn
		};
	}

	public IOpenVillageInfrDeliveryWithReturnT AsIOpenVillageInfrDeliveryWithReturn()
	{
		return As<IOpenVillageInfrDeliveryWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenVillageInfrDeliveryWithReturn(IOpenVillageInfrDeliveryWithReturnT _iopenvillageinfrdeliverywithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenVillageInfrDeliveryWithReturn,
			Value = _iopenvillageinfrdeliverywithreturn
		};
	}

	public IOpenGreatSwordChallengeResultT AsIOpenGreatSwordChallengeResult()
	{
		return As<IOpenGreatSwordChallengeResultT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenGreatSwordChallengeResult(IOpenGreatSwordChallengeResultT _iopengreatswordchallengeresult)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenGreatSwordChallengeResult,
			Value = _iopengreatswordchallengeresult
		};
	}

	public IOpenGiantDeliveryWithReturnT AsIOpenGiantDeliveryWithReturn()
	{
		return As<IOpenGiantDeliveryWithReturnT>();
	}

	public static IOpenSystemBoardWithReturnType_UnionUnion FromIOpenGiantDeliveryWithReturn(IOpenGiantDeliveryWithReturnT _iopengiantdeliverywithreturn)
	{
		return new IOpenSystemBoardWithReturnType_UnionUnion
		{
			Type = IOpenSystemBoardWithReturnType_Union.IOpenGiantDeliveryWithReturn,
			Value = _iopengiantdeliverywithreturn
		};
	}

	public static int Pack(FlatBufferBuilder builder, IOpenSystemBoardWithReturnType_UnionUnion _o)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IOpenSystemBoardWithReturnType_Union.IOpenSystemBoardWithReturnType => IOpenSystemBoardWithReturnType.Pack(builder, _o.AsIOpenSystemBoardWithReturnType()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenConfirmBoxWithReturn => IOpenConfirmBoxWithReturn.Pack(builder, _o.AsIOpenConfirmBoxWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenConfirmBox2WithReturn => IOpenConfirmBox2WithReturn.Pack(builder, _o.AsIOpenConfirmBox2WithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenSoaringChallengeResultWithReturn => IOpenSoaringChallengeResultWithReturn.Pack(builder, _o.AsIOpenSoaringChallengeResultWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenMotorRaceChallengeResultWithReturn => IOpenMotorRaceChallengeResultWithReturn.Pack(builder, _o.AsIOpenMotorRaceChallengeResultWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenMechaStuntTrackChallengeResultWithReturn => IOpenMechaStuntTrackChallengeResultWithReturn.Pack(builder, _o.AsIOpenMechaStuntTrackChallengeResultWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenFishingItemDeliveryWithReturn => IOpenFishingItemDeliveryWithReturn.Pack(builder, _o.AsIOpenFishingItemDeliveryWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenInfrastructureItemDeliveryWithReturn => IOpenInfrastructureItemDeliveryWithReturn.Pack(builder, _o.AsIOpenInfrastructureItemDeliveryWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenVillageInfrDeliveryWithReturn => IOpenVillageInfrDeliveryWithReturn.Pack(builder, _o.AsIOpenVillageInfrDeliveryWithReturn()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenGreatSwordChallengeResult => IOpenGreatSwordChallengeResult.Pack(builder, _o.AsIOpenGreatSwordChallengeResult()).Value, 
			IOpenSystemBoardWithReturnType_Union.IOpenGiantDeliveryWithReturn => IOpenGiantDeliveryWithReturn.Pack(builder, _o.AsIOpenGiantDeliveryWithReturn()).Value, 
			_ => 0, 
		};
	}
}
