using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TOpenSystemBoardWithReturnUnion
{
	public TOpenSystemBoardWithReturn Type { get; set; }

	public object Value { get; set; }

	public TOpenSystemBoardWithReturnUnion()
	{
		Type = TOpenSystemBoardWithReturn.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOpenConfirmBox2WithReturnT AsIOpenConfirmBox2WithReturn()
	{
		return As<IOpenConfirmBox2WithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenConfirmBox2WithReturn(IOpenConfirmBox2WithReturnT _iopenconfirmbox2withreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenConfirmBox2WithReturn,
			Value = _iopenconfirmbox2withreturn
		};
	}

	public IOpenConfirmBoxWithReturnT AsIOpenConfirmBoxWithReturn()
	{
		return As<IOpenConfirmBoxWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenConfirmBoxWithReturn(IOpenConfirmBoxWithReturnT _iopenconfirmboxwithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenConfirmBoxWithReturn,
			Value = _iopenconfirmboxwithreturn
		};
	}

	public IOpenFishingItemDeliveryWithReturnT AsIOpenFishingItemDeliveryWithReturn()
	{
		return As<IOpenFishingItemDeliveryWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenFishingItemDeliveryWithReturn(IOpenFishingItemDeliveryWithReturnT _iopenfishingitemdeliverywithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenFishingItemDeliveryWithReturn,
			Value = _iopenfishingitemdeliverywithreturn
		};
	}

	public IOpenGiantDeliveryWithReturnT AsIOpenGiantDeliveryWithReturn()
	{
		return As<IOpenGiantDeliveryWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenGiantDeliveryWithReturn(IOpenGiantDeliveryWithReturnT _iopengiantdeliverywithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenGiantDeliveryWithReturn,
			Value = _iopengiantdeliverywithreturn
		};
	}

	public IOpenGreatSwordChallengeResultT AsIOpenGreatSwordChallengeResult()
	{
		return As<IOpenGreatSwordChallengeResultT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenGreatSwordChallengeResult(IOpenGreatSwordChallengeResultT _iopengreatswordchallengeresult)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenGreatSwordChallengeResult,
			Value = _iopengreatswordchallengeresult
		};
	}

	public IOpenInfrastructureItemDeliveryWithReturnT AsIOpenInfrastructureItemDeliveryWithReturn()
	{
		return As<IOpenInfrastructureItemDeliveryWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenInfrastructureItemDeliveryWithReturn(IOpenInfrastructureItemDeliveryWithReturnT _iopeninfrastructureitemdeliverywithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenInfrastructureItemDeliveryWithReturn,
			Value = _iopeninfrastructureitemdeliverywithreturn
		};
	}

	public IOpenMechaStuntTrackChallengeResultWithReturnT AsIOpenMechaStuntTrackChallengeResultWithReturn()
	{
		return As<IOpenMechaStuntTrackChallengeResultWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenMechaStuntTrackChallengeResultWithReturn(IOpenMechaStuntTrackChallengeResultWithReturnT _iopenmechastunttrackchallengeresultwithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenMechaStuntTrackChallengeResultWithReturn,
			Value = _iopenmechastunttrackchallengeresultwithreturn
		};
	}

	public IOpenMotorRaceChallengeResultWithReturnT AsIOpenMotorRaceChallengeResultWithReturn()
	{
		return As<IOpenMotorRaceChallengeResultWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenMotorRaceChallengeResultWithReturn(IOpenMotorRaceChallengeResultWithReturnT _iopenmotorracechallengeresultwithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenMotorRaceChallengeResultWithReturn,
			Value = _iopenmotorracechallengeresultwithreturn
		};
	}

	public IOpenSoaringChallengeResultWithReturnT AsIOpenSoaringChallengeResultWithReturn()
	{
		return As<IOpenSoaringChallengeResultWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenSoaringChallengeResultWithReturn(IOpenSoaringChallengeResultWithReturnT _iopensoaringchallengeresultwithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenSoaringChallengeResultWithReturn,
			Value = _iopensoaringchallengeresultwithreturn
		};
	}

	public IOpenVillageInfrDeliveryWithReturnT AsIOpenVillageInfrDeliveryWithReturn()
	{
		return As<IOpenVillageInfrDeliveryWithReturnT>();
	}

	public static TOpenSystemBoardWithReturnUnion FromIOpenVillageInfrDeliveryWithReturn(IOpenVillageInfrDeliveryWithReturnT _iopenvillageinfrdeliverywithreturn)
	{
		return new TOpenSystemBoardWithReturnUnion
		{
			Type = TOpenSystemBoardWithReturn.IOpenVillageInfrDeliveryWithReturn,
			Value = _iopenvillageinfrdeliverywithreturn
		};
	}

	public static int Pack(FlatBufferBuilder builder, TOpenSystemBoardWithReturnUnion _o)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TOpenSystemBoardWithReturn.IOpenConfirmBox2WithReturn => IOpenConfirmBox2WithReturn.Pack(builder, _o.AsIOpenConfirmBox2WithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenConfirmBoxWithReturn => IOpenConfirmBoxWithReturn.Pack(builder, _o.AsIOpenConfirmBoxWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenFishingItemDeliveryWithReturn => IOpenFishingItemDeliveryWithReturn.Pack(builder, _o.AsIOpenFishingItemDeliveryWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenGiantDeliveryWithReturn => IOpenGiantDeliveryWithReturn.Pack(builder, _o.AsIOpenGiantDeliveryWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenGreatSwordChallengeResult => IOpenGreatSwordChallengeResult.Pack(builder, _o.AsIOpenGreatSwordChallengeResult()).Value, 
			TOpenSystemBoardWithReturn.IOpenInfrastructureItemDeliveryWithReturn => IOpenInfrastructureItemDeliveryWithReturn.Pack(builder, _o.AsIOpenInfrastructureItemDeliveryWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenMechaStuntTrackChallengeResultWithReturn => IOpenMechaStuntTrackChallengeResultWithReturn.Pack(builder, _o.AsIOpenMechaStuntTrackChallengeResultWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenMotorRaceChallengeResultWithReturn => IOpenMotorRaceChallengeResultWithReturn.Pack(builder, _o.AsIOpenMotorRaceChallengeResultWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenSoaringChallengeResultWithReturn => IOpenSoaringChallengeResultWithReturn.Pack(builder, _o.AsIOpenSoaringChallengeResultWithReturn()).Value, 
			TOpenSystemBoardWithReturn.IOpenVillageInfrDeliveryWithReturn => IOpenVillageInfrDeliveryWithReturn.Pack(builder, _o.AsIOpenVillageInfrDeliveryWithReturn()).Value, 
			_ => 0, 
		};
	}
}
