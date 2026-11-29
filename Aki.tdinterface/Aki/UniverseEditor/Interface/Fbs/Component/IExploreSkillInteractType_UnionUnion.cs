using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IExploreSkillInteractType_UnionUnion
{
	public IExploreSkillInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public IExploreSkillInteractType_UnionUnion()
	{
		Type = IExploreSkillInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IExploreSkillInteractTypeT AsIExploreSkillInteractType()
	{
		return As<IExploreSkillInteractTypeT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillInteractType(IExploreSkillInteractTypeT _iexploreskillinteracttype)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillInteractType,
			Value = _iexploreskillinteracttype
		};
	}

	public IExploreSkillPullGiantT AsIExploreSkillPullGiant()
	{
		return As<IExploreSkillPullGiantT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillPullGiant(IExploreSkillPullGiantT _iexploreskillpullgiant)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillPullGiant,
			Value = _iexploreskillpullgiant
		};
	}

	public IExploreSkillStatueInteractPointT AsIExploreSkillStatueInteractPoint()
	{
		return As<IExploreSkillStatueInteractPointT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillStatueInteractPoint(IExploreSkillStatueInteractPointT _iexploreskillstatueinteractpoint)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillStatueInteractPoint,
			Value = _iexploreskillstatueinteractpoint
		};
	}

	public IExploreSkillPullStatueT AsIExploreSkillPullStatue()
	{
		return As<IExploreSkillPullStatueT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillPullStatue(IExploreSkillPullStatueT _iexploreskillpullstatue)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillPullStatue,
			Value = _iexploreskillpullstatue
		};
	}

	public IExploreSkillRagDollCrushingRockT AsIExploreSkillRagDollCrushingRock()
	{
		return As<IExploreSkillRagDollCrushingRockT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillRagDollCrushingRock(IExploreSkillRagDollCrushingRockT _iexploreskillragdollcrushingrock)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillRagDollCrushingRock,
			Value = _iexploreskillragdollcrushingrock
		};
	}

	public IExploreSkillRagDollDestroySolidRockT AsIExploreSkillRagDollDestroySolidRock()
	{
		return As<IExploreSkillRagDollDestroySolidRockT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillRagDollDestroySolidRock(IExploreSkillRagDollDestroySolidRockT _iexploreskillragdolldestroysolidrock)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillRagDollDestroySolidRock,
			Value = _iexploreskillragdolldestroysolidrock
		};
	}

	public IExploreSkillLonelyDollPollutantT AsIExploreSkillLonelyDollPollutant()
	{
		return As<IExploreSkillLonelyDollPollutantT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillLonelyDollPollutant(IExploreSkillLonelyDollPollutantT _iexploreskilllonelydollpollutant)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillLonelyDollPollutant,
			Value = _iexploreskilllonelydollpollutant
		};
	}

	public IExploreSkillQuantumDiffusionT AsIExploreSkillQuantumDiffusion()
	{
		return As<IExploreSkillQuantumDiffusionT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillQuantumDiffusion(IExploreSkillQuantumDiffusionT _iexploreskillquantumdiffusion)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillQuantumDiffusion,
			Value = _iexploreskillquantumdiffusion
		};
	}

	public IExploreSkillCustomT AsIExploreSkillCustom()
	{
		return As<IExploreSkillCustomT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillCustom(IExploreSkillCustomT _iexploreskillcustom)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillCustom,
			Value = _iexploreskillcustom
		};
	}

	public IExploreSkillMechascoutDragT AsIExploreSkillMechascoutDrag()
	{
		return As<IExploreSkillMechascoutDragT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillMechascoutDrag(IExploreSkillMechascoutDragT _iexploreskillmechascoutdrag)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillMechascoutDrag,
			Value = _iexploreskillmechascoutdrag
		};
	}

	public IExploreSkillArrowInteractPointT AsIExploreSkillArrowInteractPoint()
	{
		return As<IExploreSkillArrowInteractPointT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillArrowInteractPoint(IExploreSkillArrowInteractPointT _iexploreskillarrowinteractpoint)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillArrowInteractPoint,
			Value = _iexploreskillarrowinteractpoint
		};
	}

	public IFollowShooterInteractPointT AsIFollowShooterInteractPoint()
	{
		return As<IFollowShooterInteractPointT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIFollowShooterInteractPoint(IFollowShooterInteractPointT _ifollowshooterinteractpoint)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IFollowShooterInteractPoint,
			Value = _ifollowshooterinteractpoint
		};
	}

	public IFoxJumpInteractPointT AsIFoxJumpInteractPoint()
	{
		return As<IFoxJumpInteractPointT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIFoxJumpInteractPoint(IFoxJumpInteractPointT _ifoxjumpinteractpoint)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IFoxJumpInteractPoint,
			Value = _ifoxjumpinteractpoint
		};
	}

	public IMonsterSummonInteractPointT AsIMonsterSummonInteractPoint()
	{
		return As<IMonsterSummonInteractPointT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIMonsterSummonInteractPoint(IMonsterSummonInteractPointT _imonstersummoninteractpoint)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IMonsterSummonInteractPoint,
			Value = _imonstersummoninteractpoint
		};
	}

	public IExploreSkillEavesdropT AsIExploreSkillEavesdrop()
	{
		return As<IExploreSkillEavesdropT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillEavesdrop(IExploreSkillEavesdropT _iexploreskilleavesdrop)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillEavesdrop,
			Value = _iexploreskilleavesdrop
		};
	}

	public IExploreSkillGraffitiPuzzleT AsIExploreSkillGraffitiPuzzle()
	{
		return As<IExploreSkillGraffitiPuzzleT>();
	}

	public static IExploreSkillInteractType_UnionUnion FromIExploreSkillGraffitiPuzzle(IExploreSkillGraffitiPuzzleT _iexploreskillgraffitipuzzle)
	{
		return new IExploreSkillInteractType_UnionUnion
		{
			Type = IExploreSkillInteractType_Union.IExploreSkillGraffitiPuzzle,
			Value = _iexploreskillgraffitipuzzle
		};
	}

	public static int Pack(FlatBufferBuilder builder, IExploreSkillInteractType_UnionUnion _o)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IExploreSkillInteractType_Union.IExploreSkillInteractType => IExploreSkillInteractType.Pack(builder, _o.AsIExploreSkillInteractType()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillPullGiant => IExploreSkillPullGiant.Pack(builder, _o.AsIExploreSkillPullGiant()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillStatueInteractPoint => IExploreSkillStatueInteractPoint.Pack(builder, _o.AsIExploreSkillStatueInteractPoint()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillPullStatue => IExploreSkillPullStatue.Pack(builder, _o.AsIExploreSkillPullStatue()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillRagDollCrushingRock => IExploreSkillRagDollCrushingRock.Pack(builder, _o.AsIExploreSkillRagDollCrushingRock()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillRagDollDestroySolidRock => IExploreSkillRagDollDestroySolidRock.Pack(builder, _o.AsIExploreSkillRagDollDestroySolidRock()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillLonelyDollPollutant => IExploreSkillLonelyDollPollutant.Pack(builder, _o.AsIExploreSkillLonelyDollPollutant()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillQuantumDiffusion => IExploreSkillQuantumDiffusion.Pack(builder, _o.AsIExploreSkillQuantumDiffusion()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillCustom => IExploreSkillCustom.Pack(builder, _o.AsIExploreSkillCustom()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillMechascoutDrag => IExploreSkillMechascoutDrag.Pack(builder, _o.AsIExploreSkillMechascoutDrag()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillArrowInteractPoint => IExploreSkillArrowInteractPoint.Pack(builder, _o.AsIExploreSkillArrowInteractPoint()).Value, 
			IExploreSkillInteractType_Union.IFollowShooterInteractPoint => IFollowShooterInteractPoint.Pack(builder, _o.AsIFollowShooterInteractPoint()).Value, 
			IExploreSkillInteractType_Union.IFoxJumpInteractPoint => IFoxJumpInteractPoint.Pack(builder, _o.AsIFoxJumpInteractPoint()).Value, 
			IExploreSkillInteractType_Union.IMonsterSummonInteractPoint => IMonsterSummonInteractPoint.Pack(builder, _o.AsIMonsterSummonInteractPoint()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillEavesdrop => IExploreSkillEavesdrop.Pack(builder, _o.AsIExploreSkillEavesdrop()).Value, 
			IExploreSkillInteractType_Union.IExploreSkillGraffitiPuzzle => IExploreSkillGraffitiPuzzle.Pack(builder, _o.AsIExploreSkillGraffitiPuzzle()).Value, 
			_ => 0, 
		};
	}
}
